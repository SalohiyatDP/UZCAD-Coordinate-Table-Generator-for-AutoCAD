using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Services.Abstractions;
using UZCAD.CoordinateTable.Settings;
using UZCAD.CoordinateTable.Utilities;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="INumberingService"/>
    public sealed class NumberingService : INumberingService
    {
        private readonly ILayerService _layerService;
        private readonly ITextService _textService;

        public NumberingService(ILayerService layerService, ITextService textService)
        {
            _layerService = layerService;
            _textService = textService;
        }

        /// <inheritdoc/>
        public void DrawPointMarkers(
            Transaction transaction,
            Database database,
            PolygonGeometry polygon,
            TableSettings settings)
        {
            if (!settings.DrawPointMarkers) return;

            ObjectId layerId = _layerService.EnsureLayer(
                transaction, database, LayerNames.PointNumber, LayerNames.ColorIndexFor(LayerNames.PointNumber));
            ObjectId textStyleId = _textService.EnsureTextStyle(transaction, database, settings.FontFileName);

            foreach (SurveyPoint point in polygon.Points)
            {
                var center = point.ToPoint3d();

                // Circle marker.
                var circle = new Circle
                {
                    Center = center,
                    Radius = settings.PointCircleRadius,
                    Normal = Vector3d.ZAxis,
                    LayerId = layerId
                };
                transaction.AddToModelSpace(database, circle);

                // Number text, centered inside the circle.
                string label = point.Number.ToString(CultureInfo.InvariantCulture);
                double r = settings.PointCircleRadius;
                _textService.AddCellText(
                    transaction,
                    database,
                    label,
                    center.X - r,
                    center.X + r,
                    center.Y - r,
                    center.Y + r,
                    settings.PointNumberTextHeight,
                    layerId,
                    textStyleId);
            }
        }
    }
}
