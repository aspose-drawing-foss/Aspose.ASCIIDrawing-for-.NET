using System.ComponentModel;
using System.Drawing;
using System.Text;
using Aspose.ASCIIDrawing.Imaging;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// An image made of pixels, each holding a 32-bit ARGB color and, where text was drawn, a character.
    /// </summary>
    public class Bitmap : Image
    {
        private readonly int[] _pixels;

        // Text drawn with Graphics.DrawString, '\0' where the pixel holds no text.
        private readonly char[] _chars;

        /// <summary>
        /// Creates a transparent bitmap of the given size in pixels.
        /// </summary>
        public Bitmap(int width, int height)
            : base(width, height)
        {
            _pixels = new int[width * height];
            _chars = new char[width * height];
        }

        /// <summary>
        /// Creates a bitmap like <see cref="Bitmap(int, int)"/>. The format is accepted for compatibility: the bitmap stores
        /// 32-bit ARGB pixels and starts transparent whatever format is asked for.
        /// </summary>
        public Bitmap(int width, int height, PixelFormat format)
            : this(width, height)
        {
            if (!Enum.IsDefined(format))
            {
                throw new InvalidEnumArgumentException(nameof(format), (int)format, typeof(PixelFormat));
            }
        }

        /// <summary>
        /// Creates a copy of the image, pixels, text and resolution included.
        /// </summary>
        public Bitmap(Image original)
            : this(original?.Width ?? throw new ArgumentNullException(nameof(original)), original.Height)
        {
            HorizontalResolution = original.HorizontalResolution;
            VerticalResolution = original.VerticalResolution;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _pixels[y * Width + x] = original.GetPixelCore(x, y).ToArgb();
                    _chars[y * Width + x] = original.GetCharCore(x, y);
                }
            }
        }

        /// <summary>
        /// Creates a copy of the image stretched to the size, like <see cref="Bitmap(Image, int, int)"/>.
        /// </summary>
        public Bitmap(Image original, Size newSize)
            : this(original, newSize.Width, newSize.Height)
        {
        }

        /// <summary>
        /// Creates a copy of the image stretched to the size, like <see cref="Graphics.DrawImage(Image, int, int, int, int)"/>
        /// would draw it on a transparent bitmap.
        /// </summary>
        public Bitmap(Image original, int width, int height)
            : this(width, height)
        {
            ArgumentNullException.ThrowIfNull(original);

            using var graphics = Graphics.FromImage(this);
            graphics.DrawImage(original, 0, 0, width, height);
        }

        /// <summary>
        /// Loads a bitmap from a text file in the format <see cref="Image.Save(string)"/> writes: one row per line, as wide
        /// as the longest line, with shorter lines padded with spaces. Spaces become transparent pixels, the other characters
        /// of the ramp opaque grays, and any other character opaque black text, so saving the bitmap writes the same text.
        /// </summary>
        public Bitmap(string filename)
            : this(ParseRows(File.ReadAllText(filename ?? throw new ArgumentNullException(nameof(filename)))))
        {
        }

        /// <summary>
        /// Loads a bitmap like <see cref="Bitmap(string)"/>, from text read from the stream's current position to its end.
        /// The stream is left open.
        /// </summary>
        public Bitmap(Stream stream)
            : this(ParseRows(ReadToEnd(stream ?? throw new ArgumentNullException(nameof(stream)))))
        {
        }

        private Bitmap(string[] rows)
            : this(rows.Max(r => r.Length), rows.Length)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    var (color, c) = FromChar(rows[y][x]);
                    _pixels[y * Width + x] = color.ToArgb();
                    _chars[y * Width + x] = c;
                }
            }
        }

        /// <summary>
        /// Creates a copy of the bitmap, pixels and text included.
        /// </summary>
        public new Bitmap Clone()
        {
            return new Bitmap(this);
        }

        /// <summary>
        /// Sets the resolution reported by <see cref="Image.HorizontalResolution"/> and <see cref="Image.VerticalResolution"/>.
        /// Accepted for compatibility; it does not affect drawing or saving.
        /// </summary>
        public void SetResolution(float xDpi, float yDpi)
        {
            if (!(xDpi > 0) || !float.IsFinite(xDpi))
            {
                throw new ArgumentException("Resolution must be positive and finite.", nameof(xDpi));
            }

            if (!(yDpi > 0) || !float.IsFinite(yDpi))
            {
                throw new ArgumentException("Resolution must be positive and finite.", nameof(yDpi));
            }

            HorizontalResolution = xDpi;
            VerticalResolution = yDpi;
        }

        /// <summary>
        /// Gets the color of the pixel. Throws <see cref="ArgumentOutOfRangeException"/> if the pixel is outside the bitmap.
        /// </summary>
        public Color GetPixel(int x, int y)
        {
            return Color.FromArgb(_pixels[IndexOf(x, y)]);
        }

        /// <summary>
        /// Sets the color of the pixel and clears any text it held. Throws <see cref="ArgumentOutOfRangeException"/> if the
        /// pixel is outside the bitmap.
        /// </summary>
        public void SetPixel(int x, int y, Color color)
        {
            int index = IndexOf(x, y);
            _pixels[index] = color.ToArgb();
            _chars[index] = '\0';
        }

        internal override Color GetPixelCore(int x, int y)
        {
            return Color.FromArgb(_pixels[y * Width + x]);
        }

        internal override void SetPixelCore(int x, int y, Color color)
        {
            _pixels[y * Width + x] = color.ToArgb();
            _chars[y * Width + x] = '\0';
        }

        internal override char GetCharCore(int x, int y)
        {
            return _chars[y * Width + x];
        }

        internal override void SetCharCore(int x, int y, char c)
        {
            _chars[y * Width + x] = c;
        }

        // Splits text into rows at line breaks; the break after the last row is optional.
        private static string[] ParseRows(string text)
        {
            var rows = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            if (rows.Length > 1 && rows[^1].Length == 0)
            {
                rows = rows[..^1];
            }

            if (rows.All(r => r.Length == 0))
            {
                throw new ArgumentException("The text holds no image: it has no characters.");
            }

            return rows;
        }

        private static string ReadToEnd(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            return reader.ReadToEnd();
        }

        private int IndexOf(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                throw new ArgumentOutOfRangeException(nameof(x), x, "Parameter must be positive and < Width.");
            }

            if (y < 0 || y >= Height)
            {
                throw new ArgumentOutOfRangeException(nameof(y), y, "Parameter must be positive and < Height.");
            }

            return y * Width + x;
        }
    }
}
