using System.Globalization;

namespace UZCAD.CoordinateTable.Utilities
{
    /// <summary>
    /// Unit conversions and consistent numeric formatting helpers.
    /// </summary>
    public static class UnitConverter
    {
        /// <summary>Number of square meters in one hectare.</summary>
        public const double SquareMetersPerHectare = 10_000.0;

        /// <summary>Converts square meters to hectares.</summary>
        public static double SquareMetersToHectares(double squareMeters)
            => squareMeters / SquareMetersPerHectare;

        /// <summary>
        /// Formats a number with a fixed number of decimal places using the
        /// invariant culture (dot as decimal separator), e.g. 471256.345.
        /// </summary>
        public static string Format(double value, int decimals)
            => value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }
}
