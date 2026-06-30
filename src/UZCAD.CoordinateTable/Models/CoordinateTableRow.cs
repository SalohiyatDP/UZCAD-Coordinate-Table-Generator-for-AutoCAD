namespace UZCAD.CoordinateTable.Models
{
    /// <summary>
    /// A single visual row of the coordinate table. Depending on <see cref="Kind"/>
    /// some cells may be empty (null). This decouples the data model from the
    /// drawing logic so <c>TableService</c> simply iterates rows.
    /// </summary>
    public sealed class CoordinateTableRow
    {
        /// <summary>The logical kind of the row.</summary>
        public RowKind Kind { get; }

        /// <summary>Point number cell value (null when not applicable).</summary>
        public int? Number { get; }

        /// <summary>Segment length cell value in meters (null when not applicable).</summary>
        public double? Distance { get; }

        /// <summary>X coordinate cell value (null when not applicable).</summary>
        public double? X { get; }

        /// <summary>Y coordinate cell value (null when not applicable).</summary>
        public double? Y { get; }

        public CoordinateTableRow(RowKind kind, int? number, double? distance, double? x, double? y)
        {
            Kind = kind;
            Number = number;
            Distance = distance;
            X = x;
            Y = y;
        }

        /// <summary>Creates a point row (number + coordinates).</summary>
        public static CoordinateTableRow PointRow(int number, double x, double y)
            => new CoordinateTableRow(RowKind.Point, number, null, x, y);

        /// <summary>Creates a distance row (segment length only).</summary>
        public static CoordinateTableRow DistanceRow(double distance)
            => new CoordinateTableRow(RowKind.Distance, null, distance, null, null);

        /// <summary>Creates the closing row (repeats the first point).</summary>
        public static CoordinateTableRow ClosingRow(int number, double x, double y)
            => new CoordinateTableRow(RowKind.ClosingPoint, number, null, x, y);
    }
}
