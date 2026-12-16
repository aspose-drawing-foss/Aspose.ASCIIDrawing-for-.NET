using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class DrawingToolTests
    {
        [Fact]
        public void Pen_ColorConstructor_HasWidthOne()
        {
            using var pen = new Pen(Color.Red);

            Assert.Equal(Color.Red, pen.Color);
            Assert.Equal(1f, pen.Width);
        }

        [Fact]
        public void Pen_ColorAndWidthConstructor_SetsProperties()
        {
            using var pen = new Pen(Color.Blue, 2.5f);

            Assert.Equal(Color.Blue, pen.Color);
            Assert.Equal(2.5f, pen.Width);
        }

        [Fact]
        public void Pen_PropertiesAreSettable()
        {
            using var pen = new Pen(Color.Blue);

            pen.Color = Color.Green;
            pen.Width = 4;

            Assert.Equal(Color.Green, pen.Color);
            Assert.Equal(4f, pen.Width);
        }

        [Fact]
        public void SolidBrush_Constructor_SetsColor()
        {
            using var brush = new SolidBrush(Color.Red);

            Assert.Equal(Color.Red, brush.Color);
        }

        [Fact]
        public void SolidBrush_ColorIsSettable()
        {
            using var brush = new SolidBrush(Color.Red);

            brush.Color = Color.Green;

            Assert.Equal(Color.Green, brush.Color);
        }

        [Fact]
        public void SolidBrush_ColorChange_AffectsSubsequentFills()
        {
            var brush = new SolidBrush(Color.Red);
            using var bitmap = TestImage.Draw(2, 1, g =>
            {
                g.FillRectangle(brush, 0, 0, 1, 1);
                brush.Color = Color.Blue;
                g.FillRectangle(brush, 1, 0, 1, 1);
            });

            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
            Assert.Equal(Color.Blue.ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
        }

        [Fact]
        public void Pen_ColorChange_AffectsSubsequentLines()
        {
            var pen = new Pen(Color.Red);
            using var bitmap = TestImage.Draw(3, 2, g =>
            {
                g.DrawLine(pen, 0, 0, 2, 0);
                pen.Color = Color.Blue;
                g.DrawLine(pen, 0, 1, 2, 1);
            });

            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
            Assert.Equal(Color.Blue.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
        }

        [Fact]
        public void Font_Constructor_SetsProperties()
        {
            using var font = new Font("Courier New", 12.5f);

            Assert.Equal("Courier New", font.Name);
            Assert.Equal(12.5f, font.Size);
        }

        [Fact]
        public void Font_NullFamilyName_Throws()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new Font(null!, 10));

            Assert.Equal("familyName", exception.ParamName);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void Font_InvalidSize_Throws(float emSize)
        {
            var exception = Assert.Throws<ArgumentException>(() => new Font("Arial", emSize));

            Assert.Equal("emSize", exception.ParamName);
        }
    }
}
