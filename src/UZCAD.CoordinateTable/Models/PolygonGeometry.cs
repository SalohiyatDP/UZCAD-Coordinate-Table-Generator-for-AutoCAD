using System;
using System.Collections.Generic;

namespace UZCAD.CoordinateTable.Models
{
    /// <summary>
    /// Aggregated geometric data of a closed cadastral polygon: ordered points,
    /// the length of every segment (including the closing segment Pn -> P1),
    /// total perimeter and enclosed area.
    /// </summary>
    public sealed class PolygonGeometry
    {
        private readonly List<SurveyPoint> _points;
        private readonly List<double> _segmentLengths;

        /// <summary>Ordered survey points of the polygon.</summary>
        public IReadOnlyList<SurveyPoint> Points => _points;

        /// <summary>
        /// Segment lengths. Index i = distance from Points[i] to Points[i+1].
        /// The last element is the closing segment from the last point to the first.
        /// </summary>
        public IReadOnlyList<double> SegmentLengths => _segmentLengths;

        /// <summary>Total boundary length (sum of all segment lengths), in drawing units (m).</summary>
        public double Perimeter { get; }

        /// <summary>Enclosed area in square meters.</summary>
        public double Area { get; }

        public PolygonGeometry(
            IEnumerable<SurveyPoint> points,
            IEnumerable<double> segmentLengths,
            double perimeter,
            double area)
        {
            if (points == null) throw new ArgumentNullException(nameof(points));
            if (segmentLengths == null) throw new ArgumentNullException(nameof(segmentLengths));

            _points = new List<SurveyPoint>(points);
            _segmentLengths = new List<double>(segmentLengths);
            Perimeter = perimeter;
            Area = area;
        }

        /// <summary>Number of distinct polygon vertices.</summary>
        public int VertexCount => _points.Count;
    }
}
