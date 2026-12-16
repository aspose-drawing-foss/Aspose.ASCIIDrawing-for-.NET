using System.ComponentModel;
using System.Drawing;
using System.Numerics;

namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// A series of connected lines and curves grouped into figures. Lines, arcs and Bézier curves extend the current figure
    /// until it is closed or <see cref="StartFigure"/> is called; rectangles, ellipses, pies and polygons are closed figures of their own.
    /// </summary>
    public sealed class GraphicsPath : ICloneable, IDisposable
    {
        // Curves are drawn as lines that stray at most this many pixels from the true curve.
        private const double FlatnessTolerance = 0.1;

        // Keeps huge curves cheap; they are clipped to the image anyway.
        private const int MaxBezierSegments = 10000;

        private readonly List<PointF> _points = new();
        private readonly List<byte> _types = new();
        private FillMode _fillMode;
        private bool _startNewFigure = true;

        /// <summary>
        /// Creates an empty path with <see cref="FillMode.Alternate"/>.
        /// </summary>
        public GraphicsPath()
            : this(FillMode.Alternate)
        {
        }

        /// <summary>
        /// Creates an empty path with the fill mode.
        /// </summary>
        public GraphicsPath(FillMode fillMode)
        {
            FillMode = fillMode;
        }

        /// <summary>
        /// Creates a path from points and their types, like <see cref="GraphicsPath(PointF[], byte[], FillMode)"/>, with
        /// <see cref="FillMode.Alternate"/>.
        /// </summary>
        public GraphicsPath(Point[] pts, byte[] types)
            : this(pts, types, FillMode.Alternate)
        {
        }

        /// <summary>
        /// Creates a path from points and their types, like <see cref="GraphicsPath(PointF[], byte[], FillMode)"/>.
        /// </summary>
        public GraphicsPath(Point[] pts, byte[] types, FillMode fillMode)
            : this(ToPointF(pts, nameof(pts)), types, fillMode)
        {
        }

        /// <summary>
        /// Creates a path from points and their types, like <see cref="GraphicsPath(PointF[], byte[], FillMode)"/>, with
        /// <see cref="FillMode.Alternate"/>.
        /// </summary>
        public GraphicsPath(PointF[] pts, byte[] types)
            : this(pts, types, FillMode.Alternate)
        {
        }

        /// <summary>
        /// Creates a path from points and their <see cref="PathPointType"/> values, as returned by <see cref="PathPoints"/> and <see cref="PathTypes"/>.
        /// </summary>
        public GraphicsPath(PointF[] pts, byte[] types, FillMode fillMode)
        {
            ArgumentNullException.ThrowIfNull(pts);
            ArgumentNullException.ThrowIfNull(types);

            if (pts.Length != types.Length)
            {
                throw new ArgumentException("There must be one type for each point.", nameof(types));
            }

            FillMode = fillMode;
            _points.AddRange(pts);
            _types.AddRange(types);
            _startNewFigure = _types.Count == 0 || IsClosing(_types.Count - 1);
        }

        /// <summary>
        /// How the interior is decided where figures overlap or cross themselves.
        /// </summary>
        public FillMode FillMode
        {
            get => _fillMode;
            set
            {
                if (!Enum.IsDefined(value))
                {
                    throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(FillMode));
                }

                _fillMode = value;
            }
        }

        /// <summary>
        /// The number of points in the path, control points included.
        /// </summary>
        public int PointCount => _points.Count;

        /// <summary>
        /// A copy of the path's points, control points included.
        /// </summary>
        public PointF[] PathPoints => _points.ToArray();

        /// <summary>
        /// A copy of the <see cref="PathPointType"/> values of the path's points, one per point.
        /// </summary>
        public byte[] PathTypes => _types.ToArray();

        /// <summary>
        /// Makes the next point added start a new figure, leaving the current one open.
        /// </summary>
        public void StartFigure()
        {
            _startNewFigure = true;
        }

        /// <summary>
        /// Closes the current figure with a line back to its first point; the next point added starts a new figure.
        /// </summary>
        public void CloseFigure()
        {
            if (_types.Count > 0)
            {
                _types[^1] |= (byte)PathPointType.CloseSubpath;
            }

            _startNewFigure = true;
        }

        /// <summary>
        /// Closes every open figure in the path; the next point added starts a new figure.
        /// </summary>
        public void CloseAllFigures()
        {
            for (int i = 0; i < _types.Count; i++)
            {
                if (i == _types.Count - 1 || GetPointType(i + 1) == PathPointType.Start)
                {
                    _types[i] |= (byte)PathPointType.CloseSubpath;
                }
            }

            _startNewFigure = true;
        }

        /// <summary>
        /// Appends a line segment like <see cref="AddLine(float, float, float, float)"/>.
        /// </summary>
        public void AddLine(Point pt1, Point pt2)
        {
            AddLine((float)pt1.X, pt1.Y, pt2.X, pt2.Y);
        }

        /// <summary>
        /// Appends a line segment like <see cref="AddLine(float, float, float, float)"/>.
        /// </summary>
        public void AddLine(PointF pt1, PointF pt2)
        {
            AddLine(pt1.X, pt1.Y, pt2.X, pt2.Y);
        }

        /// <summary>
        /// Appends a line segment like <see cref="AddLine(float, float, float, float)"/>.
        /// </summary>
        public void AddLine(int x1, int y1, int x2, int y2)
        {
            AddLine((float)x1, y1, x2, y2);
        }

        /// <summary>
        /// Appends a line segment to the current figure, like <see cref="AddLines(PointF[])"/> with the two points.
        /// </summary>
        public void AddLine(float x1, float y1, float x2, float y2)
        {
            AddLines(new[] { new PointF(x1, y1), new PointF(x2, y2) });
        }

        /// <summary>
        /// Appends connected line segments like <see cref="AddLines(PointF[])"/>.
        /// </summary>
        public void AddLines(Point[] points)
        {
            AddLines(ToPointF(points, nameof(points)));
        }

        /// <summary>
        /// Appends connected line segments to the current figure. A point equal to the one before it is not added again.
        /// </summary>
        public void AddLines(PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(points);

            if (points.Length == 0)
            {
                throw new ArgumentException("At least one point is required.", nameof(points));
            }

            foreach (var point in points)
            {
                AppendLinePoint(point);
            }
        }

        /// <summary>
        /// Adds the rectangle like <see cref="AddRectangle(RectangleF)"/>.
        /// </summary>
        public void AddRectangle(Rectangle rect)
        {
            AddRectangle((RectangleF)rect);
        }

        /// <summary>
        /// Adds the rectangle as a closed figure running clockwise from its top-left corner. Empty rectangles are ignored.
        /// </summary>
        public void AddRectangle(RectangleF rect)
        {
            if (rect.Width == 0 || rect.Height == 0)
            {
                return;
            }

            StartFigure();
            AppendLinePoint(new PointF(rect.Left, rect.Top));
            AppendLinePoint(new PointF(rect.Right, rect.Top));
            AppendLinePoint(new PointF(rect.Right, rect.Bottom));
            AppendLinePoint(new PointF(rect.Left, rect.Bottom));
            CloseFigure();
        }

        /// <summary>
        /// Adds each rectangle like <see cref="AddRectangle(RectangleF)"/>.
        /// </summary>
        public void AddRectangles(Rectangle[] rects)
        {
            ArgumentNullException.ThrowIfNull(rects);
            AddRectangles(Array.ConvertAll(rects, r => (RectangleF)r));
        }

        /// <summary>
        /// Adds each rectangle like <see cref="AddRectangle(RectangleF)"/>. At least one rectangle is required.
        /// </summary>
        public void AddRectangles(RectangleF[] rects)
        {
            ArgumentNullException.ThrowIfNull(rects);

            if (rects.Length == 0)
            {
                throw new ArgumentException("At least one rectangle is required.", nameof(rects));
            }

            foreach (var rect in rects)
            {
                AddRectangle(rect);
            }
        }

        /// <summary>
        /// Adds the ellipse that fits the rectangle like <see cref="AddEllipse(float, float, float, float)"/>.
        /// </summary>
        public void AddEllipse(Rectangle rect)
        {
            AddEllipse((float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Adds the ellipse that fits the rectangle like <see cref="AddEllipse(float, float, float, float)"/>.
        /// </summary>
        public void AddEllipse(RectangleF rect)
        {
            AddEllipse(rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Adds the ellipse that fits the bounding rectangle like <see cref="AddEllipse(float, float, float, float)"/>.
        /// </summary>
        public void AddEllipse(int x, int y, int width, int height)
        {
            AddEllipse((float)x, y, width, height);
        }

        /// <summary>
        /// Adds the ellipse that fits the bounding rectangle as a closed figure of four Bézier curves, running clockwise
        /// from its rightmost point.
        /// </summary>
        public void AddEllipse(float x, float y, float width, float height)
        {
            StartFigure();
            AppendArc(x, y, width, height, 0, 360);
            CloseFigure();
        }

        /// <summary>
        /// Appends an arc like <see cref="AddArc(float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddArc(Rectangle rect, float startAngle, float sweepAngle)
        {
            AddArc((float)rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Appends an arc like <see cref="AddArc(float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddArc(RectangleF rect, float startAngle, float sweepAngle)
        {
            AddArc(rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Appends an arc like <see cref="AddArc(float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddArc(int x, int y, int width, int height, float startAngle, float sweepAngle)
        {
            AddArc((float)x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Appends an arc of the ellipse that fits the bounding rectangle to the current figure. Angles are in degrees,
        /// measured clockwise from the x-axis; sweeps beyond a full turn are clamped to one.
        /// </summary>
        public void AddArc(float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            AppendArc(x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Adds a pie like <see cref="AddPie(float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddPie(Rectangle rect, float startAngle, float sweepAngle)
        {
            AddPie((float)rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Adds a pie like <see cref="AddPie(float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddPie(int x, int y, int width, int height, float startAngle, float sweepAngle)
        {
            AddPie((float)x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Adds a closed figure made of the arc described like in <see cref="AddArc(float, float, float, float, float, float)"/>
        /// and the two lines joining its ends to the ellipse's center.
        /// </summary>
        public void AddPie(float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            StartFigure();
            AppendLinePoint(new PointF(x + width / 2, y + height / 2));
            AppendArc(x, y, width, height, startAngle, sweepAngle);
            CloseFigure();
        }

        /// <summary>
        /// Adds the polygon like <see cref="AddPolygon(PointF[])"/>.
        /// </summary>
        public void AddPolygon(Point[] points)
        {
            AddPolygon(ToPointF(points, nameof(points)));
        }

        /// <summary>
        /// Adds the polygon through the points as a closed figure. At least three points are required.
        /// </summary>
        public void AddPolygon(PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(points);

            if (points.Length < 3)
            {
                throw new ArgumentException("At least three points are required.", nameof(points));
            }

            StartFigure();
            foreach (var point in points)
            {
                AppendLinePoint(point);
            }

            CloseFigure();
        }

        /// <summary>
        /// Appends a cubic Bézier curve like <see cref="AddBezier(float, float, float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddBezier(Point pt1, Point pt2, Point pt3, Point pt4)
        {
            AddBeziers(new PointF[] { pt1, pt2, pt3, pt4 });
        }

        /// <summary>
        /// Appends a cubic Bézier curve like <see cref="AddBezier(float, float, float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddBezier(PointF pt1, PointF pt2, PointF pt3, PointF pt4)
        {
            AddBeziers(new[] { pt1, pt2, pt3, pt4 });
        }

        /// <summary>
        /// Appends a cubic Bézier curve like <see cref="AddBezier(float, float, float, float, float, float, float, float)"/>.
        /// </summary>
        public void AddBezier(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
        {
            AddBezier((float)x1, y1, x2, y2, x3, y3, x4, y4);
        }

        /// <summary>
        /// Appends a cubic Bézier curve to the current figure, from the first point to the fourth, with the second and third as
        /// control points.
        /// </summary>
        public void AddBezier(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
        {
            AddBeziers(new[] { new PointF(x1, y1), new PointF(x2, y2), new PointF(x3, y3), new PointF(x4, y4) });
        }

        /// <summary>
        /// Appends connected cubic Bézier curves like <see cref="AddBeziers(PointF[])"/>.
        /// </summary>
        public void AddBeziers(Point[] points)
        {
            AddBeziers(ToPointF(points, nameof(points)));
        }

        /// <summary>
        /// Appends connected cubic Bézier curves to the current figure: a start point followed by two control points and
        /// an end point per curve, each end point starting the next curve.
        /// </summary>
        public void AddBeziers(PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(points);

            if (points.Length < 4 || (points.Length - 1) % 3 != 0)
            {
                throw new ArgumentException("A series of Bézier curves needs 3n + 1 points, with n at least 1.", nameof(points));
            }

            AppendLinePoint(points[0]);
            for (int i = 1; i < points.Length; i++)
            {
                Append(points[i], PathPointType.Bezier);
            }
        }

        /// <summary>
        /// Appends the points of another path. With <paramref name="connect"/> set, its first figure continues the current
        /// figure of this path, if that is open.
        /// </summary>
        public void AddPath(GraphicsPath addingPath, bool connect)
        {
            ArgumentNullException.ThrowIfNull(addingPath);

            if (addingPath._points.Count == 0)
            {
                return;
            }

            int first = _points.Count;
            bool continueFigure = connect && !_startNewFigure;

            // Copies first, so a path can be added to itself.
            var points = addingPath._points.ToArray();
            var types = addingPath._types.ToArray();
            _points.AddRange(points);
            _types.AddRange(types);

            if (continueFigure && GetPointType(first) == PathPointType.Start)
            {
                _types[first] = (byte)(_types[first] & ~(byte)PathPointType.PathTypeMask | (byte)PathPointType.Line);
            }

            _startNewFigure = IsClosing(_points.Count - 1);
        }

        /// <summary>
        /// Gets the last point of the path. Throws <see cref="ArgumentException"/> if the path is empty.
        /// </summary>
        public PointF GetLastPoint()
        {
            if (_points.Count == 0)
            {
                throw new ArgumentException("The path has no points.");
            }

            return _points[^1];
        }

        /// <summary>
        /// Gets the smallest rectangle that contains the path. Curves are measured by the lines they are drawn with rather than
        /// by their control points, so the bounds can fall short of a curve's extremes by up to a tenth of a pixel. An empty
        /// path has empty bounds.
        /// </summary>
        public RectangleF GetBounds()
        {
            double left = double.PositiveInfinity;
            double top = double.PositiveInfinity;
            double right = double.NegativeInfinity;
            double bottom = double.NegativeInfinity;
            foreach (var figure in Flatten())
            {
                foreach (var (x, y) in figure.Points)
                {
                    left = Math.Min(left, x);
                    top = Math.Min(top, y);
                    right = Math.Max(right, x);
                    bottom = Math.Max(bottom, y);
                }
            }

            return _points.Count == 0
                ? RectangleF.Empty
                : RectangleF.FromLTRB((float)left, (float)top, (float)right, (float)bottom);
        }

        /// <summary>
        /// Tells whether the point lies inside the path, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(Point point)
        {
            return IsVisible((float)point.X, point.Y);
        }

        /// <summary>
        /// Tells whether the point lies inside the path, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(PointF point)
        {
            return IsVisible(point.X, point.Y);
        }

        /// <summary>
        /// Tells whether the point lies inside the path, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(int x, int y)
        {
            return IsVisible((float)x, y);
        }

        /// <summary>
        /// Tells whether the point lies in the area the path encloses under its <see cref="FillMode"/>. Open figures count as closed.
        /// </summary>
        public bool IsVisible(float x, float y)
        {
            int winding = 0;
            foreach (var figure in Flatten())
            {
                var points = figure.Points;
                for (int i = 0; i < points.Count; i++)
                {
                    var (x1, y1) = points[i];
                    var (x2, y2) = points[(i + 1) % points.Count];
                    if ((y1 <= y) != (y2 <= y) && x1 + (y - y1) * (x2 - x1) / (y2 - y1) > x)
                    {
                        winding += y2 > y1 ? 1 : -1;
                    }
                }
            }

            return FillMode == FillMode.Winding ? winding != 0 : (winding & 1) != 0;
        }

        /// <summary>
        /// Transforms every point of the path, control points included, so curves stay the same curves under the transformation.
        /// </summary>
        public void Transform(Matrix matrix)
        {
            ArgumentNullException.ThrowIfNull(matrix);

            var elements = matrix.MatrixElements;
            for (int i = 0; i < _points.Count; i++)
            {
                _points[i] = Matrix.TransformPoint(elements, _points[i]);
            }
        }

        /// <summary>
        /// Removes all points and resets <see cref="FillMode"/> to <see cref="FillMode.Alternate"/>.
        /// </summary>
        public void Reset()
        {
            _points.Clear();
            _types.Clear();
            _fillMode = FillMode.Alternate;
            _startNewFigure = true;
        }

        /// <summary>
        /// Creates a copy of the path, with the same points, types and fill mode.
        /// </summary>
        public object Clone()
        {
            var clone = new GraphicsPath(_points.ToArray(), _types.ToArray(), _fillMode);
            clone._startNewFigure = _startNewFigure;
            return clone;
        }

        /// <summary>
        /// Does nothing: a path holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        /// <summary>
        /// Converts the path into one polyline per figure, splitting curves into lines.
        /// </summary>
        internal List<Figure> Flatten()
        {
            return Flatten(Matrix3x2.Identity);
        }

        /// <summary>
        /// Converts the path into one polyline per figure after transforming its points, so curves are split into lines
        /// with the flatness tolerance measured on the image.
        /// </summary>
        internal List<Figure> Flatten(Matrix3x2 transform)
        {
            var points = transform.IsIdentity ? _points : _points.ConvertAll(p => Matrix.TransformPoint(transform, p));
            var figures = new List<Figure>();
            Figure? figure = null;
            for (int i = 0; i < points.Count; i++)
            {
                if (figure == null || GetPointType(i) == PathPointType.Start)
                {
                    figure = new Figure();
                    figures.Add(figure);
                    figure.Points.Add((points[i].X, points[i].Y));
                }
                else if (GetPointType(i) == PathPointType.Bezier && i + 2 < points.Count
                    && GetPointType(i + 1) == PathPointType.Bezier && GetPointType(i + 2) == PathPointType.Bezier)
                {
                    FlattenBezier(figure.Points, points[i - 1], points[i], points[i + 1], points[i + 2]);
                    i += 2;
                }
                else
                {
                    figure.Points.Add((points[i].X, points[i].Y));
                }

                if (IsClosing(i))
                {
                    figure.IsClosed = true;
                    figure = null;
                }
            }

            return figures;
        }

        private void AppendLinePoint(PointF point)
        {
            if (_startNewFigure)
            {
                Append(point, PathPointType.Start);
                _startNewFigure = false;
            }
            else if (point != _points[^1])
            {
                Append(point, PathPointType.Line);
            }
        }

        private void Append(PointF point, PathPointType type)
        {
            _points.Add(point);
            _types.Add((byte)type);
        }

        // Approximates the arc with one Bézier curve per quarter turn or less.
        private void AppendArc(double x, double y, double width, double height, double startAngle, double sweepAngle)
        {
            double rx = width / 2;
            double ry = height / 2;
            double cx = x + rx;
            double cy = y + ry;
            double sweep = Math.Clamp(sweepAngle, -360, 360);
            int segments = (int)Math.Ceiling(Math.Abs(sweep) / 90);

            double previous = ArcParameter(startAngle, rx, ry);
            AppendLinePoint(PointOnEllipse(cx, cy, rx, ry, previous, 0));
            for (int i = 1; i <= segments; i++)
            {
                double next = ArcParameter(startAngle + sweep * i / segments, rx, ry);
                double k = 4.0 / 3 * Math.Tan((next - previous) / 4);
                Append(PointOnEllipse(cx, cy, rx, ry, previous, k), PathPointType.Bezier);
                Append(PointOnEllipse(cx, cy, rx, ry, next, -k), PathPointType.Bezier);
                Append(PointOnEllipse(cx, cy, rx, ry, next, 0), PathPointType.Bezier);
                previous = next;
            }
        }

        // Angles are measured on the ellipse as drawn, so 45 degrees of a wide ellipse lies on the diagonal from its center.
        // Converts such an angle to the parameter t of the point (rx cos t, ry sin t).
        private static double ArcParameter(double degrees, double rx, double ry)
        {
            double angle = degrees * Math.PI / 180;
            if (rx == 0 || ry == 0)
            {
                return angle;
            }

            // The parameter lies in the same quadrant as the angle, so the correction is less than a quarter turn.
            double parameter = Math.Atan2(Math.Abs(rx) * Math.Sin(angle), Math.Abs(ry) * Math.Cos(angle));
            return angle + Math.IEEERemainder(parameter - angle, 2 * Math.PI);
        }

        // The point at parameter t, moved `tangent` times along the tangent there.
        private static PointF PointOnEllipse(double cx, double cy, double rx, double ry, double t, double tangent)
        {
            double cos = Math.Cos(t);
            double sin = Math.Sin(t);
            return new PointF((float)(cx + rx * (cos - tangent * sin)), (float)(cy + ry * (sin + tangent * cos)));
        }

        private static void FlattenBezier(List<(double X, double Y)> output, PointF p0, PointF p1, PointF p2, PointF p3)
        {
            // The control points' second differences bound the curvature: n equal steps stray at most 3d / (4n²) from the curve.
            double d = Math.Max(
                Length(p0.X - 2.0 * p1.X + p2.X, p0.Y - 2.0 * p1.Y + p2.Y),
                Length(p1.X - 2.0 * p2.X + p3.X, p1.Y - 2.0 * p2.Y + p3.Y));
            double steps = Math.Ceiling(Math.Sqrt(0.75 * d / FlatnessTolerance));
            int count = double.IsFinite(steps) ? (int)Math.Clamp(steps, 1, MaxBezierSegments) : 1;

            for (int i = 1; i <= count; i++)
            {
                double t = (double)i / count;
                double s = 1 - t;
                double a = s * s * s;
                double b = 3 * s * s * t;
                double c = 3 * s * t * t;
                double e = t * t * t;
                output.Add((a * p0.X + b * p1.X + c * p2.X + e * p3.X, a * p0.Y + b * p1.Y + c * p2.Y + e * p3.Y));
            }
        }

        private static double Length(double x, double y)
        {
            return Math.Sqrt(x * x + y * y);
        }

        private PathPointType GetPointType(int index)
        {
            return (PathPointType)(_types[index] & (byte)PathPointType.PathTypeMask);
        }

        private bool IsClosing(int index)
        {
            return (_types[index] & (byte)PathPointType.CloseSubpath) != 0;
        }

        private static PointF[] ToPointF(Point[] points, string paramName)
        {
            ArgumentNullException.ThrowIfNull(points, paramName);
            return Array.ConvertAll(points, p => (PointF)p);
        }

        internal sealed class Figure
        {
            public List<(double X, double Y)> Points { get; } = new();

            public bool IsClosed { get; set; }
        }
    }
}
