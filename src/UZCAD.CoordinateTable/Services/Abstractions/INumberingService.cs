using Autodesk.AutoCAD.DatabaseServices;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Settings;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Draws the auto-numbered point markers (a circle with the point number inside)
    /// on each polygon vertex in the drawing.
    /// </summary>
    public interface INumberingService
    {
        /// <summary>
        /// Draws a numbered circle marker on every vertex of the polygon.
        /// </summary>
        void DrawPointMarkers(
            Transaction transaction,
            Database database,
            PolygonGeometry polygon,
            TableSettings settings);
    }
}
