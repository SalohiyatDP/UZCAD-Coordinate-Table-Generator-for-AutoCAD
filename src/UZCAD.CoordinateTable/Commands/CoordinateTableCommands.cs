using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Services.Abstractions;
using UZCAD.CoordinateTable.Settings;
using UZCAD.CoordinateTable.ViewModels;
using UZCAD.CoordinateTable.Views;
using Exception = System.Exception;

namespace UZCAD.CoordinateTable.Commands
{
    /// <summary>
    /// AutoCAD command handlers exposed by the plugin.
    /// </summary>
    public sealed class CoordinateTableCommands
    {
        private readonly ServiceFactory _services = new ServiceFactory();

        /// <summary>
        /// KADTABLE — selects a polyline (or picks points), numbers the vertices,
        /// computes coordinates/distances/area/perimeter and draws the cadastral
        /// coordinate table at a user-specified insertion point.
        /// </summary>
        [CommandMethod("KADTABLE")]
        public void GenerateCoordinateTable()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            Editor ed = doc.Editor;
            Database db = doc.Database;

            try
            {
                // 1) Acquire polygon vertices.
                VertexAcquisitionResult acquisition = _services.PolylineService.AcquireVertices(ed);
                if (!acquisition.Success)
                {
                    ed.WriteMessage("\n" + acquisition.Message);
                    return;
                }

                // 2) Build geometry (numbering, distances, area, perimeter).
                PolygonGeometry polygon = _services.GeometryService.BuildPolygon(acquisition.Vertices);

                if (polygon.VertexCount < 3)
                {
                    ed.WriteMessage("\nPolygon hosil bo'lmaydi.");
                    return;
                }

                // 3) Ask for the table insertion point.
                var ppo = new PromptPointOptions("\nJadval joylashuvini ko'rsating (yuqori-chap burchak): ");
                ppo.AllowNone = false;
                PromptPointResult ptResult = ed.GetPoint(ppo);
                if (ptResult.Status != PromptStatus.OK)
                {
                    ed.WriteMessage("\nBekor qilindi.");
                    return;
                }

                Point3d insertionPoint = ptResult.Value;
                TableSettings settings = TableSettings.Current;

                // 4) Draw everything inside a single transaction.
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    _services.LayerService.EnsureAllPluginLayers(tr, db);
                    _services.NumberingService.DrawPointMarkers(tr, db, polygon, settings);
                    _services.TableService.DrawTable(tr, db, polygon, settings, insertionPoint);
                    tr.Commit();
                }

                ed.WriteMessage(
                    "\nJadval tayyor. Nuqtalar soni: {0}, Perimetr: {1:F3} m, Maydon: {2:F2} kv.m.",
                    polygon.VertexCount, polygon.Perimeter, polygon.Area);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception acadEx)
            {
                ed.WriteMessage("\nAutoCAD xatosi: " + acadEx.Message);
            }
            catch (Exception ex)
            {
                ed.WriteMessage("\nXatolik yuz berdi: " + ex.Message);
            }
        }

        /// <summary>
        /// KADSETTINGS — opens the modal settings window (MVVM) to edit the active
        /// <see cref="TableSettings"/>.
        /// </summary>
        [CommandMethod("KADSETTINGS")]
        public void OpenSettings()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            var viewModel = new TableSettingsViewModel(TableSettings.Current);
            var window = new TableSettingsWindow(viewModel);

            Application.ShowModalWindow(window);
        }
    }
}
