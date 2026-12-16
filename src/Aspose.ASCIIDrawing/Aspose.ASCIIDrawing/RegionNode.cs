using System.Drawing;
using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// An immutable region: empty, infinite, the area of polygons, or two regions combined. Points are tested along
    /// horizontal lines with the rule of <see cref="PolygonArea"/>, so sampling at pixel sample points selects exactly
    /// the pixels <see cref="Graphics.FillPath"/> would fill.
    /// </summary>
    internal sealed class RegionNode
    {
        // GDI+ reports an infinite region as the square reaching this far from the origin in every direction.
        public const double InfiniteExtent = 4194304;

        public static readonly RegionNode Empty = new(NodeKind.Empty, double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);

        public static readonly RegionNode Infinite = new(NodeKind.Infinite, -InfiniteExtent, -InfiniteExtent, InfiniteExtent, InfiniteExtent);

        private readonly NodeKind _kind;
        private readonly PolygonArea? _area;
        private readonly CombineMode _mode;
        private readonly RegionNode? _left;
        private readonly RegionNode? _right;

        private RegionNode(NodeKind kind, double left, double top, double right, double bottom)
        {
            _kind = kind;
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        private RegionNode(PolygonArea area)
            : this(NodeKind.Area, area.Left, area.Top, area.Right, area.Bottom)
        {
            _area = area;
        }

        private RegionNode(RegionNode left, CombineMode mode, RegionNode right, (double Left, double Top, double Right, double Bottom) bounds)
            : this(NodeKind.Combination, bounds.Left, bounds.Top, bounds.Right, bounds.Bottom)
        {
            _left = left;
            _mode = mode;
            _right = right;
        }

        private enum NodeKind
        {
            Empty,
            Infinite,
            Area,
            Combination,
        }

        public bool IsEmpty => _kind == NodeKind.Empty;

        public bool IsInfinite => _kind == NodeKind.Infinite;

        // Bounds that contain the region, though exclusions do not shrink them. Left > Right for the empty region.
        public double Left { get; }

        public double Top { get; }

        public double Right { get; }

        public double Bottom { get; }

        public static RegionNode FromArea(PolygonArea area)
        {
            return area.IsEmpty ? Empty : new RegionNode(area);
        }

        /// <summary>
        /// The rectangle mapped by the transformation, with corners transformed like path points. Rectangles without a
        /// positive width and height are empty.
        /// </summary>
        public static RegionNode FromRectangle(RectangleF rect, Matrix3x2 transform)
        {
            if (!(rect.Width > 0 && rect.Height > 0))
            {
                return Empty;
            }

            var corners = new[] { new PointF(rect.Left, rect.Top), new PointF(rect.Right, rect.Top), new PointF(rect.Right, rect.Bottom), new PointF(rect.Left, rect.Bottom) };
            var polygon = Array.ConvertAll(corners, c =>
            {
                var point = Matrix.TransformPoint(transform, c);
                return ((double)point.X, (double)point.Y);
            });

            return FromArea(new PolygonArea(new[] { polygon }, FillMode.Alternate));
        }

        public static RegionNode FromPath(GraphicsPath path, Matrix3x2 transform)
        {
            return FromArea(new PolygonArea(path.Flatten(transform).Select(f => f.Points), path.FillMode));
        }

        public static RegionNode Combine(RegionNode left, CombineMode mode, RegionNode right)
        {
            switch (mode)
            {
                case CombineMode.Replace:
                    return right;

                case CombineMode.Intersect:
                    if (left.IsEmpty || right.IsEmpty)
                    {
                        return Empty;
                    }

                    if (left.IsInfinite || right.IsInfinite)
                    {
                        return left.IsInfinite ? right : left;
                    }

                    var overlap = (Math.Max(left.Left, right.Left), Math.Max(left.Top, right.Top), Math.Min(left.Right, right.Right), Math.Min(left.Bottom, right.Bottom));
                    return overlap.Item1 > overlap.Item3 || overlap.Item2 > overlap.Item4 ? Empty : new RegionNode(left, mode, right, overlap);

                case CombineMode.Union:
                case CombineMode.Xor:
                    if (left.IsEmpty || right.IsEmpty)
                    {
                        return left.IsEmpty ? right : left;
                    }

                    if (left.IsInfinite && right.IsInfinite)
                    {
                        return mode == CombineMode.Union ? Infinite : Empty;
                    }

                    if (mode == CombineMode.Union && (left.IsInfinite || right.IsInfinite))
                    {
                        return Infinite;
                    }

                    return new RegionNode(left, mode, right, (Math.Min(left.Left, right.Left), Math.Min(left.Top, right.Top), Math.Max(left.Right, right.Right), Math.Max(left.Bottom, right.Bottom)));

                case CombineMode.Exclude:
                    if (left.IsEmpty || right.IsInfinite)
                    {
                        return Empty;
                    }

                    return right.IsEmpty || !left.Overlaps(right) ? left : new RegionNode(left, mode, right, (left.Left, left.Top, left.Right, left.Bottom));

                case CombineMode.Complement:
                    return Combine(right, CombineMode.Exclude, left);

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }
        }

        public RegionNode Transform(Matrix3x2 transform)
        {
            if (transform.IsIdentity)
            {
                return this;
            }

            return _kind switch
            {
                NodeKind.Area => FromArea(_area!.Transform(transform)),
                NodeKind.Combination => Combine(_left!.Transform(transform), _mode, _right!.Transform(transform)),
                _ => this,
            };
        }

        /// <summary>
        /// The intervals [Start, End) of the horizontal line at <paramref name="y"/> inside the region, sorted and disjoint.
        /// </summary>
        public List<(double Start, double End)> GetSpans(double y)
        {
            switch (_kind)
            {
                case NodeKind.Empty:
                    return new();

                case NodeKind.Infinite:
                    return new() { (double.NegativeInfinity, double.PositiveInfinity) };

                case NodeKind.Area:
                    var spans = new List<(double Start, double End)>();
                    if (y >= Top && y < Bottom)
                    {
                        _area!.AddSpans(y, spans);
                    }

                    return spans;

                default:
                    return CombineSpans(_left!.GetSpans(y), _right!.GetSpans(y), _mode);
            }
        }

        public bool Contains(double x, double y)
        {
            return GetSpans(y).Exists(s => x >= s.Start && x < s.End);
        }

        /// <summary>
        /// Whether no pixel sample point (half a pixel down and to the right of a pixel center) lies inside the region.
        /// </summary>
        public bool CoversNoPixel()
        {
            if (IsEmpty)
            {
                return true;
            }

            double top = Math.Max(Top, -InfiniteExtent);
            double bottom = Math.Min(Bottom, InfiniteExtent);
            for (double y = Math.Ceiling(top - 0.5); y + 0.5 < bottom; y++)
            {
                foreach (var (start, end) in GetSpans(y + 0.5))
                {
                    if (Math.Ceiling(start - 0.5) < Math.Ceiling(end - 0.5))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private bool Overlaps(RegionNode other)
        {
            return Left <= other.Right && other.Left <= Right && Top <= other.Bottom && other.Top <= Bottom;
        }

        private static List<(double Start, double End)> CombineSpans(List<(double Start, double End)> a, List<(double Start, double End)> b, CombineMode mode)
        {
            var boundaries = new SortedSet<double>();
            foreach (var (start, end) in a.Concat(b))
            {
                boundaries.Add(start);
                boundaries.Add(end);
            }

            // Membership only changes at boundaries, so each piece between two of them is tested at its start.
            var result = new List<(double Start, double End)>();
            double? previous = null;
            foreach (double boundary in boundaries)
            {
                if (previous is double start)
                {
                    bool inA = a.Exists(s => start >= s.Start && start < s.End);
                    bool inB = b.Exists(s => start >= s.Start && start < s.End);
                    bool inside = mode switch
                    {
                        CombineMode.Intersect => inA && inB,
                        CombineMode.Union => inA || inB,
                        CombineMode.Xor => inA != inB,
                        _ => inA && !inB,
                    };

                    if (inside)
                    {
                        if (result.Count > 0 && result[^1].End == start)
                        {
                            result[^1] = (result[^1].Start, boundary);
                        }
                        else
                        {
                            result.Add((start, boundary));
                        }
                    }
                }

                previous = boundary;
            }

            return result;
        }
    }
}
