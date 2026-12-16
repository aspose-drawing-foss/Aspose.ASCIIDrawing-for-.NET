using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsClearTests
    {
        [Fact]
        public void Clear_SetsEveryPixel()
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.Clear(Color.Red));

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(x, y).ToArgb());
                }
            }
        }

        [Fact]
        public void Clear_TranslucentColor_ReplacesPixelsWithoutBlending()
        {
            var translucent = Color.FromArgb(128, 0, 0, 255);

            using var bitmap = TestImage.Draw(2, 2, g =>
            {
                g.FillRectangle(new SolidBrush(Color.Black), 0, 0, 2, 2);
                g.Clear(translucent);
            });

            Assert.Equal(translucent.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
        }

        [Fact]
        public void Clear_Transparent_ErasesDrawing()
        {
            using var bitmap = TestImage.Draw(4, 4, g =>
            {
                g.DrawLine(new Pen(Color.Black), 0, 0, 3, 3);
                g.Clear(Color.Transparent);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void Clear_ErasesText()
        {
            using var bitmap = TestImage.Draw(3, 1, g =>
            {
                g.DrawString("abc", new Font("Arial", 10), new SolidBrush(Color.Black), 0, 0);
                g.Clear(Color.Black);
            });

            Assert.Equal(["@@@"], TestImage.SaveToLines(bitmap));
        }
    }
}
