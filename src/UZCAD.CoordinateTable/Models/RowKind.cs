namespace UZCAD.CoordinateTable.Models
{
    /// <summary>
    /// Logical kind of a visual row inside the coordinate table.
    /// </summary>
    public enum RowKind
    {
        /// <summary>The merged title row ("Geoma'lumotlar").</summary>
        Title,

        /// <summary>The column-header row (Nuqta tartib raqami / Uzunligi / X / Y).</summary>
        Header,

        /// <summary>A point row: number, X and Y are shown; length is empty.</summary>
        Point,

        /// <summary>A distance row: only the segment length is shown.</summary>
        Distance,

        /// <summary>The closing row that repeats the first point to close the polygon.</summary>
        ClosingPoint
    }
}
