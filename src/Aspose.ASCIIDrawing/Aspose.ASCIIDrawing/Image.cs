using System.Drawing;
using System.Text;
using Aspose.ASCIIDrawing.Imaging;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// The base class of images. An image is saved and loaded as text, one character per pixel: pixels holding text are
    /// written as their character, and the others as a character from " .:-=+*#%@" by how dark they are on white paper.
    /// </summary>
    public abstract class Image : ICloneable, IDisposable
    {
        // Characters ordered from lightest to darkest; a pixel is drawn as ink on white paper.
        private const string Ramp = " .:-=+*#%@";

        private protected Image(int width, int height)
        {
            if (width <= 0)
            {
                throw new ArgumentException("Width must be greater than zero.", nameof(width));
            }

            if (height <= 0)
            {
                throw new ArgumentException("Height must be greater than zero.", nameof(height));
            }

            Width = width;
            Height = height;
        }

        /// <summary>
        /// The width in pixels, which is the number of characters in each saved line.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// The height in pixels, which is the number of saved lines.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// The width and height in pixels.
        /// </summary>
        public Size Size => new(Width, Height);

        /// <summary>
        /// The size in pixels, as GDI+ reports it for bitmaps.
        /// </summary>
        public SizeF PhysicalDimension => new(Width, Height);

        /// <summary>
        /// Always <see cref="PixelFormat.Format32bppArgb"/>: every bitmap stores 32-bit ARGB pixels plus text.
        /// </summary>
        public PixelFormat PixelFormat => PixelFormat.Format32bppArgb;

        /// <summary>
        /// The horizontal resolution in dots per inch, 96 unless set with <see cref="Bitmap.SetResolution(float, float)"/>.
        /// Accepted for compatibility; it does not affect drawing or saving.
        /// </summary>
        public float HorizontalResolution { get; private protected set; } = DefaultResolution;

        /// <summary>
        /// The vertical resolution in dots per inch, 96 unless set with <see cref="Bitmap.SetResolution(float, float)"/>.
        /// Accepted for compatibility; it does not affect drawing or saving.
        /// </summary>
        public float VerticalResolution { get; private protected set; } = DefaultResolution;

        // The resolution GDI+ gives images that do not record one.
        internal const float DefaultResolution = 96;

        /// <summary>
        /// Loads an image from a text file in the format <see cref="Save(string)"/> writes, as a <see cref="Bitmap"/>.
        /// </summary>
        public static Image FromFile(string filename)
        {
            return new Bitmap(filename);
        }

        /// <summary>
        /// Accepted for compatibility; text files carry no color management.
        /// </summary>
        public static Image FromFile(string filename, bool useEmbeddedColorManagement)
        {
            return FromFile(filename);
        }

        /// <summary>
        /// Loads an image from text in the format <see cref="Save(Stream)"/> writes, read from the stream's current position
        /// to its end. The stream is left open.
        /// </summary>
        public static Image FromStream(Stream stream)
        {
            return new Bitmap(stream);
        }

        /// <summary>
        /// Loads an image like <see cref="FromStream(Stream)"/>. The flag is accepted for compatibility; text carries no color
        /// management.
        /// </summary>
        public static Image FromStream(Stream stream, bool useEmbeddedColorManagement)
        {
            return FromStream(stream);
        }

        /// <summary>
        /// Loads an image like <see cref="FromStream(Stream)"/>. The flags are accepted for compatibility; text carries no
        /// color management, and the text is always read in full.
        /// </summary>
        public static Image FromStream(Stream stream, bool useEmbeddedColorManagement, bool validateImageData)
        {
            return FromStream(stream);
        }

        /// <summary>
        /// Creates a copy of the image, pixels and text included.
        /// </summary>
        public object Clone()
        {
            return new Bitmap(this);
        }

        /// <summary>
        /// Saves the image as a UTF-8 text file: one line per pixel row, one character per pixel.
        /// Pixels holding text are written as that text's character.
        /// </summary>
        public void Save(string filename)
        {
            File.WriteAllText(filename, ToString());
        }

        /// <summary>
        /// Writes the image to the stream as UTF-8 text without a byte order mark, in the format of <see cref="Save(string)"/>.
        /// The stream is left open.
        /// </summary>
        public void Save(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true);
            writer.Write(ToString());
        }

        /// <summary>
        /// Returns the image as text, exactly as <see cref="Save(string)"/> writes it.
        /// </summary>
        public override string ToString()
        {
            var text = new StringBuilder((Width + Environment.NewLine.Length) * Height);
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char c = GetCharCore(x, y);
                    text.Append(c != '\0' ? c : ToChar(GetPixelCore(x, y)));
                }

                text.AppendLine();
            }

            return text.ToString();
        }

        /// <summary>
        /// Does nothing: an image holds no unmanaged resources. Kept for compatibility.
        /// </summary>
        public virtual void Dispose()
        {
        }

        internal abstract Color GetPixelCore(int x, int y);

        /// <summary>
        /// Sets the pixel's color and clears any text character it holds.
        /// </summary>
        internal abstract void SetPixelCore(int x, int y, Color color);

        /// <summary>
        /// Returns the text character drawn at the pixel, or '\0' if there is none.
        /// </summary>
        internal abstract char GetCharCore(int x, int y);

        internal abstract void SetCharCore(int x, int y, char c);

        /// <summary>
        /// The pixel a saved character stands for, so that saving it again writes the same character: a space is a
        /// transparent pixel, another character of the ramp an opaque gray of its darkness, and any other character opaque
        /// black text.
        /// </summary>
        internal static (Color Color, char Char) FromChar(char c)
        {
            int darkness = Ramp.IndexOf(c);
            if (c == ' ' || c == '\0')
            {
                return (Color.Transparent, '\0');
            }

            if (darkness < 0)
            {
                return (Color.Black, c);
            }

            int gray = (int)Math.Round(255 * (1 - darkness / (double)(Ramp.Length - 1)));
            return (Color.FromArgb(gray, gray, gray), '\0');
        }

        private static char ToChar(Color color)
        {
            double luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            double darkness = (1 - luminance) * color.A / 255;
            return Ramp[(int)Math.Round(darkness * (Ramp.Length - 1))];
        }
    }
}
