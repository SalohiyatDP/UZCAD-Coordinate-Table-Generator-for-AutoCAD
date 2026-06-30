using Autodesk.AutoCAD.DatabaseServices;

namespace UZCAD.CoordinateTable.Utilities
{
    /// <summary>
    /// Helper extension methods that reduce the boilerplate of working with the
    /// AutoCAD transaction / block table model space.
    /// </summary>
    public static class TransactionExtensions
    {
        /// <summary>
        /// Appends an entity to the current space (model space) and registers it
        /// with the transaction. Returns the new <see cref="ObjectId"/>.
        /// </summary>
        public static ObjectId AddToModelSpace(this Transaction transaction, Database database, Entity entity)
        {
            var blockTable = (BlockTable)transaction.GetObject(database.BlockTableId, OpenMode.ForRead);
            var modelSpace = (BlockTableRecord)transaction.GetObject(
                blockTable[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            ObjectId id = modelSpace.AppendEntity(entity);
            transaction.AddNewlyCreatedDBObject(entity, true);
            return id;
        }
    }
}
