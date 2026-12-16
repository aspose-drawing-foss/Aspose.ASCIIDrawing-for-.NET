using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsEllipseTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void DrawEllipse_NullPen_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawEllipse(null!, 0, 0, 1, 1)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawEllipse(null!, 0f, 0f, 1f, 1f)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawEllipse(null!, new Rectangle(0, 0, 1, 1))).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawEllipse(null!, new RectangleF(0, 0, 1, 1))).ParamName);
        }

        [Fact]
        public void DrawEllipse_Circle_PassesThroughEdgeCenters()
        {
            using var bitmap = TestImage.Draw(7, 7, g => g.DrawEllipse(BlackPen, 1, 1, 4, 4));

            TestImage.AssertMask(bitmap,
                ".......",
                "..###..",
                ".#...#.",
                ".#...#.",
                ".#...#.",
                "..###..",
                ".......");
        }

        [Fact]
        public void DrawEllipse_Wide_IsOnePixelThickAndConnected()
        {
            using var bitmap = TestImage.Draw(11, 7, g => g.DrawEllipse(BlackPen, 0, 0, 10, 6));

            TestImage.AssertMask(bitmap,
                "...#####...",
                ".##.....##.",
                "#.........#",
                "#.........#",
                "#.........#",
                ".##.....##.",
                "...#####...");
        }

        [Theory]
        [InlineData(4, 4)]
        [InlineData(5, 5)]
        [InlineData(6, 4)]
        [InlineData(7, 5)]
        [InlineData(9, 3)]
        [InlineData(12, 7)]
        [InlineData(5, 10)]
        [InlineData(15, 1)]
        public void DrawEllipse_IsSymmetric(int width, int height)
        {
            using var bitmap = TestImage.Draw(width + 3, height + 3, g => g.DrawEllipse(BlackPen, 1, 1, width, height));

            AssertSymmetric(bitmap);
        }

        [Theory]
        [InlineData(4, 4)]
        [InlineData(7, 5)]
        [InlineData(12, 7)]
        [InlineData(5, 10)]
        public void DrawEllipse_ThickPen_IsSymmetric(int width, int height)
        {
            using var bitmap = TestImage.Draw(width + 6, height + 6, g => g.DrawEllipse(new Pen(Color.Black, 3), 2.5f, 2.5f, width, height));

            AssertSymmetric(bitmap);
        }

        [Theory]
        [InlineData(4, 4)]
        [InlineData(7, 5)]
        [InlineData(12, 7)]
        [InlineData(15, 1)]
        public void DrawEllipse_StaysWithinBoundingRectangle(int width, int height)
        {
            using var bitmap = TestImage.Draw(width + 3, height + 3, g => g.DrawEllipse(BlackPen, 1, 1, width, height));

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    bool inside = x >= 1 && x <= width + 1 && y >= 1 && y <= height + 1;
                    Assert.True(inside || bitmap.GetPixel(x, y).A == 0, $"Pixel ({x}, {y}) is outside the bounds.");
                }
            }
        }

        [Fact]
        public void DrawEllipse_ZeroSize_DrawsSinglePixel()
        {
            using var bitmap = TestImage.Draw(3, 3, g => g.DrawEllipse(BlackPen, 1, 1, 0, 0));

            TestImage.AssertMask(bitmap,
                "...",
                ".#.",
                "...");
        }

        [Fact]
        public void DrawEllipse_ZeroWidth_DrawsVerticalLine()
        {
            using var bitmap = TestImage.Draw(3, 5, g => g.DrawEllipse(BlackPen, 1, 0, 0, 3));

            TestImage.AssertMask(bitmap,
                ".#.",
                ".#.",
                ".#.",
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
        public void DrawEllipse_InvalidRectangle_DrawsNothing(float x, float y, float width, float height)
        {
            using var bitmap = TestImage.Draw(4, 4, g =>
            {
                g.DrawEllipse(BlackPen, x, y, width, height);
                g.DrawEllipse(new Pen(Color.Black, 3), x, y, width, height);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawEllipse_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(5, 5, g => g.DrawEllipse(BlackPen, -4, -4, 8, 8));

            TestImage.AssertMask(bitmap,
                "....#",
                "....#",
                "...#.",
                "..##.",
                "##...");
        }

        [Fact]
        public void DrawEllipse_HugeBounds_IsClippedToImage()
        {
            using var bitmap = TestImage.Draw(5, 5, g => g.DrawEllipse(BlackPen, -1e9f, 1f, 2e9f, 2f));

            TestImage.AssertMask(bitmap,
                ".....",
                "#####",
                ".....",
                "#####",
                ".....");
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(0f)]
        [InlineData(0.5f)]
        public void DrawEllipse_PenWidthAtMostOne_DrawsLikeWidthOne(float width)
        {
            using var expected = TestImage.Draw(9, 7, g => g.DrawEllipse(BlackPen, 1, 1, 6, 4));
            using var actual = TestImage.Draw(9, 7, g => g.DrawEllipse(new Pen(Color.Black, width), 1, 1, 6, 4));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void DrawEllipse_ThickPen_IsPenWidthPixelsThick(int width)
        {
            using var bitmap = TestImage.Draw(15, 15, g => g.DrawEllipse(new Pen(Color.Black, width), 2, 2, 10, 10));

            int left = Enumerable.Range(0, 7).Count(x => bitmap.GetPixel(x, 7).A != 0);
            int top = Enumerable.Range(0, 7).Count(y => bitmap.GetPixel(7, y).A != 0);
            Assert.Equal(width, left);
            Assert.Equal(width, top);
            Assert.NotEqual(0, bitmap.GetPixel(2, 7).A);
            Assert.Equal(0, bitmap.GetPixel(7, 7).A);
        }

        [Fact]
        public void DrawEllipse_ThickPen_IsCenteredOnTheOutline()
        {
            using var bitmap = TestImage.Draw(11, 11, g => g.DrawEllipse(new Pen(Color.Black, 3), 2, 2, 6, 6));

            TestImage.AssertMask(bitmap,
                "...........",
                "...#####...",
                "..#######..",
                ".#########.",
                ".###...###.",
                ".###...###.",
                ".###...###.",
                ".#########.",
                "..#######..",
                "...#####...",
                "...........");
        }

        [Fact]
        public void DrawEllipse_ThickPenTooSmallForAHole_IsFilled()
        {
            using var bitmap = TestImage.Draw(7, 7, g => g.DrawEllipse(new Pen(Color.Black, 4), 2, 2, 2, 2));

            Assert.NotEqual(0, bitmap.GetPixel(3, 3).A);
        }

        [Fact]
        public void DrawEllipse_AllOverloads_DrawTheSamePixels()
        {
            using var fromFloats = TestImage.Draw(9, 7, g => g.DrawEllipse(BlackPen, 1f, 1f, 6f, 4f));
            using var fromInts = TestImage.Draw(9, 7, g => g.DrawEllipse(BlackPen, 1, 1, 6, 4));
            using var fromRectangle = TestImage.Draw(9, 7, g => g.DrawEllipse(BlackPen, new Rectangle(1, 1, 6, 4)));
            using var fromRectangleF = TestImage.Draw(9, 7, g => g.DrawEllipse(BlackPen, new RectangleF(1, 1, 6, 4)));

            string expected = TestImage.Mask(fromFloats);
            Assert.Equal(expected, TestImage.Mask(fromInts));
            Assert.Equal(expected, TestImage.Mask(fromRectangle));
            Assert.Equal(expected, TestImage.Mask(fromRectangleF));
        }

        [Fact]
        public void DrawEllipse_TranslucentPen_PaintsEachPixelOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(11, 7, g => g.DrawEllipse(pen, 0, 0, 10, 6));

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.Contains(bitmap.GetPixel(x, y).A, new[] { 0, 128 });
                }
            }
        }

        [Fact]
        public void FillEllipse_NullBrush_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillEllipse(null!, 0, 0, 1, 1)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillEllipse(null!, 0f, 0f, 1f, 1f)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillEllipse(null!, new Rectangle(0, 0, 1, 1))).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillEllipse(null!, new RectangleF(0, 0, 1, 1))).ParamName);
        }

        [Fact]
        public void FillEllipse_Circle_FitsTheFilledRectangle()
        {
            using var bitmap = TestImage.Draw(6, 6, g => g.FillEllipse(BlackBrush, 1, 1, 4, 4));

            TestImage.AssertMask(bitmap,
                "......",
                "..##..",
                ".####.",
                ".####.",
                "..##..",
                "......");
        }

        [Fact]
        public void FillEllipse_Wide_CoversInterior()
        {
            using var bitmap = TestImage.Draw(10, 6, g => g.FillEllipse(BlackBrush, 0, 0, 10, 6));

            TestImage.AssertMask(bitmap,
                "..######..",
                ".########.",
                "##########",
                "##########",
                ".########.",
                "..######..");
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(4, 4)]
        [InlineData(5, 5)]
        [InlineData(7, 3)]
        [InlineData(12, 7)]
        [InlineData(3, 11)]
        public void FillEllipse_IsSymmetricAndWithinFillRectangle(int width, int height)
        {
            using var ellipse = TestImage.Draw(width + 2, height + 2, g => g.FillEllipse(BlackBrush, 1, 1, width, height));
            using var rectangle = TestImage.Draw(width + 2, height + 2, g => g.FillRectangle(BlackBrush, 1, 1, width, height));

            AssertSymmetric(ellipse);
            string ellipseMask = TestImage.Mask(ellipse);
            string rectangleMask = TestImage.Mask(rectangle);
            for (int i = 0; i < ellipseMask.Length; i++)
            {
                Assert.True(ellipseMask[i] != '#' || rectangleMask[i] == '#');
            }

            Assert.Contains('#', ellipseMask);
        }

        [Theory]
        [InlineData(0f, 2f)]
        [InlineData(2f, 0f)]
        [InlineData(-1f, 2f)]
        [InlineData(2f, -1f)]
        [InlineData(float.NaN, 2f)]
        [InlineData(2f, float.PositiveInfinity)]
        public void FillEllipse_EmptyOrInvalidSize_DrawsNothing(float width, float height)
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.FillEllipse(BlackBrush, 1, 1, width, height));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void FillEllipse_LargerThanImage_FillsWholeImage()
        {
            using var bitmap = TestImage.Draw(3, 2, g => g.FillEllipse(BlackBrush, -100, -100, 203, 202));

            TestImage.AssertMask(bitmap,
                "###",
                "###");
        }

        [Fact]
        public void FillEllipse_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.FillEllipse(BlackBrush, -4, -4, 8, 8));

            TestImage.AssertMask(bitmap,
                "####",
                "####",
                "###.",
                "##..");
        }

        [Fact]
        public void FillEllipse_AllOverloads_DrawTheSamePixels()
        {
            using var fromFloats = TestImage.Draw(9, 7, g => g.FillEllipse(BlackBrush, 1f, 1f, 6f, 4f));
            using var fromInts = TestImage.Draw(9, 7, g => g.FillEllipse(BlackBrush, 1, 1, 6, 4));
            using var fromRectangle = TestImage.Draw(9, 7, g => g.FillEllipse(BlackBrush, new Rectangle(1, 1, 6, 4)));
            using var fromRectangleF = TestImage.Draw(9, 7, g => g.FillEllipse(BlackBrush, new RectangleF(1, 1, 6, 4)));

            string expected = TestImage.Mask(fromFloats);
            Assert.Equal(expected, TestImage.Mask(fromInts));
            Assert.Equal(expected, TestImage.Mask(fromRectangle));
            Assert.Equal(expected, TestImage.Mask(fromRectangleF));
        }

        private static void AssertSymmetric(Bitmap bitmap)
        {
            string[] rows = TestImage.Mask(bitmap).Split('\n');
            Assert.Equal(rows, rows.Reverse());
            Assert.All(rows, row => Assert.Equal(row, new string(row.Reverse().ToArray())));
        }
    }
}
