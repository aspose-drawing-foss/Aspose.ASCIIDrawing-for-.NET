using System.Drawing;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// A brush that fills with a single color.
    /// </summary>
    public sealed class SolidBrush : Brush
    {
        // Set for the shared brushes of the Brushes class, which must not be changed.
        private readonly bool _immutable;
        private Color _color;

        /// <summary>
        /// Creates a brush of the color.
        /// </summary>
        public SolidBrush(Color color)
        {
            _color = color;
        }

        internal SolidBrush(Color color, bool immutable)
            : this(color)
        {
            _immutable = immutable;
        }

        /// <summary>
        /// The brush's color. Setting it throws <see cref="ArgumentException"/> for the shared brushes of <see cref="Brushes"/>.
        /// </summary>
        public Color Color
        {
            get => _color;
            set
            {
                if (_immutable)
                {
                    throw new ArgumentException("Changes cannot be made to a shared SolidBrush. Clone it to get a brush that can be changed.");
                }

                _color = value;
            }
        }

        /// <summary>
        /// Creates a brush with the same color. The copy can be changed even if this brush cannot.
        /// </summary>
        public override object Clone()
        {
            return new SolidBrush(_color);
        }

        internal override Color GetColor(int x, int y, in BrushContext context)
        {
            return _color;
        }
    }
}
