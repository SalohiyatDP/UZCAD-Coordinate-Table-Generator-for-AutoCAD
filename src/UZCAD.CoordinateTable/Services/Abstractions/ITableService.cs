using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Settings;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Draws the cadastral coordinate table (grid + text) and the area/perimeter
    /// summary block as native, editable AutoCAD entities (Line, MText).
    /// </summary>
    public interface ITableService
    {
        /// <summary>
        /// Draws the whole table with its top-left corner at <paramref name="insertionPoint"/>.
        /// </summary>
        void DrawTable(
            Transaction transaction,
            Database database,
            PolygonGeometry polygon,
            TableSettings settings,
            Point3d insertionPoint);
    }
}
