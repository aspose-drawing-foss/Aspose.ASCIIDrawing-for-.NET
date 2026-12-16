using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// Plotting functions or time series: sample each series into a point array and connect the points with
    /// <see cref="Graphics.DrawLines(Pen, PointF[])"/>. Different pens tell the series apart, and a legend names them.
    /// </summary>
    internal static class LineChart
    {
        public static Bitmap Create()
        {
            const int width = 72, height = 22;

            // The plot area, leaving the bottom row for the legend.
            var plot = new RectangleF(2, 1, width - 4, height - 4);
            float midY = plot.Top + plot.Height / 2;

            var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            graphics.Clear(Color.White);

            // Axes: x through the middle, y on the left, both with arrowheads.
            using (var axis = new Pen(Color.Gray) { EndCap = LineCap.ArrowAnchor })
            {
                graphics.DrawLine(axis, plot.Left, midY, plot.Right, midY);
                graphics.DrawLine(axis, plot.Left, plot.Bottom, plot.Left, plot.Top);
            }

            graphics.DrawString("x", font, Brushes.Black, plot.Right, midY + 1);
            graphics.DrawString("y", font, Brushes.Black, plot.Left + 1, plot.Top - 1);

            // Two series over one full period, as many samples as the plot is wide.
            PointF[] Sample(Func<double, double> f) => Enumerable.Range(0, (int)plot.Width)
                .Select(i =>
                {
                    double t = 2 * Math.PI * i / (plot.Width - 1);
                    return new PointF(plot.Left + i, midY - (float)(f(t) * (plot.Height / 2 - 1)));
                })
                .ToArray();

            using var solid = new Pen(Color.Black);
            using var dashed = new Pen(Color.Black) { DashStyle = DashStyle.Dash };
            graphics.DrawLines(solid, Sample(Math.Sin));
            graphics.DrawLines(dashed, Sample(t => Math.Cos(t) * 0.6));

            // The legend: a sample of each pen next to the series name.
            int legendY = height - 1;
            graphics.DrawLine(solid, 4, legendY, 10, legendY);
            graphics.DrawString("sin(x)", font, Brushes.Black, 12, legendY);
            graphics.DrawLine(dashed, 24, legendY, 30, legendY);
            graphics.DrawString("0.6 cos(x)", font, Brushes.Black, 32, legendY);

            return bitmap;
        }
    }
}
