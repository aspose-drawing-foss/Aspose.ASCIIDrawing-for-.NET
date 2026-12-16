using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsDrawStringTests
    {
        private static readonly Font Font = new("Arial", 10);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void DrawString_NullFont_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            var exception = Assert.Throws<ArgumentNullException>(() => graphics.DrawString("a", null!, BlackBrush, 0, 0));

            Assert.Equal("font", exception.ParamName);
        }

        [Fact]
        public void DrawString_NullBrush_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            var exception = Assert.Throws<ArgumentNullException>(() => graphics.DrawString("a", Font, null!, 0, 0));

            Assert.Equal("brush", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void DrawString_NullOrEmpty_DrawsNothing(string? s)
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.DrawString(s, Font, BlackBrush, 0, 0));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawString_WritesOneCharacterPerPixel()
        {
            using var bitmap = TestImage.Draw(6, 3, g => g.DrawString("abc", Font, BlackBrush, 1, 1));

            Assert.Equal(["      ", " abc  ", "      "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_PaintsTextPixelsWithBrushColor()
        {
            var brush = new SolidBrush(Color.Red);

            using var bitmap = TestImage.Draw(5, 2, g => g.DrawString("a b", Font, brush, 1, 0));

            TestImage.AssertMask(bitmap,
                ".###.",
                ".....");
            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(2, 0).ToArgb());
        }

        [Fact]
        public void DrawString_LineFeed_StartsNewRowBelowFirstCharacter()
        {
            using var bitmap = TestImage.Draw(4, 3, g => g.DrawString("ab\ncde", Font, BlackBrush, 1, 0));

            Assert.Equal([" ab ", " cde", "    "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_OtherControlCharacters_AreSkipped()
        {
            using var bitmap = TestImage.Draw(4, 2, g => g.DrawString("a\tb\r\nc\0d", Font, BlackBrush, 0, 0));

            Assert.Equal(["ab  ", "cd  "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(0.6f, 1.4f)]
        [InlineData(0.5f, 0.5f)]
        [InlineData(1.49f, 1.49f)]
        public void DrawString_StartsAtNearestPixel(float x, float y)
        {
            using var bitmap = TestImage.Draw(3, 3, g => g.DrawString("x", Font, BlackBrush, x, y));

            Assert.Equal(["   ", " x ", "   "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_PointFOverload_DrawsLikeCoordinates()
        {
            using var bitmap = TestImage.Draw(4, 2, g => g.DrawString("ab", Font, BlackBrush, new PointF(2, 1)));

            Assert.Equal(["    ", "  ab"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.DrawString("abcdef\nghijkl\nmnopqr", Font, BlackBrush, -2, -1));

            Assert.Equal(["ijk", "opq"], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(float.NaN, 0f)]
        [InlineData(0f, float.NaN)]
        [InlineData(float.PositiveInfinity, 0f)]
        [InlineData(0f, float.NegativeInfinity)]
        public void DrawString_NonFinitePosition_DrawsNothing(float x, float y)
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.DrawString("abc", Font, BlackBrush, x, y));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawString_TransparentBrush_DrawsNothing()
        {
            var brush = new SolidBrush(Color.Transparent);

            using var bitmap = TestImage.Draw(3, 1, g => g.DrawString("abc", Font, brush, 0, 0));

            Assert.Equal(["   "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_TranslucentBrush_StillWritesCharacters()
        {
            var brush = new SolidBrush(Color.FromArgb(1, 0, 0, 0));

            using var bitmap = TestImage.Draw(3, 1, g => g.DrawString("abc", Font, brush, 0, 0));

            Assert.Equal(["abc"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_FontDoesNotAffectOutput()
        {
            using var small = TestImage.Draw(4, 2, g => g.DrawString("ab\ncd", new Font("Arial", 1), BlackBrush, 1, 0));
            using var large = TestImage.Draw(4, 2, g => g.DrawString("ab\ncd", new Font("Times New Roman", 72), BlackBrush, 1, 0));

            Assert.Equal(TestImage.SaveToString(small), TestImage.SaveToString(large));
        }

        [Fact]
        public void DrawString_OverExistingText_ReplacesCharacters()
        {
            using var bitmap = TestImage.Draw(3, 1, g =>
            {
                g.DrawString("abc", Font, BlackBrush, 0, 0);
                g.DrawString("X", Font, BlackBrush, 1, 0);
            });

            Assert.Equal(["aXc"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawLine_OverText_ClearsTheCharacters()
        {
            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.DrawString("abcd", Font, BlackBrush, 0, 0);
                g.DrawLine(new Pen(Color.Black), 1, 0, 2, 0);
            });

            Assert.Equal(["a@@d"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void FillRectangle_OverText_ClearsTheCharacters()
        {
            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.DrawString("abcd", Font, BlackBrush, 0, 0);
                g.FillRectangle(new SolidBrush(Color.White), 2, 0, 2, 1);
            });

            Assert.Equal(["ab  "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void TransparentFill_OverText_KeepsTheCharacters()
        {
            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.DrawString("abcd", Font, BlackBrush, 0, 0);
                g.FillRectangle(new SolidBrush(Color.Transparent), 0, 0, 4, 1);
                g.DrawRectangle(new Pen(Color.Transparent), 0, 0, 3, 0);
            });

            Assert.Equal(["abcd"], TestImage.SaveToLines(bitmap));
        }
    }
}
