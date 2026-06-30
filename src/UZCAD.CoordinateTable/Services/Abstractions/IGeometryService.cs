using System.Collections.Generic;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Models;

namespace UZCAD.CoordinateTable.Services.Abstractions
{
    /// <summary>
    /// Pure geometric computations: distances, perimeter, area and assembling the
    /// <see cref="PolygonGeometry"/> aggregate. Contains no AutoCAD database access
    /// so it is fully unit-testable.
    /// </summary>
    public interface IGeometryService
    {
        /// <summary>Euclidean distance between two 2D points.</summary>
        double Distance(Point2d a, Point2d b);

        /// <summary>Computes the closed polygon area (Shoelace formula), always positive, in m^2.</summary>
        double Area(IReadOnlyList<Point2d> vertices);

        /// <summary>Sum of all segment lengths including the closing segment.</summary>
        double Perimeter(IReadOnlyList<Point2d> vertices);

        /// <summary>
        /// Builds the full <see cref="PolygonGeometry"/> from ordered vertices,
        /// numbering points sequentially starting at 1.
        /// </summary>
        PolygonGeometry BuildPolygon(IReadOnlyList<Point2d> vertices);
    }
}
