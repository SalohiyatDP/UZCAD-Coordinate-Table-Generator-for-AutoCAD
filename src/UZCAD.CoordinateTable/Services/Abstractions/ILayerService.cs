using Autodesk.AutoCAD.DatabaseServices;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Ensures the required layers exist in the drawing, creating them on demand.
    /// </summary>
    public interface ILayerService
    {
        /// <summary>
        /// Ensures a layer with the given name exists (creates it with the supplied
        /// ACI color if missing) and returns its <see cref="ObjectId"/>.
        /// </summary>
        ObjectId EnsureLayer(Transaction transaction, Database database, string layerName, short colorIndex);

        /// <summary>Ensures all plugin layers (POINT_NUMBER, TABLE, TABLE_TEXT, TABLE_BORDER) exist.</summary>
        void EnsureAllPluginLayers(Transaction transaction, Database database);
    }
}
