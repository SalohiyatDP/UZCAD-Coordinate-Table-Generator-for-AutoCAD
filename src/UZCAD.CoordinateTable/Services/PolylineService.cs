using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Services.Abstractions;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="IPolylineService"/>
    public sealed class PolylineService : IPolylineService
    {
        // Vertices closer than this are considered duplicates (drawing units).
        private const double DuplicateTolerance = 1e-6;

        /// <inheritdoc/>
        public VertexAcquisitionResult AcquireVertices(Editor editor)
        {
            if (editor == null) throw new ArgumentNullException(nameof(editor));

            var peo = new PromptEntityOptions(
                "\nPolyline tanlang [yoki Enter bosib nuqtalarni kiriting]: ");
            peo.SetRejectMessage("\nFaqat POLYLINE yoki LWPOLYLINE tanlang.");
            peo.AddAllowedClass(typeof(Polyline), exactMatch: false);
            peo.AddAllowedClass(typeof(Polyline2d), exactMatch: false);
            peo.AllowNone = true;

            PromptEntityResult result = editor.GetEntity(peo);

            if (result.Status == PromptStatus.OK)
            {
                return ReadFromPolyline(editor, result.ObjectId);
            }

            if (result.Status == PromptStatus.None)
            {
                // User pressed Enter -> switch to manual point picking.
                return PickPoints(editor);
            }

            return VertexAcquisitionResult.Fail("Tanlash bekor qilindi.");
        }

        private VertexAcquisitionResult ReadFromPolyline(Editor editor, ObjectId polylineId)
        {
            Database db = editor.Document.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                var entity = tr.GetObject(polylineId, OpenMode.ForRead);
                var vertices = new List<Point2d>();
                bool isClosed = false;

                if (entity is Polyline lwPolyline)
                {
                    isClosed = lwPolyline.Closed;
                    for (int i = 0; i < lwPolyline.NumberOfVertices; i++)
                    {
                        vertices.Add(lwPolyline.GetPoint2dAt(i));
                    }
                }
                else if (entity is Polyline2d polyline2d)
                {
                    isClosed = polyline2d.Closed;
                    foreach (ObjectId vId in polyline2d)
                    {
                        var vertex = (Vertex2d)tr.GetObject(vId, OpenMode.ForRead);
                        vertices.Add(new Point2d(vertex.Position.X, vertex.Position.Y));
                    }
                }
                else
                {
                    tr.Commit();
                    return VertexAcquisitionResult.Fail("Tanlangan obyekt polyline emas.");
                }

                tr.Commit();

                List<Point2d> cleaned = RemoveTrailingDuplicate(vertices);

                if (!isClosed)
                {
                    return VertexAcquisitionResult.Fail("Polyline closed emas.");
                }

                if (cleaned.Count < 3)
                {
                    return VertexAcquisitionResult.Fail("Polygon hosil bo'lmaydi.");
                }

                return VertexAcquisitionResult.Ok(cleaned, isClosed: true);
            }
        }

        private VertexAcquisitionResult PickPoints(Editor editor)
        {
            var vertices = new List<Point2d>();

            while (true)
            {
                var ppo = new PromptPointOptions(
                    vertices.Count == 0
                        ? "\nBirinchi nuqtani ko'rsating: "
                        : "\nKeyingi nuqta [tugatish uchun Enter]: ");
                ppo.AllowNone = true;
                if (vertices.Count > 0) ppo.UseBasePoint = false;

                PromptPointResult pr = editor.GetPoint(ppo);

                if (pr.Status == PromptStatus.OK)
                {
                    vertices.Add(new Point2d(pr.Value.X, pr.Value.Y));
                    continue;
                }

                if (pr.Status == PromptStatus.None)
                {
                    break; // Enter -> finished.
                }

                return VertexAcquisitionResult.Fail("Nuqta kiritish bekor qilindi.");
            }

            List<Point2d> cleaned = RemoveTrailingDuplicate(vertices);

            if (cleaned.Count < 3)
            {
                return VertexAcquisitionResult.Fail("Polygon hosil bo'lmaydi.");
            }

            // Manually picked points always form a closed polygon.
            return VertexAcquisitionResult.Ok(cleaned, isClosed: true);
        }

        /// <summary>
        /// Removes the last vertex when it coincides with the first one (explicitly
        /// closed polylines often repeat the start point).
        /// </summary>
        private static List<Point2d> RemoveTrailingDuplicate(List<Point2d> vertices)
        {
            var result = new List<Point2d>(vertices);
            if (result.Count >= 2)
            {
                Point2d first = result[0];
                Point2d last = result[result.Count - 1];
                if (first.GetDistanceTo(last) <= DuplicateTolerance)
                {
                    result.RemoveAt(result.Count - 1);
                }
            }
            return result;
        }
    }
}
