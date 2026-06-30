using Autodesk.AutoCAD.DatabaseServices;
using UZCAD.CoordinateTable.Services.Abstractions;
using UZCAD.CoordinateTable.Settings;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="ILayerService"/>
    public sealed class LayerService : ILayerService
    {
        /// <inheritdoc/>
        public ObjectId EnsureLayer(Transaction transaction, Database database, string layerName, short colorIndex)
        {
            var layerTable = (LayerTable)transaction.GetObject(database.LayerTableId, OpenMode.ForRead);

            if (layerTable.Has(layerName))
            {
                return layerTable[layerName];
            }

            layerTable.UpgradeOpen();

            using (var record = new LayerTableRecord())
            {
                record.Name = layerName;
                record.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(
                    Autodesk.AutoCAD.Colors.ColorMethod.ByAci, colorIndex);

                ObjectId id = layerTable.Add(record);
                transaction.AddNewlyCreatedDBObject(record, true);
                return id;
            }
        }

        /// <inheritdoc/>
        public void EnsureAllPluginLayers(Transaction transaction, Database database)
        {
            EnsureLayer(transaction, database, LayerNames.PointNumber, LayerNames.ColorIndexFor(LayerNames.PointNumber));
            EnsureLayer(transaction, database, LayerNames.Table, LayerNames.ColorIndexFor(LayerNames.Table));
            EnsureLayer(transaction, database, LayerNames.TableText, LayerNames.ColorIndexFor(LayerNames.TableText));
            EnsureLayer(transaction, database, LayerNames.TableBorder, LayerNames.ColorIndexFor(LayerNames.TableBorder));
        }
    }
}
