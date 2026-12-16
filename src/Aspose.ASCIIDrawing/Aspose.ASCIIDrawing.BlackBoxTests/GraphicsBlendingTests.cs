using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsBlendingTests
    {
        [Fact]
        public void OpaqueColor_ReplacesPixel()
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.Blue);

            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.FillRectangle(new SolidBrush(Color.Red), 0, 0, 1, 1);
            }

            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void TransparentColor_LeavesPixelUnchanged()
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.Blue);

            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.FillRectangle(new SolidBrush(Color.FromArgb(0, 255, 0, 0)), 0, 0, 1, 1);
                graphics.DrawLine(new Pen(Color.FromArgb(0, 255, 0, 0)), 0, 0, 1, 0);
            }

            Assert.Equal(Color.Blue.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void TranslucentColor_OverTransparentPixel_KeepsSourceColor()
        {
            var color = Color.FromArgb(128, 200, 100, 50);

            using var bitmap = TestImage.Draw(1, 1, g => g.FillRectangle(new SolidBrush(color), 0, 0, 1, 1));

            Assert.Equal(color.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void TranslucentColor_OverOpaquePixel_BlendsColors()
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.White);

            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.FillRectangle(new SolidBrush(Color.FromArgb(128, 0, 0, 0)), 0, 0, 1, 1);
            }

            Assert.Equal(Color.FromArgb(255, 127, 127, 127).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
            Assert.Equal(["+"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void TranslucentColor_OverTranslucentPixel_AccumulatesAlpha()
        {
            var brush = new SolidBrush(Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(1, 1, g =>
            {
                g.FillRectangle(brush, 0, 0, 1, 1);
                g.FillRectangle(brush, 0, 0, 1, 1);
            });

            Assert.Equal(Color.FromArgb(192, 0, 0, 0).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void TranslucentText_OverOpaquePixel_BlendsColors()
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.White);

            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.DrawString("a", new Font("Arial", 10), new SolidBrush(Color.FromArgb(128, 0, 0, 0)), 0, 0);
            }

            Assert.Equal(Color.FromArgb(255, 127, 127, 127).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }
    }
}
