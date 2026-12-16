using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// Building complex shapes from simple ones. A <see cref="GraphicsPath"/> collects figures into one shape that can be
    /// filled, outlined or used as a clip. A <see cref="Region"/> combines shapes with set operations (union, intersection,
    /// exclusion), and <see cref="Graphics.SetClip(Region, CombineMode)"/> limits drawing to it, text included.
    /// </summary>
    internal static class ClippingAndPaths
    {
        public static Bitmap Create()
        {
            var bitmap = new Bitmap(72, 22);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            using var centered = new StringFormat { Alignment = StringAlignment.Center };
            graphics.Clear(Color.White);

            // 1. A path with several figures: a house made of a roof triangle, walls and a door. With the default
            //    alternate fill mode, an area inside an even number of figures is not filled, so the door stays open.
            using (var house = new GraphicsPath())
            {
                house.AddPolygon(new[] { new Point(2, 9), new Point(11, 2), new Point(20, 9) });
                house.AddRectangle(new Rectangle(4, 9, 14, 9));
                house.AddRectangle(new Rectangle(9, 13, 4, 5));
                graphics.FillPath(Brushes.Silver, house);
                graphics.DrawPath(Pens.Black, house);
            }

            graphics.DrawString("GraphicsPath", font, Brushes.Black, new RectangleF(0, 20, 23, 1), centered);

            // 2. A region: a circle with a square hole, filled through a clip.
            using (var ring = new GraphicsPath())
            {
                ring.AddEllipse(26, 1, 20, 17);
                using var region = new Region(ring);
                region.Exclude(new Rectangle(32, 6, 9, 8));

                graphics.SetClip(region, CombineMode.Replace);
                using var hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Black, Color.LightGray);
                graphics.FillRectangle(hatch, 0, 0, bitmap.Width, bitmap.Height);
                graphics.ResetClip();
            }

            graphics.DrawString("Region.Exclude", font, Brushes.Black, new RectangleF(24, 20, 24, 1), centered);

            // 3. Text clipped to a circle: write lines of text across the whole area, only the part inside shows.
            using (var circle = new GraphicsPath())
            {
                circle.AddEllipse(50, 1, 21, 17);
                graphics.SetClip(circle);
                for (int y = 0; y < 19; y++)
                {
                    graphics.DrawString(string.Concat(Enumerable.Repeat("ASCII ", 5)), font, Brushes.Black, 50 - y % 6, y);
                }

                graphics.ResetClip();
            }

            graphics.DrawString("SetClip + text", font, Brushes.Black, new RectangleF(48, 20, 24, 1), centered);

            return bitmap;
        }
    }
}
