using System.Drawing;
using Aspose.ASCIIDrawing;

namespace Examples
{
    /// <summary>
    /// Laying out text in boxes: alignment, word wrapping, trimming with ellipses, and measuring text to size a box around
    /// it. Text is drawn one character per pixel, so the layout rectangles are measured in characters.
    /// </summary>
    internal static class TextLayout
    {
        private const string Sample = "The quick brown fox jumps over the lazy dog.";

        public static Bitmap Create()
        {
            var bitmap = new Bitmap(72, 22);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            graphics.Clear(Color.White);

            // Row 1: the same text in three boxes, wrapped to the box and aligned in it.
            var alignments = new[] { StringAlignment.Near, StringAlignment.Center, StringAlignment.Far };
            for (int i = 0; i < alignments.Length; i++)
            {
                var box = new Rectangle(i * 24, 0, 22, 7);
                using var format = new StringFormat { Alignment = alignments[i], LineAlignment = alignments[i] };
                DrawBox(graphics, font, box, $"{alignments[i]}/{alignments[i]}", Sample, format);
            }

            // Row 2: text too long for a one-line box, shortened in different ways.
            var trimmings = new[] { StringTrimming.Character, StringTrimming.EllipsisWord, StringTrimming.EllipsisPath };
            // Only display text for the EllipsisPath box: no file is opened or needs to exist.
            const string samplePath = @"C:\Projects\Reports\2026\Quarterly\summary.txt";
            for (int i = 0; i < trimmings.Length; i++)
            {
                var box = new Rectangle(i * 24, 9, 22, 2);
                using var format = new StringFormat(StringFormatFlags.NoWrap) { Trimming = trimmings[i] };
                DrawBox(graphics, font, box, trimmings[i].ToString(), trimmings[i] == StringTrimming.EllipsisPath ? samplePath : Sample, format);
            }

            // Row 3: MeasureString tells how much room a text needs, here to fit a frame snugly around a label.
            string label = "Sized with MeasureString:\nthe frame fits the text.";
            SizeF size = graphics.MeasureString(label, font);
            var frame = new Rectangle(2, 14, (int)size.Width + 3, (int)size.Height + 1);
            graphics.DrawRectangle(Pens.Black, frame);
            graphics.DrawString(label, font, Brushes.Black, frame.X + 2, frame.Y + 1);

            // A label drawn from a point can be right-aligned to it, handy for numbers in a column.
            using var right = new StringFormat { Alignment = StringAlignment.Far };
            graphics.DrawString("Right-aligned", font, Brushes.Black, 71, 15, right);
            graphics.DrawString("to a point:", font, Brushes.Black, 71, 16, right);
            graphics.DrawString("1,234.50", font, Brushes.Black, 71, 18, right);
            graphics.DrawString("98.00", font, Brushes.Black, 71, 19, right);
            graphics.DrawString("15,000.75", font, Brushes.Black, 71, 20, right);

            return bitmap;
        }

        // Draws a frame with a caption on its top edge and the text inside it.
        private static void DrawBox(Graphics graphics, Font font, Rectangle box, string caption, string text, StringFormat format)
        {
            graphics.DrawRectangle(Pens.DarkGray, box);
            graphics.DrawString($" {caption} ", font, Brushes.Black, box.X + 1, box.Y);
            // The outline covers columns X and X + Width, so the inside starts at X + 1; one more column of padding on
            // each side keeps the text off the frame.
            graphics.DrawString(text, font, Brushes.Black, new RectangleF(box.X + 2, box.Y + 1, box.Width - 3, box.Height - 1), format);
        }
    }
}
