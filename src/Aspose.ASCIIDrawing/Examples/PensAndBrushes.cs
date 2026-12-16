using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// How color and style turn into characters. A pixel's darkness picks a character from the ramp " .:-=+*#%@", so
    /// shades of gray are the "colors" of ASCII art. Pens add dash patterns, widths and arrowheads; brushes add solid
    /// shades, hatch patterns and gradients.
    /// </summary>
    internal static class PensAndBrushes
    {
        public static Bitmap Create()
        {
            var bitmap = new Bitmap(72, 24);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            graphics.Clear(Color.White);

            // Left column: pens. Every pen here is created, so it can be changed; the shared Pens.* cannot.
            var pens = new (string Name, Pen Pen)[]
            {
                ("Solid", new Pen(Color.Black)),
                ("Dash", new Pen(Color.Black) { DashStyle = DashStyle.Dash }),
                ("Dot", new Pen(Color.Black) { DashStyle = DashStyle.Dot }),
                ("DashDot", new Pen(Color.Black) { DashStyle = DashStyle.DashDot }),
                ("Width 3", new Pen(Color.Black, 3)),
                ("Gray", new Pen(Color.Gray)),
                ("Arrow", new Pen(Color.Black) { EndCap = LineCap.ArrowAnchor }),
                ("Anchors", new Pen(Color.Black) { StartCap = LineCap.RoundAnchor, EndCap = LineCap.DiamondAnchor }),
            };

            for (int i = 0; i < pens.Length; i++)
            {
                int y = 1 + i * 3;
                graphics.DrawString(pens[i].Name, font, Brushes.Black, 0, y);
                graphics.DrawLine(pens[i].Pen, 10, y, 30, y);
                pens[i].Pen.Dispose();
            }

            // Right column, top: solid brushes from white to black show the whole character ramp.
            graphics.DrawString("Solid brushes, white to black", font, Brushes.Black, 36, 0);
            for (int i = 0; i < 10; i++)
            {
                int gray = 255 - i * 255 / 9;
                using var brush = new SolidBrush(Color.FromArgb(gray, gray, gray));
                graphics.FillRectangle(brush, 36 + i * 3, 1, 3, 3);
            }

            // Right column, middle: hatch brushes draw a repeating 8 by 8 pattern in the foreground color over the
            // background color. As in GDI+, the background is black unless you give one.
            graphics.DrawString("Hatch brushes", font, Brushes.Black, 36, 5);
            var hatches = new[] { HatchStyle.Cross, HatchStyle.ForwardDiagonal, HatchStyle.Percent25, HatchStyle.ZigZag };
            for (int i = 0; i < hatches.Length; i++)
            {
                using var hatch = new HatchBrush(hatches[i], Color.Black, Color.White);
                graphics.FillRectangle(hatch, 36 + i * 9, 6, 8, 6);
            }

            // Right column, bottom: a linear gradient blends between two colors across a rectangle.
            graphics.DrawString("Linear gradient", font, Brushes.Black, 36, 13);
            var gradientArea = new Rectangle(36, 14, 36, 4);
            using (var gradient = new LinearGradientBrush(gradientArea, Color.White, Color.Black, LinearGradientMode.Horizontal))
            {
                graphics.FillRectangle(gradient, gradientArea);
            }

            // Any brush fills any shape: a two-shade hatch in an ellipse.
            graphics.DrawString("Hatch in an ellipse", font, Brushes.Black, 36, 19);
            using (var dots = new HatchBrush(HatchStyle.SmallCheckerBoard, Color.Black, Color.Silver))
            {
                graphics.FillEllipse(dots, 36, 20, 36, 4);
            }

            return bitmap;
        }
    }
}
