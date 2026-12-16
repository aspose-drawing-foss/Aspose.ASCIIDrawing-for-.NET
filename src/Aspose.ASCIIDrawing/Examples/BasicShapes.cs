using System.Drawing;
using Aspose.ASCIIDrawing;

namespace Examples
{
    /// <summary>
    /// A tour of the shape primitives of <see cref="Graphics"/>: the Draw* methods outline a shape with a pen, the Fill*
    /// methods paint its inside with a brush. Each shape gets its own cell of a 4 by 2 grid, with its name below it.
    /// </summary>
    internal static class BasicShapes
    {
        private const int CellWidth = 19;
        private const int CellHeight = 12;

        public static Bitmap Create()
        {
            var bitmap = new Bitmap(CellWidth * 4, CellHeight * 2);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            graphics.Clear(Color.White);

            // Each action draws in a 16 by 8 area whose top-left corner is (x, y).
            var shapes = new (string Name, Action<int, int> Draw)[]
            {
                ("DrawLine", (x, y) => graphics.DrawLine(Pens.Black, x, y + 8, x + 16, y)),
                ("DrawRectangle", (x, y) => graphics.DrawRectangle(Pens.Black, x, y, 16, 8)),
                ("FillRectangle", (x, y) => graphics.FillRectangle(Brushes.Gray, x, y, 17, 9)),
                ("DrawEllipse", (x, y) => graphics.DrawEllipse(Pens.Black, x, y, 16, 8)),
                ("FillEllipse", (x, y) => graphics.FillEllipse(Brushes.Black, x, y, 17, 9)),
                ("DrawPolygon", (x, y) => graphics.DrawPolygon(Pens.Black, new[]
                {
                    new Point(x + 8, y), new Point(x + 16, y + 8), new Point(x, y + 8),
                })),
                ("FillPie", (x, y) => graphics.FillPie(Brushes.DarkGray, x, y, 17, 9, 30, 300)),
                ("DrawBezier", (x, y) => graphics.DrawBezier(Pens.Black,
                    new Point(x, y + 8), new Point(x + 4, y - 6), new Point(x + 12, y + 14), new Point(x + 16, y))),
            };

            using var centered = new StringFormat { Alignment = StringAlignment.Center };
            for (int i = 0; i < shapes.Length; i++)
            {
                int left = i % 4 * CellWidth;
                int top = i / 4 * CellHeight;
                shapes[i].Draw(left + 1, top + 1);
                graphics.DrawString(shapes[i].Name, font, Brushes.Black, new RectangleF(left, top + 10, CellWidth, 1), centered);
            }

            return bitmap;
        }
    }
}
