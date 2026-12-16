using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Draws lines and the outlines of shapes, with a color, width, dash pattern, caps and joins.
    /// </summary>
    public sealed class Pen : ICloneable, IDisposable
    {
        // Corners whose miter would reach farther than this many half widths are beveled, as with GDI+ pens.
        internal const float DefaultMiterLimit = 10;

        // Set for the shared pens of the Pens class, which must not be changed.
        private readonly bool _immutable;
        private Color _color;
        private float _width;
        private DashStyle _dashStyle;
        private float[] _customDashPattern = { 1 };
        private float _dashOffset;
        private DashCap _dashCap;
        private LineCap _startCap;
        private LineCap _endCap;
        private LineJoin _lineJoin;
        private float _miterLimit = DefaultMiterLimit;

        /// <summary>
        /// Creates a solid pen of the color, one pixel wide.
        /// </summary>
        public Pen(Color color)
            : this(color, 1)
        {
        }

        /// <summary>
        /// Creates a solid pen of the color and width in pixels.
        /// </summary>
        public Pen(Color color, float width)
        {
            _color = color;
            _width = width;
        }

        internal Pen(Color color, bool immutable)
            : this(color)
        {
            _immutable = immutable;
        }

        private Pen(Pen other)
        {
            _color = other._color;
            _width = other._width;
            _dashStyle = other._dashStyle;
            _customDashPattern = other._customDashPattern;
            _dashOffset = other._dashOffset;
            _dashCap = other._dashCap;
            _startCap = other._startCap;
            _endCap = other._endCap;
            _lineJoin = other._lineJoin;
            _miterLimit = other._miterLimit;
        }

        /// <summary>
        /// The pen's color. Setting it, or any other property, throws <see cref="ArgumentException"/> for the shared pens
        /// of <see cref="Pens"/>.
        /// </summary>
        public Color Color
        {
            get => _color;
            set
            {
                ThrowIfImmutable();
                _color = value;
            }
        }

        /// <summary>
        /// Line width in pixels. Widths of 1 or less draw a line exactly one pixel thick.
        /// </summary>
        public float Width
        {
            get => _width;
            set
            {
                ThrowIfImmutable();
                _width = value;
            }
        }

        /// <summary>
        /// The dash pattern. Dashes follow the line around corners and along curves; on a one-pixel line each pixel is
        /// kept or left out by where along the line it lies.
        /// </summary>
        public DashStyle DashStyle
        {
            get => _dashStyle;
            set
            {
                ThrowIfImmutable();
                _dashStyle = Validate(value, nameof(value));
            }
        }

        /// <summary>
        /// The lengths of the dashes and the gaps between them, in turn, in multiples of the pen's width (or of one pixel
        /// for thinner pens). Setting it makes <see cref="DashStyle"/> <see cref="DashStyle.Custom"/>; getting it for a
        /// solid pen returns an empty array.
        /// </summary>
        public float[] DashPattern
        {
            get => (float[])Pattern.Clone();
            set
            {
                ThrowIfImmutable();
                ArgumentNullException.ThrowIfNull(value);

                if (value.Length == 0 || Array.Exists(value, d => !(d > 0) || !float.IsFinite(d)))
                {
                    throw new ArgumentException("A dash pattern needs at least one length, and all lengths must be positive and finite.", nameof(value));
                }

                _customDashPattern = (float[])value.Clone();
                _dashStyle = DashStyle.Custom;
            }
        }

        /// <summary>
        /// How far into the dash pattern the line starts, in multiples of the pen's width (or of one pixel for thinner pens).
        /// </summary>
        public float DashOffset
        {
            get => _dashOffset;
            set
            {
                ThrowIfImmutable();
                _dashOffset = value;
            }
        }

        /// <summary>
        /// The shape of the ends of each dash, for pens wider than one pixel.
        /// </summary>
        public DashCap DashCap
        {
            get => _dashCap;
            set
            {
                ThrowIfImmutable();
                _dashCap = Validate(value, nameof(value));
            }
        }

        /// <summary>
        /// The shape drawn at the start of an open line.
        /// </summary>
        public LineCap StartCap
        {
            get => _startCap;
            set
            {
                ThrowIfImmutable();
                _startCap = Validate(value, nameof(value));
            }
        }

        /// <summary>
        /// The shape drawn at the end of an open line.
        /// </summary>
        public LineCap EndCap
        {
            get => _endCap;
            set
            {
                ThrowIfImmutable();
                _endCap = Validate(value, nameof(value));
            }
        }

        /// <summary>
        /// How the corners between connected lines are drawn.
        /// </summary>
        public LineJoin LineJoin
        {
            get => _lineJoin;
            set
            {
                ThrowIfImmutable();
                _lineJoin = Validate(value, nameof(value));
            }
        }

        /// <summary>
        /// How far, in half widths of the pen, a mitered corner may reach before it is beveled or clipped. Values below 1
        /// count as 1.
        /// </summary>
        public float MiterLimit
        {
            get => _miterLimit;
            set
            {
                ThrowIfImmutable();
                _miterLimit = float.IsNaN(value) ? DefaultMiterLimit : Math.Max(value, 1);
            }
        }

        /// <summary>
        /// The pattern used for drawing; empty for a solid pen.
        /// </summary>
        internal float[] Pattern => _dashStyle switch
        {
            DashStyle.Dash => new float[] { 3, 1 },
            DashStyle.Dot => new float[] { 1, 1 },
            DashStyle.DashDot => new float[] { 3, 1, 1, 1 },
            DashStyle.DashDotDot => new float[] { 3, 1, 1, 1, 1, 1 },
            DashStyle.Custom => _customDashPattern,
            _ => Array.Empty<float>(),
        };

        /// <summary>
        /// Sets <see cref="StartCap"/>, <see cref="EndCap"/> and <see cref="DashCap"/> at once.
        /// </summary>
        public void SetLineCap(LineCap startCap, LineCap endCap, DashCap dashCap)
        {
            ThrowIfImmutable();
            _startCap = Validate(startCap, nameof(startCap));
            _endCap = Validate(endCap, nameof(endCap));
            _dashCap = Validate(dashCap, nameof(dashCap));
        }

        /// <summary>
        /// Creates a pen with the same properties. The copy can be changed even if this pen cannot.
        /// </summary>
        public object Clone()
        {
            return new Pen(this);
        }

        /// <summary>
        /// Does nothing: a pen holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        private static T Validate<T>(T value, string paramName)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(value))
            {
                throw new InvalidEnumArgumentException(paramName, Convert.ToInt32(value), typeof(T));
            }

            return value;
        }

        private void ThrowIfImmutable()
        {
            if (_immutable)
            {
                throw new ArgumentException("Changes cannot be made to a shared Pen. Clone it to get a pen that can be changed.");
            }
        }
    }
}
