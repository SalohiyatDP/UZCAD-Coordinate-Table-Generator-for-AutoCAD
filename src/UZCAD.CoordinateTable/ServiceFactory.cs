using UZCAD.CoordinateTable.Services;
using UZCAD.CoordinateTable.Services.Abstractions;

namespace UZCAD.CoordinateTable
{
    /// <summary>
    /// Tiny composition root that wires the concrete service implementations
    /// together. Keeping construction in one place keeps the command class free
    /// of "new" calls and makes it easy to swap implementations later (DIP).
    /// </summary>
    public sealed class ServiceFactory
    {
        public IGeometryService GeometryService { get; }
        public IPolylineService PolylineService { get; }
        public ILayerService LayerService { get; }
        public ITextService TextService { get; }
        public INumberingService NumberingService { get; }
        public ITableService TableService { get; }

        public ServiceFactory()
        {
            GeometryService = new GeometryService();
            PolylineService = new PolylineService();
            LayerService = new LayerService();
            TextService = new TextService();
            NumberingService = new NumberingService(LayerService, TextService);
            TableService = new TableService(LayerService, TextService);
        }
    }
}
