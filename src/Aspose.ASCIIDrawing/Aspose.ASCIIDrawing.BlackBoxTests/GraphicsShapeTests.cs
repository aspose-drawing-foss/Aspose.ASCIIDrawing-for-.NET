using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsShapeTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void NullArguments_Throw()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);
            var points = new[] { new Point(0, 0), new Point(2, 0), new Point(0, 2) };
            var pointsF = new[] { new PointF(0, 0), new PointF(2, 0), new PointF(0, 2), new PointF(2, 2) };

            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawPolygon(null!, points)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawPolygon(BlackPen, (Point[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawPolygon(BlackPen, (PointF[])null!)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillPolygon(null!, points)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.FillPolygon(BlackBrush, (Point[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.FillPolygon(BlackBrush, (PointF[])null!)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawArc(null!, 0, 0, 2, 2, 0, 90)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawPie(null!, 0, 0, 2, 2, 0, 90)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillPie(null!, 0, 0, 2, 2, 0, 90)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawBezier(null!, 0, 0, 1, 1, 2, 2, 3, 3)).ParamName);
            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawBeziers(null!, pointsF[..4])).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawBeziers(BlackPen, (Point[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => graphics.DrawBeziers(BlackPen, (PointF[])null!)).ParamName);
        }

        [Fact]
        public void DrawPolygon_DrawsLineBackToStart()
        {
            using var bitmap = TestImage.Draw(5, 4, g =>
                g.DrawPolygon(BlackPen, new[] { new Point(0, 0), new Point(4, 0), new Point(4, 3), new Point(0, 3) }));

            TestImage.AssertMask(bitmap,
                "#####",
                "#...#",
                "#...#",
                "#####");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public void DrawPolygon_DrawsLikeDrawPathOfAddPolygon(int penWidth)
        {
            var pen = new Pen(Color.Black, penWidth);
            var points = new[] { new PointF(2, 1), new PointF(12.5f, 4), new PointF(7, 10), new PointF(1, 7) };
            using var path = new GraphicsPath();
            path.AddPolygon(points);

            using var expected = TestImage.Draw(15, 13, g => g.DrawPath(pen, path));
            using var actual = TestImage.Draw(15, 13, g => g.DrawPolygon(pen, points));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawPolygon_TwoPoints_DrawsTheSegmentOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(4, 1, g => g.DrawPolygon(pen, new[] { new Point(0, 0), new Point(3, 0) }));

            Assert.Equal(128, bitmap.GetPixel(0, 0).A);
            Assert.Equal(128, bitmap.GetPixel(3, 0).A);
        }

        [Fact]
        public void DrawPolygon_TranslucentPen_PaintsEachPixelOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0), 2);

            using var bitmap = TestImage.Draw(8, 8, g =>
                g.DrawPolygon(pen, new[] { new Point(1, 1), new Point(6, 1), new Point(6, 6), new Point(1, 6) }));

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.Contains(bitmap.GetPixel(x, y).A, new[] { 0, 128 });
                }
            }
        }

        [Fact]
        public void FillPolygon_FillsPixelsWhoseCentersAreInside()
        {
            using var bitmap = TestImage.Draw(6, 6, g =>
                g.FillPolygon(BlackBrush, new[] { new Point(0, 0), new Point(6, 0), new Point(0, 6) }));

            TestImage.AssertMask(bitmap,
                "#####.",
                "####..",
                "###...",
                "##....",
                "#.....",
                "......");
        }

        [Fact]
        public void FillPolygon_DefaultsToAlternateFillMode()
        {
            // A pentagram: its center is enclosed twice, so it is left empty under the alternate rule.
            var star = new[] { new PointF(10, 0), new PointF(16, 19), new PointF(0, 7), new PointF(20, 7), new PointF(4, 19) };

            using var alternate = TestImage.Draw(21, 21, g => g.FillPolygon(BlackBrush, star));
            using var winding = TestImage.Draw(21, 21, g => g.FillPolygon(BlackBrush, star, FillMode.Winding));

            Assert.Equal(0, alternate.GetPixel(10, 10).A);
            Assert.NotEqual(0, winding.GetPixel(10, 10).A);
            Assert.NotEqual(0, alternate.GetPixel(10, 3).A);
        }

        [Fact]
        public void FillPolygon_InvalidFillMode_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            var exception = Assert.Throws<InvalidEnumArgumentException>(() =>
                graphics.FillPolygon(BlackBrush, new[] { new Point(0, 0), new Point(2, 0), new Point(0, 2) }, (FillMode)7));

            Assert.Equal("fillMode", exception.ParamName);
        }

        [Fact]
        public void Polygon_FewerThanTwoPoints_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);
            var one = new[] { new Point(1, 1) };

            Assert.Equal("points", Assert.Throws<ArgumentException>(() => graphics.DrawPolygon(BlackPen, one)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => graphics.FillPolygon(BlackBrush, one)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => graphics.DrawPolygon(BlackPen, Array.Empty<PointF>())).ParamName);
        }

        [Fact]
        public void DrawArc_DrawsLikeDrawPathOfAddArc()
        {
            using var path = new GraphicsPath();
            path.AddArc(1, 1, 16, 10, 30, 200);

            using var expected = TestImage.Draw(19, 13, g => g.DrawPath(BlackPen, path));
            using var actual = TestImage.Draw(19, 13, g => g.DrawArc(BlackPen, 1, 1, 16, 10, 30, 200));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawArc_FullTurn_DrawsLikeDrawEllipse()
        {
            using var expected = TestImage.Draw(11, 7, g => g.DrawEllipse(BlackPen, 0, 0, 10, 6));
            using var actual = TestImage.Draw(11, 7, g => g.DrawArc(BlackPen, new Rectangle(0, 0, 10, 6), 0, 360));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawArc_Quarter_StaysInItsQuadrant()
        {
            using var bitmap = TestImage.Draw(11, 11, g => g.DrawArc(BlackPen, 0, 0, 10, 10, 0, 90));

            Assert.NotEqual(0, bitmap.GetPixel(10, 5).A);
            Assert.NotEqual(0, bitmap.GetPixel(5, 10).A);
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.True(x >= 5 && y >= 5 || bitmap.GetPixel(x, y).A == 0, $"Pixel ({x}, {y}) is outside the quadrant.");
                }
            }
        }

        [Fact]
        public void DrawPie_DrawsArcAndRadii()
        {
            using var path = new GraphicsPath();
            path.AddPie(0, 0, 10, 10, 0, 90);

            using var expected = TestImage.Draw(11, 11, g => g.DrawPath(BlackPen, path));
            using var bitmap = TestImage.Draw(11, 11, g => g.DrawPie(BlackPen, 0, 0, 10, 10, 0, 90));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(bitmap));
            for (int i = 5; i <= 10; i++)
            {
                Assert.NotEqual(0, bitmap.GetPixel(i, 5).A);
                Assert.NotEqual(0, bitmap.GetPixel(5, i).A);
            }

            Assert.Equal(0, bitmap.GetPixel(7, 7).A);
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.True(x >= 5 && y >= 5 || bitmap.GetPixel(x, y).A == 0, $"Pixel ({x}, {y}) is outside the quadrant.");
                }
            }
        }

        [Fact]
        public void FillPie_FillsLikeFillPathOfAddPie()
        {
            using var path = new GraphicsPath();
            path.AddPie(1, 1, 16, 12, -45, 135);

            using var expected = TestImage.Draw(19, 15, g => g.FillPath(BlackBrush, path));
            using var actual = TestImage.Draw(19, 15, g => g.FillPie(BlackBrush, new RectangleF(1, 1, 16, 12), -45, 135));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void FillPie_FullTurn_FillsLikeFillEllipse()
        {
            using var expected = TestImage.Draw(12, 8, g => g.FillEllipse(BlackBrush, 1, 1, 10, 6));
            using var actual = TestImage.Draw(12, 8, g => g.FillPie(BlackBrush, 1, 1, 10, 6, 0, 360));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ArcsAndPies_NegativeSize_DrawNothing()
        {
            using var bitmap = TestImage.Draw(10, 10, g =>
            {
                g.DrawArc(BlackPen, 8, 8, -6, -6, 0, 360);
                g.DrawPie(BlackPen, 8, 8, -6, 6, 0, 90);
                g.FillPie(BlackBrush, 8, 8, 6, -6, 0, 90);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawBezier_DrawsLikeDrawPathOfAddBezier()
        {
            using var path = new GraphicsPath();
            path.AddBezier(1, 8, 5, -4, 15, 16, 19, 1);

            using var expected = TestImage.Draw(21, 10, g => g.DrawPath(BlackPen, path));
            using var actual = TestImage.Draw(21, 10, g => g.DrawBezier(BlackPen, 1, 8, 5, -4, 15, 16, 19, 1));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawBezier_StraightControlPoints_DrawsALine()
        {
            using var bitmap = TestImage.Draw(7, 1, g =>
                g.DrawBezier(BlackPen, new Point(0, 0), new Point(2, 0), new Point(4, 0), new Point(6, 0)));

            TestImage.AssertMask(bitmap, "#######");
        }

        [Fact]
        public void DrawBeziers_ConnectsTheCurves()
        {
            var points = new[]
            {
                new Point(0, 4), new Point(2, 0), new Point(4, 0), new Point(6, 4),
                new Point(8, 8), new Point(10, 8), new Point(12, 4),
            };
            using var path = new GraphicsPath();
            path.AddBeziers(points);

            using var expected = TestImage.Draw(13, 9, g => g.DrawPath(BlackPen, path));
            using var actual = TestImage.Draw(13, 9, g => g.DrawBeziers(BlackPen, points));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
            Assert.NotEqual(0, actual.GetPixel(6, 4).A);
        }

        [Fact]
        public void DrawBeziers_WrongPointCount_Throws()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);

            var exception = Assert.Throws<ArgumentException>(() =>
                graphics.DrawBeziers(BlackPen, new[] { new PointF(0, 0), new PointF(1, 1), new PointF(2, 2), new PointF(3, 3), new PointF(4, 4) }));

            Assert.Equal("points", exception.ParamName);
        }
    }
}
