using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Creates text styles and text entities (MText) used by the plugin. All text
    /// is created Middle-Center aligned within a target point.
    /// </summary>
    public interface ITextService
    {
        /// <summary>
        /// Ensures a text style referencing the configured SHX font exists and
        /// returns its <see cref="ObjectId"/>.
        /// </summary>
        ObjectId EnsureTextStyle(Transaction transaction, Database database, string fontFileName);

        /// <summary>
        /// Adds Middle-Center aligned text centered inside a rectangular cell.
        /// </summary>
        ObjectId AddCellText(
            Transaction transaction,
            Database database,
            string contents,
            double left,
            double right,
            double bottom,
            double top,
            double textHeight,
            ObjectId layerId,
            ObjectId textStyleId);

        /// <summary>
        /// Adds top-left aligned text at an absolute location (used for the summary block).
        /// </summary>
        ObjectId AddText(
            Transaction transaction,
            Database database,
            string contents,
            Point3d position,
            double textHeight,
            ObjectId layerId,
            ObjectId textStyleId);
    }
}
