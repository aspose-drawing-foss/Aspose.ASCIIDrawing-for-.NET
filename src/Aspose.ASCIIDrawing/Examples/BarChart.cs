using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// A data-driven bar chart, the kind of thing you might print from a command-line tool or a build log: scale the data
    /// to the plot area, draw axes with tick labels, then one bar and one value label per data point.
    /// </summary>
    internal static class BarChart
    {
        public static Bitmap Create()
        {
            var sales = new (string Month, int Units)[]
            {
                ("Jan", 120), ("Feb", 95), ("Mar", 140), ("Apr", 180), ("May", 165), ("Jun", 210),
            };

            const int width = 64, height = 22;
            const int maxUnits = 250, gridStep = 50;

            // The plot area, leaving room for the title above, tick labels on the left and month names below.
            var plot = new Rectangle(6, 2, width - 8, height - 5);

            var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            using var centered = new StringFormat { Alignment = StringAlignment.Center };
            using var right = new StringFormat { Alignment = StringAlignment.Far };
            graphics.Clear(Color.White);

            graphics.DrawString("Units sold, first half of 2026", font, Brushes.Black, new RectangleF(0, 0, width, 1), centered);

            // Horizontal grid lines with their values, dotted so they stay in the background.
            using (var grid = new Pen(Color.Silver) { DashStyle = DashStyle.Dot })
            {
                for (int units = 0; units <= maxUnits; units += gridStep)
                {
                    int y = ToY(units);
                    graphics.DrawString(units.ToString(), font, Brushes.Black, plot.Left - 2, y, right);
                    if (units > 0)
                    {
                        graphics.DrawLine(grid, plot.Left, y, plot.Right, y);
                    }
                }
            }

            // The axes.
            graphics.DrawLine(Pens.Black, plot.Left, plot.Top, plot.Left, plot.Bottom);
            graphics.DrawLine(Pens.Black, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            // One bar per month, the best month highlighted with a darker brush.
            int slot = plot.Width / sales.Length;
            int best = sales.Max(s => s.Units);
            for (int i = 0; i < sales.Length; i++)
            {
                int x = plot.Left + 2 + i * slot;
                int top = ToY(sales[i].Units);
                var bar = new Rectangle(x, top, slot - 3, plot.Bottom - top);

                graphics.FillRectangle(sales[i].Units == best ? Brushes.Black : Brushes.Gray, bar);
                graphics.DrawString(sales[i].Units.ToString(), font, Brushes.Black, bar.X + bar.Width / 2f, top - 1, centered);
                graphics.DrawString(sales[i].Month, font, Brushes.Black, bar.X + bar.Width / 2f, plot.Bottom + 1, centered);
            }

            return bitmap;

            // Maps a value to its row: 0 on the x axis, maxUnits at the top of the plot area.
            int ToY(int units) => plot.Bottom - (int)Math.Round(units * (double)plot.Height / maxUnits);
        }
    }
}
