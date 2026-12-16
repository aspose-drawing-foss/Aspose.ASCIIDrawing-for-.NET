using System.ComponentModel;
using System.Drawing;

namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Fills with colors blended from a start color to an end color along a line, repeating beyond its ends as
    /// <see cref="WrapMode"/> says. The gradient is in world coordinates, so the world transformation moves and turns it with
    /// the shapes. Each pixel takes the color at the middle of its area; the four channels are blended linearly. Saved as
    /// text, a gradient from white to black runs across the whole character ramp.
    /// </summary>
    public sealed class LinearGradientBrush : Brush
    {
        // The position along the gradient, 0 at the start color and 1 at the end color, is t = X * x + Y * y + Offset.
        private readonly double _x;
        private readonly double _y;
        private readonly double _offset;
        private Color[] _colors;
        private WrapMode _wrapMode = WrapMode.Tile;

        /// <summary>
        /// Creates a gradient between two points, like <see cref="LinearGradientBrush(PointF, PointF, Color, Color)"/>.
        /// </summary>
        public LinearGradientBrush(Point point1, Point point2, Color color1, Color color2)
            : this((PointF)point1, (PointF)point2, color1, color2)
        {
        }

        /// <summary>
        /// Creates a gradient that has <paramref name="color1"/> at the first point and <paramref name="color2"/> at the
        /// second, with lines of equal color at right angles to the line between them.
        /// </summary>
        public LinearGradientBrush(PointF point1, PointF point2, Color color1, Color color2)
        {
            double dx = point2.X - (double)point1.X;
            double dy = point2.Y - (double)point1.Y;
            double lengthSquared = dx * dx + dy * dy;
            if (!(lengthSquared > 0) || !double.IsFinite(lengthSquared))
            {
                throw new ArgumentException("The points must be different and finite.");
            }

            _x = dx / lengthSquared;
            _y = dy / lengthSquared;
            _offset = -(point1.X * _x + point1.Y * _y);
            _colors = new[] { color1, color2 };
            Rectangle = RectangleF.FromLTRB(Math.Min(point1.X, point2.X), Math.Min(point1.Y, point2.Y), Math.Max(point1.X, point2.X), Math.Max(point1.Y, point2.Y));
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction the mode names, like
        /// <see cref="LinearGradientBrush(RectangleF, Color, Color, LinearGradientMode)"/>.
        /// </summary>
        public LinearGradientBrush(Rectangle rect, Color color1, Color color2, LinearGradientMode linearGradientMode)
            : this((RectangleF)rect, color1, color2, linearGradientMode)
        {
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction the mode names. Diagonal modes run from corner to
        /// corner, as with <see cref="LinearGradientBrush(RectangleF, Color, Color, float, bool)"/> and a scaled angle.
        /// </summary>
        public LinearGradientBrush(RectangleF rect, Color color1, Color color2, LinearGradientMode linearGradientMode)
            : this(rect, color1, color2, ModeAngle(linearGradientMode), true)
        {
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction of the angle, not scaled to the rectangle, like
        /// <see cref="LinearGradientBrush(RectangleF, Color, Color, float, bool)"/>.
        /// </summary>
        public LinearGradientBrush(Rectangle rect, Color color1, Color color2, float angle)
            : this((RectangleF)rect, color1, color2, angle, false)
        {
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction of the angle, not scaled to the rectangle, like
        /// <see cref="LinearGradientBrush(RectangleF, Color, Color, float, bool)"/>.
        /// </summary>
        public LinearGradientBrush(RectangleF rect, Color color1, Color color2, float angle)
            : this(rect, color1, color2, angle, false)
        {
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction of the angle, like
        /// <see cref="LinearGradientBrush(RectangleF, Color, Color, float, bool)"/>.
        /// </summary>
        public LinearGradientBrush(Rectangle rect, Color color1, Color color2, float angle, bool isAngleScaleable)
            : this((RectangleF)rect, color1, color2, angle, isAngleScaleable)
        {
        }

        /// <summary>
        /// Creates a gradient across the rectangle in the direction of the angle, in degrees clockwise from the x-axis:
        /// <paramref name="color1"/> at the corner that comes first in that direction and <paramref name="color2"/> at the one
        /// that comes last. With <paramref name="isAngleScaleable"/> set the angle is measured as if the rectangle were a
        /// square, so 45 degrees runs from corner to corner with lines of equal color along the other diagonal.
        /// </summary>
        public LinearGradientBrush(RectangleF rect, Color color1, Color color2, float angle, bool isAngleScaleable)
        {
            if (!(rect.Width > 0 && rect.Height > 0) || !float.IsFinite(rect.Width) || !float.IsFinite(rect.Height))
            {
                throw new ArgumentException("The rectangle must have a positive, finite width and height.", nameof(rect));
            }

            double radians = angle * Math.PI / 180;
            double cos = Math.Cos(radians);
            double sin = Math.Sin(radians);

            // Projections onto the direction are measured in rectangle units when the angle is scaled.
            double x = isAngleScaleable ? cos / rect.Width : cos;
            double y = isAngleScaleable ? sin / rect.Height : sin;
            double[] corners =
            {
                rect.Left * x + rect.Top * y,
                rect.Right * x + rect.Top * y,
                rect.Left * x + rect.Bottom * y,
                rect.Right * x + rect.Bottom * y,
            };
            double min = corners.Min();
            double span = corners.Max() - min;
            _x = x / span;
            _y = y / span;
            _offset = -min / span;
            _colors = new[] { color1, color2 };
            Rectangle = rect;
        }

        private LinearGradientBrush(LinearGradientBrush other)
        {
            _x = other._x;
            _y = other._y;
            _offset = other._offset;
            _colors = (Color[])other._colors.Clone();
            _wrapMode = other._wrapMode;
            Rectangle = other.Rectangle;
            GammaCorrection = other.GammaCorrection;
        }

        /// <summary>
        /// The start and end colors.
        /// </summary>
        public Color[] LinearColors
        {
            get => (Color[])_colors.Clone();
            set
            {
                ArgumentNullException.ThrowIfNull(value);

                if (value.Length < 2)
                {
                    throw new ArgumentException("Two colors are required.", nameof(value));
                }

                _colors = new[] { value[0], value[1] };
            }
        }

        /// <summary>
        /// The rectangle the gradient was defined on; for a gradient between two points, the rectangle they span.
        /// </summary>
        public RectangleF Rectangle { get; }

        /// <summary>
        /// How the gradient continues beyond its ends; <see cref="WrapMode.Clamp"/> is not allowed, as in GDI+.
        /// </summary>
        public WrapMode WrapMode
        {
            get => _wrapMode;
            set
            {
                if (!Enum.IsDefined(value))
                {
                    throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(WrapMode));
                }

                if (value == WrapMode.Clamp)
                {
                    throw new ArgumentException("A linear gradient cannot use WrapMode.Clamp.", nameof(value));
                }

                _wrapMode = value;
            }
        }

        /// <summary>
        /// Accepted for compatibility; colors are always blended linearly.
        /// </summary>
        public bool GammaCorrection { get; set; }

        /// <summary>
        /// Creates a brush with the same gradient, colors and settings.
        /// </summary>
        public override object Clone()
        {
            return new LinearGradientBrush(this);
        }

        internal override Color GetColor(int x, int y, in BrushContext context)
        {
            var (worldX, worldY) = context.ToWorld(x, y);
            double t = worldX * _x + worldY * _y + _offset;
            if (!double.IsFinite(t))
            {
                return _colors[0];
            }

            t = _wrapMode == WrapMode.Tile ? t - Math.Floor(t) : 1 - Math.Abs(t - 2 * Math.Floor(t / 2) - 1);
            Color start = _colors[0];
            Color end = _colors[1];
            return Color.FromArgb(Lerp(start.A, end.A, t), Lerp(start.R, end.R, t), Lerp(start.G, end.G, t), Lerp(start.B, end.B, t));
        }

        private static int Lerp(int from, int to, double t)
        {
            return (int)Math.Round(from + (to - from) * t, MidpointRounding.AwayFromZero);
        }

        private static float ModeAngle(LinearGradientMode mode)
        {
            return mode switch
            {
                LinearGradientMode.Horizontal => 0,
                LinearGradientMode.Vertical => 90,
                LinearGradientMode.ForwardDiagonal => 45,
                LinearGradientMode.BackwardDiagonal => 135,
                _ => throw new InvalidEnumArgumentException("linearGradientMode", (int)mode, typeof(LinearGradientMode)),
            };
        }
    }
}
