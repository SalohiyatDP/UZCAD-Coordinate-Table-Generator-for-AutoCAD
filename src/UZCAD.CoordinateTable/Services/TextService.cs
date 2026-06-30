using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Services.Abstractions;
using UZCAD.CoordinateTable.Utilities;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="ITextService"/>
    public sealed class TextService : ITextService
    {
        private const string TextStyleName = "UZCAD_TEXT";

        /// <inheritdoc/>
        public ObjectId EnsureTextStyle(Transaction transaction, Database database, string fontFileName)
        {
            var styleTable = (TextStyleTable)transaction.GetObject(database.TextStyleTableId, OpenMode.ForRead);

            if (styleTable.Has(TextStyleName))
            {
                return styleTable[TextStyleName];
            }

            styleTable.UpgradeOpen();

            using (var record = new TextStyleTableRecord())
            {
                record.Name = TextStyleName;
                // SHX font (e.g. romans.shx / simplex.shx). Must be on AutoCAD's support path.
                record.FileName = string.IsNullOrWhiteSpace(fontFileName) ? "romans.shx" : fontFileName;
                record.TextSize = 0.0; // 0 => height is taken from each entity individually.

                ObjectId id = styleTable.Add(record);
                transaction.AddNewlyCreatedDBObject(record, true);
                return id;
            }
        }

        /// <inheritdoc/>
        public ObjectId AddCellText(
            Transaction transaction,
            Database database,
            string contents,
            double left,
            double right,
            double bottom,
            double top,
            double textHeight,
            ObjectId layerId,
            ObjectId textStyleId)
        {
            if (string.IsNullOrEmpty(contents)) return ObjectId.Null;

            double centerX = (left + right) * 0.5;
            double centerY = (bottom + top) * 0.5;
            double margin = textHeight * 0.25;
            double width = (right - left) - (2.0 * margin);
            if (width < textHeight) width = right - left;

            var mtext = new MText
            {
                Contents = contents,
                TextHeight = textHeight,
                Attachment = AttachmentPoint.MiddleCenter,
                Location = new Point3d(centerX, centerY, 0.0),
                Width = width,
                TextStyleId = textStyleId,
                LayerId = layerId
            };

            return transaction.AddToModelSpace(database, mtext);
        }

        /// <inheritdoc/>
        public ObjectId AddText(
            Transaction transaction,
            Database database,
            string contents,
            Point3d position,
            double textHeight,
            ObjectId layerId,
            ObjectId textStyleId)
        {
            if (string.IsNullOrEmpty(contents)) return ObjectId.Null;

            var mtext = new MText
            {
                Contents = contents,
                TextHeight = textHeight,
                Attachment = AttachmentPoint.TopLeft,
                Location = position,
                TextStyleId = textStyleId,
                LayerId = layerId
            };

            return transaction.AddToModelSpace(database, mtext);
        }
    }
}
