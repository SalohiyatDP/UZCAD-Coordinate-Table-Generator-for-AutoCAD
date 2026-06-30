using Autodesk.AutoCAD.Geometry;

namespace UZCAD.CoordinateTable.Models
{
    /// <summary>
    /// Represents a single survey (cadastral) point with its sequential number
    /// and plane coordinates (X, Y). Immutable value object.
    /// </summary>
    public sealed class SurveyPoint
    {
        /// <summary>Sequential point number (1-based).</summary>
        public int Number { get; }

        /// <summary>Easting coordinate (X).</summary>
        public double X { get; }

        /// <summary>Northing coordinate (Y).</summary>
        public double Y { get; }

        public SurveyPoint(int number, double x, double y)
        {
            Number = number;
            X = x;
            Y = y;
        }

        /// <summary>Returns the point as an AutoCAD <see cref="Point2d"/>.</summary>
        public Point2d ToPoint2d() => new Point2d(X, Y);

        /// <summary>Returns the point as an AutoCAD <see cref="Point3d"/> (Z = 0).</summary>
        public Point3d ToPoint3d() => new Point3d(X, Y, 0.0);
    }
}
