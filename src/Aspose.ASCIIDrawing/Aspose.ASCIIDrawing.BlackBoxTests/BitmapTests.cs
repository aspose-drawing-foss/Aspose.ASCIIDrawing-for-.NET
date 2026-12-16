using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class BitmapTests
    {
        [Fact]
        public void Constructor_SetsWidthAndHeight()
        {
            using var bitmap = new Bitmap(7, 3);

            Assert.Equal(7, bitmap.Width);
            Assert.Equal(3, bitmap.Height);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Constructor_NonPositiveWidth_Throws(int width)
        {
            var exception = Assert.Throws<ArgumentException>(() => new Bitmap(width, 1));

            Assert.Equal("width", exception.ParamName);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Constructor_NonPositiveHeight_Throws(int height)
        {
            var exception = Assert.Throws<ArgumentException>(() => new Bitmap(1, height));

            Assert.Equal("height", exception.ParamName);
        }

        [Fact]
        public void NewBitmap_AllPixelsAreTransparent()
        {
            using var bitmap = new Bitmap(4, 3);

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.Equal(0, bitmap.GetPixel(x, y).ToArgb());
                }
            }
        }

        [Theory]
        [InlineData(unchecked((int)0xFF000000))]
        [InlineData(unchecked((int)0xFFFFFFFF))]
        [InlineData(unchecked((int)0x80FF0000))]
        [InlineData(0x12345678)]
        public void SetPixel_ThenGetPixel_ReturnsSameColor(int argb)
        {
            using var bitmap = new Bitmap(3, 2);

            bitmap.SetPixel(2, 1, Color.FromArgb(argb));

            Assert.Equal(argb, bitmap.GetPixel(2, 1).ToArgb());
        }

        [Fact]
        public void SetPixel_ChangesOnlyThatPixel()
        {
            using var bitmap = new Bitmap(3, 3);

            bitmap.SetPixel(1, 2, Color.Black);

            TestImage.AssertMask(bitmap,
                "...",
                "...",
                ".#.");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void GetPixel_XOutOfRange_Throws(int x)
        {
            using var bitmap = new Bitmap(3, 2);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bitmap.GetPixel(x, 0));

            Assert.Equal("x", exception.ParamName);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void GetPixel_YOutOfRange_Throws(int y)
        {
            using var bitmap = new Bitmap(3, 2);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bitmap.GetPixel(0, y));

            Assert.Equal("y", exception.ParamName);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void SetPixel_XOutOfRange_Throws(int x)
        {
            using var bitmap = new Bitmap(3, 2);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bitmap.SetPixel(x, 0, Color.Black));

            Assert.Equal("x", exception.ParamName);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void SetPixel_YOutOfRange_Throws(int y)
        {
            using var bitmap = new Bitmap(3, 2);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => bitmap.SetPixel(0, y, Color.Black));

            Assert.Equal("y", exception.ParamName);
        }

        [Fact]
        public void SetPixel_OverText_ClearsTheCharacter()
        {
            using var bitmap = TestImage.Draw(3, 1, g =>
                g.DrawString("abc", new Font("Arial", 10), new SolidBrush(Color.Black), 0, 0));

            bitmap.SetPixel(1, 0, Color.Black);

            Assert.Equal(["a@c"], TestImage.SaveToLines(bitmap));
        }
    }
}
