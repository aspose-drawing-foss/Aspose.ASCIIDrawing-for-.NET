using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// The area that closed polygons enclose under a fill mode, sampled along horizontal lines. Edges include their top end
    /// and exclude their bottom end, so a vertex shared by two edges is crossed once. Polygons with non-finite points are skipped.
    /// </summary>
    internal sealed class PolygonArea
    {
        private readonly List<List<(double X, double Y)>> _polygons = new();
        private readonly List<(double Top, double Bottom, double X, double Slope, int Winding)> _edges = new();
        private readonly FillMode _fillMode;

        public PolygonArea(IEnumerable<IReadOnlyList<(double X, double Y)>> polygons, FillMode fillMode)
        {
            _fillMode = fillMode;
            Left = Top = double.PositiveInfinity;
            Right = Bottom = double.NegativeInfinity;

            foreach (var polygon in polygons)
            {
                if (polygon.Any(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y)))
                {
                    continue;
                }

                _polygons.Add(polygon.ToList());
                for (int i = 0; i < polygon.Count; i++)
                {
                    var (x1, y1) = polygon[i];
                    var (x2, y2) = polygon[(i + 1) % polygon.Count];
                    if (y1 == y2)
                    {
                        continue;
                    }

                    double slope = (x2 - x1) / (y2 - y1);
                    _edges.Add(y1 < y2 ? (y1, y2, x1, slope, 1) : (y2, y1, x2, slope, -1));
                    Left = Math.Min(Left, Math.Min(x1, x2));
                    Right = Math.Max(Right, Math.Max(x1, x2));
                    Top = Math.Min(Top, Math.Min(y1, y2));
                    Bottom = Math.Max(Bottom, Math.Max(y1, y2));
                }
            }
        }

        /// <summary>
        /// Whether the polygons enclose no area at all, which is the case when they have no edges that are not horizontal.
        /// </summary>
        public bool IsEmpty => _edges.Count == 0;

        public double Left { get; }

        public double Top { get; }

        public double Right { get; }

        public double Bottom { get; }

        public PolygonArea Transform(Matrix3x2 m)
        {
            return new PolygonArea(
                _polygons.Select(p => p.ConvertAll(q => (q.X * m.M11 + q.Y * m.M21 + m.M31, q.X * m.M12 + q.Y * m.M22 + m.M32))),
                _fillMode);
        }

        /// <summary>
        /// Appends the intervals [Start, End) of the horizontal line at <paramref name="y"/> that lie inside, from left to right.
        /// </summary>
        public void AddSpans(double y, List<(double Start, double End)> spans)
        {
            var crossings = new List<(double X, int Winding)>();
            foreach (var edge in _edges)
            {
                if (y >= edge.Top && y < edge.Bottom)
                {
                    crossings.Add((edge.X + (y - edge.Top) * edge.Slope, edge.Winding));
                }
            }

            crossings.Sort((a, b) => a.X.CompareTo(b.X));
            int winding = 0;
            for (int i = 0; i < crossings.Count - 1; i++)
            {
                winding += crossings[i].Winding;
                bool inside = _fillMode == FillMode.Winding ? winding != 0 : (winding & 1) != 0;
                if (inside)
                {
                    spans.Add((crossings[i].X, crossings[i + 1].X));
                }
            }
        }
    }
}
