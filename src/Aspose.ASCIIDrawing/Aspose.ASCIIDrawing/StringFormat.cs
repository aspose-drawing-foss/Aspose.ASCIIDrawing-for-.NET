using System.ComponentModel;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Alignment, wrapping, clipping and trimming options for <see cref="Graphics.DrawString(string?, Font, Brush, System.Drawing.RectangleF, StringFormat?)"/>
    /// and <see cref="Graphics.MeasureString(string?, Font, System.Drawing.SizeF, StringFormat?)"/>.
    /// </summary>
    public sealed class StringFormat : ICloneable, IDisposable
    {
        private StringAlignment _alignment;
        private StringAlignment _lineAlignment;
        private StringTrimming _trimming = StringTrimming.Character;

        /// <summary>
        /// Creates the default format, like <see cref="GenericDefault"/>.
        /// </summary>
        public StringFormat()
        {
        }

        /// <summary>
        /// Creates the default format with the given flags.
        /// </summary>
        public StringFormat(StringFormatFlags options)
        {
            FormatFlags = options;
        }

        /// <summary>
        /// Accepted for compatibility; the language does not affect the layout.
        /// </summary>
        public StringFormat(StringFormatFlags options, int language)
            : this(options)
        {
        }

        /// <summary>
        /// Creates a copy of the format.
        /// </summary>
        public StringFormat(StringFormat format)
        {
            ArgumentNullException.ThrowIfNull(format);
            _alignment = format._alignment;
            _lineAlignment = format._lineAlignment;
            _trimming = format._trimming;
            FormatFlags = format.FormatFlags;
        }

        /// <summary>
        /// The default format: near alignment, wrapping, clipping and <see cref="StringTrimming.Character"/>. Each call
        /// returns a new instance.
        /// </summary>
        public static StringFormat GenericDefault => new();

        /// <summary>
        /// A format without clipping or trimming. Each call returns a new instance.
        /// </summary>
        public static StringFormat GenericTypographic => new(StringFormatFlags.FitBlackBox | StringFormatFlags.LineLimit | StringFormatFlags.NoClip)
        {
            Trimming = StringTrimming.None,
        };

        /// <summary>
        /// The horizontal alignment of each line.
        /// </summary>
        public StringAlignment Alignment
        {
            get => _alignment;
            set => _alignment = Validate(value);
        }

        /// <summary>
        /// The vertical alignment of the block of lines.
        /// </summary>
        public StringAlignment LineAlignment
        {
            get => _lineAlignment;
            set => _lineAlignment = Validate(value);
        }

        /// <summary>
        /// Options for wrapping, clipping and line limits.
        /// </summary>
        public StringFormatFlags FormatFlags { get; set; }

        /// <summary>
        /// How text that does not fit the layout rectangle is cut short.
        /// </summary>
        public StringTrimming Trimming
        {
            get => _trimming;
            set
            {
                if (!Enum.IsDefined(value))
                {
                    throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(StringTrimming));
                }

                _trimming = value;
            }
        }

        /// <summary>
        /// Creates a copy of the format.
        /// </summary>
        public object Clone()
        {
            return new StringFormat(this);
        }

        /// <summary>
        /// Does nothing: a format holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        /// <summary>
        /// Returns a description of the format and its flags.
        /// </summary>
        public override string ToString()
        {
            return $"[StringFormat, FormatFlags={FormatFlags}]";
        }

        internal bool HasFlag(StringFormatFlags flag)
        {
            return (FormatFlags & flag) != 0;
        }

        private static StringAlignment Validate(StringAlignment value)
        {
            if (!Enum.IsDefined(value))
            {
                throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(StringAlignment));
            }

            return value;
        }
    }
}
