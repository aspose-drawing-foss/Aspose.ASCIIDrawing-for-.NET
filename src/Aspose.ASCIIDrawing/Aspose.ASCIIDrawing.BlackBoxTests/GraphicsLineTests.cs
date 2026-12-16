using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsLineTests
    {
        private static readonly Pen BlackPen = new(Color.Black);

        [Fact]
        public void FromImage_Null_Throws()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => Graphics.FromImage(null!));

            Assert.Equal("image", exception.ParamName);
        }

        [Fact]
        public void DrawLine_NullPen_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            var exception = Assert.Throws<ArgumentNullException>(() => graphics.DrawLine(null!, 0f, 0f, 2f, 2f));

            Assert.Equal("pen", exception.ParamName);
        }

        [Fact]
        public void DrawLine_Horizontal_DrawsBothEndPoints()
        {
            using var bitmap = TestImage.Draw(7, 3, g => g.DrawLine(BlackPen, 1, 1, 5, 1));

            TestImage.AssertMask(bitmap,
                ".......",
                ".#####.",
                ".......");
        }

        [Fact]
        public void DrawLine_Vertical_DrawsBothEndPoints()
        {
            using var bitmap = TestImage.Draw(3, 5, g => g.DrawLine(BlackPen, 1, 0, 1, 3));

            TestImage.AssertMask(bitmap,
                ".#.",
                ".#.",
                ".#.",
                ".#.",
                "...");
        }

        [Fact]
        public void DrawLine_Diagonal_DrawsOnePixelPerRow()
        {
            using var bitmap = TestImage.Draw(4, 4, g => g.DrawLine(BlackPen, 0, 0, 3, 3));

            TestImage.AssertMask(bitmap,
                "#...",
                ".#..",
                "..#.",
                "...#");
        }

        [Fact]
        public void DrawLine_Shallow_DrawsOnePixelPerColumn()
        {
            using var bitmap = TestImage.Draw(5, 3, g => g.DrawLine(BlackPen, 0, 0, 4, 2));

            TestImage.AssertMask(bitmap,
                "#....",
                ".##..",
                "...##");
        }

        [Fact]
        public void DrawLine_Steep_DrawsOnePixelPerRow()
        {
            using var bitmap = TestImage.Draw(3, 5, g => g.DrawLine(BlackPen, 0, 0, 2, 4));

            TestImage.AssertMask(bitmap,
                "#..",
                ".#.",
                ".#.",
                "..#",
                "..#");
        }

        [Theory]
        [InlineData(0, 0, 9, 3)]
        [InlineData(9, 3, 0, 0)]
        [InlineData(0, 3, 9, 0)]
        [InlineData(0, 1, 9, 2)]
        public void DrawLine_ThinPen_IsExactlyOnePixelThick(int x1, int y1, int x2, int y2)
        {
            using var bitmap = TestImage.Draw(10, 4, g => g.DrawLine(BlackPen, x1, y1, x2, y2));

            for (int x = 0; x < bitmap.Width; x++)
            {
                int painted = Enumerable.Range(0, bitmap.Height).Count(y => bitmap.GetPixel(x, y).A != 0);
                Assert.Equal(1, painted);
            }
        }

        [Theory]
        [InlineData(0, 0, 4, 4)]
        [InlineData(0, 0, 4, 2)]
        [InlineData(1, 3, 4, 0)]
        public void DrawLine_ReversedDirection_DrawsSamePixels(int x1, int y1, int x2, int y2)
        {
            using var forward = TestImage.Draw(5, 5, g => g.DrawLine(BlackPen, x1, y1, x2, y2));
            using var backward = TestImage.Draw(5, 5, g => g.DrawLine(BlackPen, x2, y2, x1, y1));

            Assert.Equal(TestImage.Mask(forward), TestImage.Mask(backward));
        }

        [Fact]
        public void DrawLine_FractionalCoordinates_RoundToNearestPixelCenter()
        {
            using var bitmap = TestImage.Draw(5, 2, g => g.DrawLine(BlackPen, 0.4f, 0.6f, 2.6f, 0.6f));

            TestImage.AssertMask(bitmap,
                ".....",
                "####.");
        }

        [Fact]
        public void DrawLine_AllOverloads_DrawTheSamePixels()
        {
            using var fromFloats = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, 1f, 0f, 4f, 5f));
            using var fromInts = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, 1, 0, 4, 5));
            using var fromPoints = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, new Point(1, 0), new Point(4, 5)));
            using var fromPointFs = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, new PointF(1, 0), new PointF(4, 5)));

            string expected = TestImage.Mask(fromFloats);
            Assert.Equal(expected, TestImage.Mask(fromInts));
            Assert.Equal(expected, TestImage.Mask(fromPoints));
            Assert.Equal(expected, TestImage.Mask(fromPointFs));
        }

        [Fact]
        public void DrawLine_ZeroLength_DrawsNothing()
        {
            using var bitmap = TestImage.Draw(3, 3, g => g.DrawLine(BlackPen, 1, 1, 1, 1));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawLine_PartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(5, 3, g => g.DrawLine(BlackPen, -3, 1, 10, 1));

            TestImage.AssertMask(bitmap,
                ".....",
                "#####",
                ".....");
        }

        [Fact]
        public void DrawLine_EntirelyOutsideImage_DrawsNothing()
        {
            using var bitmap = TestImage.Draw(5, 5, g =>
            {
                g.DrawLine(BlackPen, 10, 10, 20, 20);
                g.DrawLine(BlackPen, -10, -1, -1, -10);
                g.DrawLine(BlackPen, -3, 5, 8, 5);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawLine_HugeCoordinates_IsClippedToImage()
        {
            using var bitmap = TestImage.Draw(5, 3, g => g.DrawLine(BlackPen, -1e9f, 2f, 1e9f, 2f));

            TestImage.AssertMask(bitmap,
                ".....",
                ".....",
                "#####");
        }

        [Theory]
        [InlineData(float.NaN, 0f, 2f, 2f)]
        [InlineData(0f, float.NaN, 2f, 2f)]
        [InlineData(0f, 0f, float.PositiveInfinity, 2f)]
        [InlineData(0f, 0f, 2f, float.NegativeInfinity)]
        public void DrawLine_NonFiniteCoordinates_DrawsNothing(float x1, float y1, float x2, float y2)
        {
            using var bitmap = TestImage.Draw(3, 3, g =>
            {
                g.DrawLine(BlackPen, x1, y1, x2, y2);
                g.DrawLine(new Pen(Color.Black, 3), x1, y1, x2, y2);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(0f)]
        [InlineData(0.5f)]
        public void DrawLine_PenWidthAtMostOne_DrawsLikeWidthOne(float width)
        {
            using var expected = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, 0, 1, 5, 4));
            using var actual = TestImage.Draw(6, 6, g => g.DrawLine(new Pen(Color.Black, width), 0, 1, 5, 4));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawLine_ThickHorizontal_CoversPenWidthWithFlatCaps()
        {
            using var bitmap = TestImage.Draw(8, 7, g => g.DrawLine(new Pen(Color.Black, 3), 1, 3, 6, 3));

            TestImage.AssertMask(bitmap,
                "........",
                "........",
                ".######.",
                ".######.",
                ".######.",
                "........",
                "........");
        }

        [Fact]
        public void DrawLine_ThickVertical_CoversPenWidthWithFlatCaps()
        {
            using var bitmap = TestImage.Draw(7, 7, g => g.DrawLine(new Pen(Color.Black, 3), 3, 1, 3, 5));

            TestImage.AssertMask(bitmap,
                ".......",
                "..###..",
                "..###..",
                "..###..",
                "..###..",
                "..###..",
                ".......");
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void DrawLine_ThickHorizontal_IsPenWidthPixelsThick(int width)
        {
            using var bitmap = TestImage.Draw(5, 9, g => g.DrawLine(new Pen(Color.Black, width), 0, 4, 4, 4));

            int painted = Enumerable.Range(0, bitmap.Height).Count(y => bitmap.GetPixel(2, y).A != 0);
            Assert.Equal(width, painted);
            Assert.NotEqual(0, bitmap.GetPixel(2, 4).A);
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void DrawLine_ThickVertical_IsPenWidthPixelsThick(int width)
        {
            using var bitmap = TestImage.Draw(9, 5, g => g.DrawLine(new Pen(Color.Black, width), 4, 0, 4, 4));

            int painted = Enumerable.Range(0, bitmap.Width).Count(x => bitmap.GetPixel(x, 2).A != 0);
            Assert.Equal(width, painted);
            Assert.NotEqual(0, bitmap.GetPixel(4, 2).A);
        }

        [Fact]
        public void DrawLine_ThickPartlyOutsideImage_IsClipped()
        {
            using var bitmap = TestImage.Draw(5, 4, g => g.DrawLine(new Pen(Color.Black, 3), -5, 1, 20, 1));

            TestImage.AssertMask(bitmap,
                "#####",
                "#####",
                "#####",
                ".....");
        }

        [Fact]
        public void DrawLine_ThickZeroLength_DrawsNothing()
        {
            using var bitmap = TestImage.Draw(5, 5, g => g.DrawLine(new Pen(Color.Black, 3), 2, 2, 2, 2));

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawLines_NullPen_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawLines(null!, new[] { new PointF(0, 0), new PointF(1, 1) })).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawLines(null!, new[] { new Point(0, 0), new Point(1, 1) })).ParamName);
        }

        [Fact]
        public void DrawLines_NullPoints_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawLines(BlackPen, (PointF[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawLines(BlackPen, (Point[])null!)).ParamName);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void DrawLines_FewerThanTwoPoints_Throws(int count)
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("points", Assert.Throws<ArgumentException>(() => graphics.DrawLines(BlackPen, new PointF[count])).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => graphics.DrawLines(BlackPen, new Point[count])).ParamName);
        }

        [Fact]
        public void DrawLines_DrawsConnectedSegments()
        {
            var points = new[] { new Point(0, 0), new Point(4, 0), new Point(4, 3), new Point(1, 3) };

            using var bitmap = TestImage.Draw(5, 4, g => g.DrawLines(BlackPen, points));

            TestImage.AssertMask(bitmap,
                "#####",
                "....#",
                "....#",
                ".####");
        }

        [Fact]
        public void DrawLines_PointAndPointFOverloads_DrawTheSamePixels()
        {
            var points = new[] { new Point(0, 0), new Point(5, 2), new Point(1, 5) };

            using var fromPoints = TestImage.Draw(6, 6, g => g.DrawLines(BlackPen, points));
            using var fromPointFs = TestImage.Draw(6, 6, g => g.DrawLines(BlackPen, Array.ConvertAll(points, p => (PointF)p)));

            Assert.Equal(TestImage.Mask(fromPoints), TestImage.Mask(fromPointFs));
        }

        [Fact]
        public void DrawLines_TwoPoints_DrawsLikeDrawLine()
        {
            using var expected = TestImage.Draw(6, 6, g => g.DrawLine(BlackPen, 0, 1, 5, 4));
            using var actual = TestImage.Draw(6, 6, g => g.DrawLines(BlackPen, new[] { new Point(0, 1), new Point(5, 4) }));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawLines_TranslucentPen_PaintsJointsOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));
            var points = new[] { new Point(0, 0), new Point(4, 0), new Point(4, 3) };

            using var bitmap = TestImage.Draw(5, 4, g => g.DrawLines(pen, points));

            Assert.Equal(bitmap.GetPixel(2, 0).ToArgb(), bitmap.GetPixel(4, 0).ToArgb());
            Assert.Equal(128, bitmap.GetPixel(4, 0).A);
        }

        [Fact]
        public void DrawLine_TranslucentPen_SeparateCallsAccumulate()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(5, 4, g =>
            {
                g.DrawLine(pen, 0, 0, 4, 0);
                g.DrawLine(pen, 4, 0, 4, 3);
            });

            Assert.Equal(128, bitmap.GetPixel(2, 0).A);
            Assert.Equal(192, bitmap.GetPixel(4, 0).A);
        }
    }
}
