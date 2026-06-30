using System.Collections.Generic;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Result of acquiring the polygon vertices from the user.
    /// </summary>
    public sealed class VertexAcquisitionResult
    {
        /// <summary>Whether vertices were successfully obtained.</summary>
        public bool Success { get; }

        /// <summary>Ordered, de-duplicated polygon vertices (2D).</summary>
        public IReadOnlyList<Point2d> Vertices { get; }

        /// <summary>Whether the source polyline was explicitly closed.</summary>
        public bool IsClosed { get; }

        /// <summary>Human-readable error / status message (Uzbek), if any.</summary>
        public string Message { get; }

        private VertexAcquisitionResult(bool success, IReadOnlyList<Point2d> vertices, bool isClosed, string message)
        {
            Success = success;
            Vertices = vertices;
            IsClosed = isClosed;
            Message = message;
        }

        public static VertexAcquisitionResult Ok(IReadOnlyList<Point2d> vertices, bool isClosed)
            => new VertexAcquisitionResult(true, vertices, isClosed, null);

        public static VertexAcquisitionResult Fail(string message)
            => new VertexAcquisitionResult(false, null, false, message);
    }

    /// <summary>
    /// Handles user interaction for obtaining polygon vertices: either by selecting
    /// an existing (LW)polyline or by picking a sequence of points.
    /// </summary>
    public interface IPolylineService
    {
        /// <summary>
        /// Asks the user to select a polyline or pick points and returns the ordered vertices.
        /// </summary>
        VertexAcquisitionResult AcquireVertices(Editor editor);
    }
}
