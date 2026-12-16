using System.Drawing;
using Aspose.ASCIIDrawing;

namespace Examples
{
    /// <summary>
    /// The smallest useful program: create a bitmap, draw on it through a <see cref="Graphics"/>, and get the result as text.
    /// If you know System.Drawing, you already know the API: only the namespace changes. Every pixel becomes one character
    /// of the output, darker colors become denser characters, and text is written into the pixels as-is.
    /// </summary>
    internal static class QuickStart
    {
        public static Bitmap Create()
        {
            // One pixel is one character: this bitmap is 40 columns by 9 rows of text.
            var bitmap = new Bitmap(40, 9);

            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);

                // A one-pixel black frame around the edge. As in System.Drawing, the outline covers width + 1 pixels.
                graphics.DrawRectangle(Pens.Black, 0, 0, bitmap.Width - 1, bitmap.Height - 1);

                // Text is drawn one character per pixel, so the font is only there for API compatibility.
                using var font = new Font("Consolas", 10);
                using var centered = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                };
                graphics.DrawString("Hello, ASCII drawing!\nOne pixel = one character.", font, Brushes.Black,
                    new RectangleF(1, 1, bitmap.Width - 2, bitmap.Height - 2), centered);
            }

            // bitmap.ToString() returns the picture as text; bitmap.Save("hello.txt") writes the same text to a file.
            return bitmap;
        }
    }
}
