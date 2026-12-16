using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsRectangleTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void DrawRectangle_NullPen_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawRectangle(null!, 0, 0, 1, 1)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawRectangle(null!, new Rectangle(0, 0, 1, 1))).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawRectangles(null!, new[] { new RectangleF(0, 0, 1, 1) })).ParamName);
        }

        [Fact]
        public void DrawRectangles_NullRects_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => graphics.DrawRectangles(BlackPen, (RectangleF[])null!)).ParamName);
            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => graphics.DrawRectangles(BlackPen, (Rectangle[])null!)).ParamName);
        }

        [Fact]
        public void DrawRectangle_OutlineIncludesRightAndBottomEdges()
        {
            using var bitmap = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, 1, 1, 4, 3));

            TestImage.AssertMask(bitmap,
                ".......",
                ".#####.",
                ".#...#.",
                ".#...#.",
                ".#####.",
                ".......");
        }

        [Fact]
        public void DrawRectangle_ThickPen_IsCenteredOnTheOutline()
        {
            using var bitmap = TestImage.Draw(11, 10, g => g.DrawRectangle(new Pen(Color.Black, 3), 2, 2, 6, 5));

            TestImage.AssertMask(bitmap,
                "...........",
                ".#########.",
                ".#########.",
                ".#########.",
                ".###...###.",
                ".###...###.",
                ".#########.",
                ".#########.",
                ".#########.",
                "...........");
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(0f)]
        [InlineData(0.5f)]
        public void DrawRectangle_PenWidthAtMostOne_DrawsLikeWidthOne(float width)
        {
            using var expected = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, 1, 1, 4, 3));
            using var actual = TestImage.Draw(7, 6, g => g.DrawRectangle(new Pen(Color.Black, width), 1, 1, 4, 3));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawRectangle_TooSmallForAHole_IsFilled()
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.DrawRectangle(BlackPen, 1, 1, 1, 1));

            TestImage.AssertMask(bitmap,
                "....",
                ".##.",
                ".##.",
                "....");
        }

        [Fact]
        public void DrawRectangle_ZeroSize_DrawsSinglePixel()
        {
            using var bitmap = TestImage.Draw(3, 3, g => g.DrawRectangle(BlackPen, 1, 1, 0, 0));

            TestImage.AssertMask(bitmap,
                "...",
                ".#.",
                "...");
        }

        [Theory]
        [InlineData(0f, 0f, -1f, 2f)]
        [InlineData(0f, 0f, 2f, -1f)]
        [InlineData(float.NaN, 0f, 2f, 2f)]
        [InlineData(0f, float.NaN, 2f, 2f)]
        [InlineData(0f, 0f, float.PositiveInfinity, 2f)]
        [InlineData(0f, 0f, 2f, float.PositiveInfinity)]
        public void DrawRectangle_InvalidRectangle_DrawsNothing(float x, float y, float width, float height)
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.DrawRectangle(BlackPen, x, y, width, height));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawRectangle_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(5, 5, g => g.DrawRectangle(BlackPen, -2, -2, 4, 4));

            TestImage.AssertMask(bitmap,
                "..#..",
                "..#..",
                "###..",
                ".....",
                ".....");
        }

        [Fact]
        public void DrawRectangle_AllOverloads_DrawTheSamePixels()
        {
            using var fromFloats = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, 1f, 1f, 4f, 3f));
            using var fromInts = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, 1, 1, 4, 3));
            using var fromRectangle = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, new Rectangle(1, 1, 4, 3)));
            using var fromRectangleF = TestImage.Draw(7, 6, g => g.DrawRectangle(BlackPen, new RectangleF(1, 1, 4, 3)));
            using var fromRectangles = TestImage.Draw(7, 6, g => g.DrawRectangles(BlackPen, new[] { new Rectangle(1, 1, 4, 3) }));

            string expected = TestImage.Mask(fromFloats);
            Assert.Equal(expected, TestImage.Mask(fromInts));
            Assert.Equal(expected, TestImage.Mask(fromRectangle));
            Assert.Equal(expected, TestImage.Mask(fromRectangleF));
            Assert.Equal(expected, TestImage.Mask(fromRectangles));
        }

        [Fact]
        public void DrawRectangles_DrawsEveryOutline()
        {
            var rects = new[] { new Rectangle(0, 0, 2, 2), new Rectangle(3, 1, 2, 2) };

            using var bitmap = TestImage.Draw(6, 4, g => g.DrawRectangles(BlackPen, rects));

            TestImage.AssertMask(bitmap,
                "###...",
                "#.####",
                "####.#",
                "...###");
        }

        [Fact]
        public void DrawRectangles_EmptyArray_DrawsNothing()
        {
            using var bitmap = TestImage.Draw(3, 3, g => g.DrawRectangles(BlackPen, Array.Empty<RectangleF>()));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawRectangles_TranslucentPen_PaintsSharedEdgesOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));
            var rects = new[] { new Rectangle(0, 0, 2, 2), new Rectangle(2, 0, 2, 2) };

            using var bitmap = TestImage.Draw(5, 3, g => g.DrawRectangles(pen, rects));

            Assert.Equal(128, bitmap.GetPixel(0, 1).A);
            Assert.Equal(128, bitmap.GetPixel(2, 1).A);
        }

        [Fact]
        public void FillRectangle_NullBrush_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillRectangle(null!, 0, 0, 1, 1)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillRectangle(null!, new Rectangle(0, 0, 1, 1))).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillRectangles(null!, new[] { new RectangleF(0, 0, 1, 1) })).ParamName);
        }

        [Fact]
        public void FillRectangles_NullRects_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => graphics.FillRectangles(BlackBrush, (RectangleF[])null!)).ParamName);
            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => graphics.FillRectangles(BlackBrush, (Rectangle[])null!)).ParamName);
        }

        [Fact]
        public void FillRectangle_CoversExactlyWidthByHeightPixels()
        {
            using var bitmap = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, 1, 1, 3, 2));

            TestImage.AssertMask(bitmap,
                "......",
                ".###..",
                ".###..",
                "......",
                "......");
        }

        [Fact]
        public void FillRectangle_FractionalBounds_CoversPixelCentersInside()
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.FillRectangle(BlackBrush, 0.5f, 0.5f, 2f, 2f));

            TestImage.AssertMask(bitmap,
                "....",
                ".##.",
                ".##.",
                "....");
        }

        [Theory]
        [InlineData(0f, 2f)]
        [InlineData(2f, 0f)]
        [InlineData(-1f, 2f)]
        [InlineData(2f, -1f)]
        [InlineData(float.NaN, 2f)]
        [InlineData(2f, float.PositiveInfinity)]
        public void FillRectangle_EmptyOrInvalidSize_DrawsNothing(float width, float height)
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.FillRectangle(BlackBrush, 1, 1, width, height));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void FillRectangle_LargerThanImage_FillsWholeImage()
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.FillRectangle(BlackBrush, -10, -10, 100, 100));

            TestImage.AssertMask(bitmap,
                "###",
                "###");
        }

        [Fact]
        public void FillRectangle_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(4, 3, g => g.FillRectangle(BlackBrush, 2, -1, 5, 3));

            TestImage.AssertMask(bitmap,
                "..##",
                "..##",
                "....");
        }

        [Fact]
        public void FillRectangle_AllOverloads_DrawTheSamePixels()
        {
            using var fromFloats = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, 1f, 1f, 3f, 2f));
            using var fromInts = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, 1, 1, 3, 2));
            using var fromRectangle = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, new Rectangle(1, 1, 3, 2)));
            using var fromRectangleF = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, new RectangleF(1, 1, 3, 2)));
            using var fromRectangles = TestImage.Draw(6, 5, g => g.FillRectangles(BlackBrush, new[] { new Rectangle(1, 1, 3, 2) }));

            string expected = TestImage.Mask(fromFloats);
            Assert.Equal(expected, TestImage.Mask(fromInts));
            Assert.Equal(expected, TestImage.Mask(fromRectangle));
            Assert.Equal(expected, TestImage.Mask(fromRectangleF));
            Assert.Equal(expected, TestImage.Mask(fromRectangles));
        }

        [Fact]
        public void FillRectangles_FillsEveryRectangle()
        {
            var rects = new[] { new RectangleF(0, 0, 2, 1), new RectangleF(3, 1, 1, 2) };

            using var bitmap = TestImage.Draw(4, 3, g => g.FillRectangles(BlackBrush, rects));

            TestImage.AssertMask(bitmap,
                "##..",
                "...#",
                "...#");
        }

        [Fact]
        public void FillRectangles_TranslucentBrush_PaintsOverlapOnce()
        {
            var brush = new SolidBrush(Color.FromArgb(128, 0, 0, 0));
            var rects = new[] { new Rectangle(0, 0, 3, 1), new Rectangle(1, 0, 3, 1) };

            using var bitmap = TestImage.Draw(4, 1, g => g.FillRectangles(brush, rects));

            for (int x = 0; x < bitmap.Width; x++)
            {
                Assert.Equal(128, bitmap.GetPixel(x, 0).A);
            }
        }
    }
}
