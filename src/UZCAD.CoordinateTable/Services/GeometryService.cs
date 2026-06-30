using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.Geometry;
using UZCAD.CoordinateTable.Models;
using UZCAD.CoordinateTable.Services.Abstractions;

namespace UZCAD.CoordinateTable.Services
{
    /// <inheritdoc cref="IGeometryService"/>
    public sealed class GeometryService : IGeometryService
    {
        /// <inheritdoc/>
        public double Distance(Point2d a, Point2d b)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// <inheritdoc/>
        public double Area(IReadOnlyList<Point2d> vertices)
        {
            if (vertices == null || vertices.Count < 3) return 0.0;

            // Shoelace (Gauss) formula.
            double sum = 0.0;
            int n = vertices.Count;
            for (int i = 0; i < n; i++)
            {
                Point2d current = vertices[i];
                Point2d next = vertices[(i + 1) % n];
                sum += (current.X * next.Y) - (next.X * current.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        /// <inheritdoc/>
        public double Perimeter(IReadOnlyList<Point2d> vertices)
        {
            if (vertices == null || vertices.Count < 2) return 0.0;

            double total = 0.0;
            int n = vertices.Count;
            for (int i = 0; i < n; i++)
            {
                total += Distance(vertices[i], vertices[(i + 1) % n]);
            }

            return total;
        }

        /// <inheritdoc/>
        public PolygonGeometry BuildPolygon(IReadOnlyList<Point2d> vertices)
        {
            if (vertices == null) throw new ArgumentNullException(nameof(vertices));

            int n = vertices.Count;
            var points = new List<SurveyPoint>(n);
            var segmentLengths = new List<double>(n);

            for (int i = 0; i < n; i++)
            {
                Point2d v = vertices[i];
                points.Add(new SurveyPoint(i + 1, v.X, v.Y));
            }

            for (int i = 0; i < n; i++)
            {
                segmentLengths.Add(Distance(vertices[i], vertices[(i + 1) % n]));
            }

            double perimeter = Perimeter(vertices);
            double area = Area(vertices);

            return new PolygonGeometry(points, segmentLengths, perimeter, area);
        }
    }
}
