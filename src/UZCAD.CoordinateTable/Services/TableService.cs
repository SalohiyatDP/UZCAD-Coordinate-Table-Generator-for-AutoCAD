using System.Collections.Generic;
using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Services.Abstractions;
using UZCAD.CoordinateTable.Settings;
using UZCAD.CoordinateTable.Utilities;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="ITableService"/>
    /// <remarks>
    /// The table is drawn from its top-left corner. The X axis grows to the right,
    /// the Y axis grows upward, therefore rows are stacked by subtracting heights
    /// from the top Y value. Everything is produced as native, editable AutoCAD
    /// entities (<see cref="Line"/> for the grid and <see cref="MText"/> for text).
    /// </remarks>
    public sealed class TableService : ITableService
    {
        private readonly ILayerService _layerService;
        private readonly ITextService _textService;

        public TableService(ILayerService layerService, ITextService textService)
        {
            _layerService = layerService;
            _textService = textService;
        }

        /// <inheritdoc/>
        public void DrawTable(
            Transaction transaction,
            Database database,
            PolygonGeometry polygon,
            TableSettings settings,
            Point3d insertionPoint)
        {
            ObjectId borderLayer = _layerService.EnsureLayer(
                transaction, database, LayerNames.TableBorder, LayerNames.ColorIndexFor(LayerNames.TableBorder));
            ObjectId textLayer = _layerService.EnsureLayer(
                transaction, database, LayerNames.TableText, LayerNames.ColorIndexFor(LayerNames.TableText));
            ObjectId textStyleId = _textService.EnsureTextStyle(transaction, database, settings.FontFileName);

            // ----- Horizontal column edges (X) -----
            double x0 = insertionPoint.X;
            double x1 = x0 + settings.Column1Width;
            double x2 = x1 + settings.Column2Width;
            double x3 = x2 + settings.Column3Width;
            double x4 = x3 + settings.Column4Width;

            // ----- Build the visual rows -----
            List<CoordinateTableRow> rows = BuildVisualRows(polygon);

            // ----- Vertical row boundaries (Y) -----
            // index 0 = top of title row, 1 = bottom of title / top of header,
            // 2 = bottom of header / top of first data row, then one per data row.
            var yBoundaries = new List<double>();
            double currentY = insertionPoint.Y;
            yBoundaries.Add(currentY);                       // top
            currentY -= settings.TitleHeight;
            yBoundaries.Add(currentY);                       // after title
            currentY -= settings.HeaderHeight;
            yBoundaries.Add(currentY);                       // after header
            foreach (var _ in rows)
            {
                currentY -= settings.RowHeight;
                yBoundaries.Add(currentY);
            }

            double top = yBoundaries[0];
            double headerTop = yBoundaries[1];
            double bottom = yBoundaries[yBoundaries.Count - 1];

            // ----- Grid: horizontal lines (full width) -----
            foreach (double y in yBoundaries)
            {
                AddLine(transaction, database, new Point3d(x0, y, 0), new Point3d(x4, y, 0), borderLayer);
            }

            // ----- Grid: vertical lines -----
            AddLine(transaction, database, new Point3d(x0, top, 0), new Point3d(x0, bottom, 0), borderLayer);
            AddLine(transaction, database, new Point3d(x1, top, 0), new Point3d(x1, bottom, 0), borderLayer);
            AddLine(transaction, database, new Point3d(x4, top, 0), new Point3d(x4, bottom, 0), borderLayer);
            // x2 and x3 do not cross the merged title row.
            AddLine(transaction, database, new Point3d(x2, headerTop, 0), new Point3d(x2, bottom, 0), borderLayer);
            AddLine(transaction, database, new Point3d(x3, headerTop, 0), new Point3d(x3, bottom, 0), borderLayer);

            // ----- Title row (merged across columns 2-4) -----
            _textService.AddCellText(
                transaction, database, settings.TitleText,
                x1, x4, headerTop, top,
                settings.HeaderTextHeight, textLayer, textStyleId);

            // ----- Header row -----
            double headerBottom = yBoundaries[2];
            _textService.AddCellText(transaction, database, settings.HeaderNumber, x0, x1, headerBottom, headerTop, settings.HeaderTextHeight, textLayer, textStyleId);
            _textService.AddCellText(transaction, database, settings.HeaderLength, x1, x2, headerBottom, headerTop, settings.HeaderTextHeight, textLayer, textStyleId);
            _textService.AddCellText(transaction, database, settings.HeaderX, x2, x3, headerBottom, headerTop, settings.HeaderTextHeight, textLayer, textStyleId);
            _textService.AddCellText(transaction, database, settings.HeaderY, x3, x4, headerBottom, headerTop, settings.HeaderTextHeight, textLayer, textStyleId);

            // ----- Data rows -----
            for (int k = 0; k < rows.Count; k++)
            {
                CoordinateTableRow row = rows[k];
                double rowTop = yBoundaries[2 + k];
                double rowBottom = yBoundaries[3 + k];

                if (row.Number.HasValue)
                {
                    string numberText = row.Number.Value.ToString(CultureInfo.InvariantCulture);
                    _textService.AddCellText(transaction, database, numberText, x0, x1, rowBottom, rowTop, settings.TextHeight, textLayer, textStyleId);
                }

                if (row.Distance.HasValue)
                {
                    string distanceText = UnitConverter.Format(row.Distance.Value, settings.DistanceDecimals);
                    _textService.AddCellText(transaction, database, distanceText, x1, x2, rowBottom, rowTop, settings.TextHeight, textLayer, textStyleId);
                }

                if (row.X.HasValue)
                {
                    string xText = UnitConverter.Format(row.X.Value, settings.CoordinateDecimals);
                    _textService.AddCellText(transaction, database, xText, x2, x3, rowBottom, rowTop, settings.TextHeight, textLayer, textStyleId);
                }

                if (row.Y.HasValue)
                {
                    string yText = UnitConverter.Format(row.Y.Value, settings.CoordinateDecimals);
                    _textService.AddCellText(transaction, database, yText, x3, x4, rowBottom, rowTop, settings.TextHeight, textLayer, textStyleId);
                }
            }

            // ----- Summary block (area & perimeter) below the table -----
            DrawSummary(transaction, database, polygon, settings, x0, bottom, textLayer, textStyleId);
        }

        /// <summary>
        /// Builds the interleaved point/distance rows that match the cadastral table
        /// format: each vertex on its own row, the segment length on a row beneath it,
        /// and a final closing row that repeats the first point.
        /// </summary>
        private static List<CoordinateTableRow> BuildVisualRows(PolygonGeometry polygon)
        {
            var rows = new List<CoordinateTableRow>();
            int n = polygon.VertexCount;

            for (int i = 0; i < n; i++)
            {
                SurveyPoint p = polygon.Points[i];
                rows.Add(CoordinateTableRow.PointRow(p.Number, p.X, p.Y));
                rows.Add(CoordinateTableRow.DistanceRow(polygon.SegmentLengths[i]));
            }

            // Closing row repeats the first point to visually close the polygon.
            SurveyPoint first = polygon.Points[0];
            rows.Add(CoordinateTableRow.ClosingRow(first.Number, first.X, first.Y));

            return rows;
        }

        private void DrawSummary(
            Transaction transaction,
            Database database,
            PolygonGeometry polygon,
            TableSettings settings,
            double x0,
            double tableBottom,
            ObjectId textLayer,
            ObjectId textStyleId)
        {
            double hectares = UnitConverter.SquareMetersToHectares(polygon.Area);

            string areaText = string.Format(
                CultureInfo.InvariantCulture,
                "{0}: {1} ga ({2} kv.m)",
                settings.AreaLabel,
                UnitConverter.Format(hectares, settings.AreaHectareDecimals),
                UnitConverter.Format(polygon.Area, settings.AreaSquareMeterDecimals));

            string perimeterText = string.Format(
                CultureInfo.InvariantCulture,
                "{0}: {1} m",
                settings.PerimeterLabel,
                UnitConverter.Format(polygon.Perimeter, settings.DistanceDecimals));

            double firstLineTop = tableBottom - settings.SummaryGap;
            var areaPos = new Point3d(x0, firstLineTop, 0);
            var perimeterPos = new Point3d(x0, firstLineTop - settings.SummaryLineSpacing, 0);

            _textService.AddText(transaction, database, areaText, areaPos, settings.TextHeight, textLayer, textStyleId);
            _textService.AddText(transaction, database, perimeterText, perimeterPos, settings.TextHeight, textLayer, textStyleId);
        }

        private void AddLine(Transaction transaction, Database database, Point3d start, Point3d end, ObjectId layerId)
        {
            var line = new Line(start, end) { LayerId = layerId };
            transaction.AddToModelSpace(database, line);
        }
    }
}
