using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsPathDrawingTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void DrawPath_NullArguments_Throw()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);
            using var path = new GraphicsPath();

            Assert.Equal("pen", Assert.Throws<ArgumentNullException>(() => graphics.DrawPath(null!, path)).ParamName);
            Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => graphics.DrawPath(BlackPen, null!)).ParamName);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public void DrawPath_Rectangle_DrawsLikeDrawRectangle(int penWidth)
        {
            var pen = new Pen(Color.Black, penWidth);
            using var path = CreatePath(p => p.AddRectangle(new Rectangle(2, 2, 6, 5)));

            using var expected = TestImage.Draw(11, 10, g => g.DrawRectangle(pen, 2, 2, 6, 5));
            using var actual = TestImage.Draw(11, 10, g => g.DrawPath(pen, path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawPath_Ellipse_DrawsLikeDrawEllipse()
        {
            using var path = CreatePath(p => p.AddEllipse(0, 0, 10, 6));

            using var expected = TestImage.Draw(11, 7, g => g.DrawEllipse(BlackPen, 0, 0, 10, 6));
            using var actual = TestImage.Draw(11, 7, g => g.DrawPath(BlackPen, path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawPath_EllipseWithThickPen_DrawsLikeDrawEllipse()
        {
            var pen = new Pen(Color.Black, 3);
            using var path = CreatePath(p => p.AddEllipse(2, 2, 16, 10));

            using var expected = TestImage.Draw(21, 15, g => g.DrawEllipse(pen, 2, 2, 16, 10));
            using var actual = TestImage.Draw(21, 15, g => g.DrawPath(pen, path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawPath_OpenFigure_IsNotClosed()
        {
            using var path = CreatePath(p => p.AddLines(new[] { new Point(0, 0), new Point(4, 0), new Point(4, 3) }));

            using var bitmap = TestImage.Draw(5, 4, g => g.DrawPath(BlackPen, path));

            TestImage.AssertMask(bitmap,
                "#####",
                "....#",
                "....#",
                "....#");
        }

        [Fact]
        public void DrawPath_ClosedFigure_DrawsLineBackToStart()
        {
            using var path = CreatePath(p =>
            {
                p.AddLines(new[] { new Point(0, 0), new Point(4, 0), new Point(4, 3), new Point(0, 3) });
                p.CloseFigure();
            });

            using var bitmap = TestImage.Draw(5, 4, g => g.DrawPath(BlackPen, path));

            TestImage.AssertMask(bitmap,
                "#####",
                "#...#",
                "#...#",
                "#####");
        }

        [Fact]
        public void DrawPath_SeparateFigures_AreNotJoined()
        {
            using var path = CreatePath(p =>
            {
                p.AddLine(0, 0, 4, 0);
                p.StartFigure();
                p.AddLine(0, 2, 4, 2);
            });

            using var bitmap = TestImage.Draw(5, 3, g => g.DrawPath(BlackPen, path));

            TestImage.AssertMask(bitmap,
                "#####",
                ".....",
                "#####");
        }

        [Fact]
        public void DrawPath_Bezier_FollowsTheCurve()
        {
            using var path = CreatePath(p => p.AddBezier(1, 8, 5, -4, 15, 16, 19, 1));

            using var bitmap = TestImage.Draw(21, 10, g => g.DrawPath(BlackPen, path));

            TestImage.AssertMask(bitmap,
                ".....................",
                "...................#.",
                "...................#.",
                "..................#..",
                "....####..........#..",
                "...#....##.......#...",
                "..#.......###...#....",
                ".#..........####.....",
                ".#...................",
                ".....................");
        }

        [Fact]
        public void DrawPath_ThickPenCorner_IsMitered()
        {
            using var path = CreatePath(p => p.AddLines(new[] { new Point(1, 1), new Point(6, 1), new Point(6, 6) }));

            using var bitmap = TestImage.Draw(9, 8, g => g.DrawPath(new Pen(Color.Black, 3), path));

            TestImage.AssertMask(bitmap,
                ".#######.",
                ".#######.",
                ".#######.",
                ".....###.",
                ".....###.",
                ".....###.",
                ".....###.",
                ".........");
        }

        [Fact]
        public void DrawPath_ThickPenSharpCorner_IsBeveled()
        {
            using var path = CreatePath(p => p.AddLines(new[] { new PointF(2, 3), new PointF(25, 5), new PointF(2, 7) }));

            using var bitmap = TestImage.Draw(40, 11, g => g.DrawPath(new Pen(Color.Black, 3), path));

            // A miter would reach about 17 pixels past the corner.
            Assert.NotEqual(0, bitmap.GetPixel(25, 5).A);
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 27; x < bitmap.Width; x++)
                {
                    Assert.Equal(0, bitmap.GetPixel(x, y).A);
                }
            }
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(0f)]
        [InlineData(0.5f)]
        public void DrawPath_PenWidthAtMostOne_DrawsLikeWidthOne(float width)
        {
            using var path = CreatePath(p => p.AddPolygon(new[] { new Point(0, 0), new Point(7, 2), new Point(3, 6) }));

            using var expected = TestImage.Draw(8, 7, g => g.DrawPath(BlackPen, path));
            using var actual = TestImage.Draw(8, 7, g => g.DrawPath(new Pen(Color.Black, width), path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawPath_TranslucentPen_PaintsEachPixelOnce()
        {
            var pen = new Pen(Color.FromArgb(128, 0, 0, 0));
            using var path = CreatePath(p =>
            {
                p.AddRectangle(new Rectangle(0, 0, 4, 4));
                p.AddRectangle(new Rectangle(2, 2, 4, 4));
                p.AddEllipse(1, 1, 5, 5);
            });

            using var bitmap = TestImage.Draw(7, 7, g => g.DrawPath(pen, path));

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.Contains(bitmap.GetPixel(x, y).A, new[] { 0, 128 });
                }
            }
        }

        [Fact]
        public void DrawPath_SinglePointOrEmpty_DrawsNothing()
        {
            using var point = CreatePath(p => p.AddLine(1, 1, 1, 1));
            using var empty = new GraphicsPath();

            using var bitmap = TestImage.Draw(3, 3, g =>
            {
                g.DrawPath(BlackPen, point);
                g.DrawPath(new Pen(Color.Black, 3), point);
                g.DrawPath(BlackPen, empty);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawPath_NonFiniteFigure_IsSkipped()
        {
            using var path = CreatePath(p =>
            {
                p.AddLine(0, 0, float.NaN, 2);
                p.StartFigure();
                p.AddLine(0, 2, 4, 2);
            });

            using var bitmap = TestImage.Draw(5, 3, g =>
            {
                g.DrawPath(BlackPen, path);
                g.DrawPath(new Pen(Color.Black, 1.5f), path);
            });

            Assert.Equal(0, bitmap.GetPixel(0, 0).A);
            Assert.NotEqual(0, bitmap.GetPixel(2, 2).A);
        }

        [Fact]
        public void DrawPath_PartlyOutsideImage_IsClipped()
        {
            using var path = CreatePath(p => p.AddRectangle(new Rectangle(-2, -2, 4, 4)));

            using var bitmap = TestImage.Draw(4, 4, g => g.DrawPath(BlackPen, path));

            TestImage.AssertMask(bitmap,
                "..#.",
                "..#.",
                "###.",
                "....");
        }

        [Fact]
        public void FillPath_NullArguments_Throw()
        {
            using var bitmap = new Bitmap(3, 3);
            using var graphics = Graphics.FromImage(bitmap);
            using var path = new GraphicsPath();

            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.FillPath(null!, path)).ParamName);
            Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => graphics.FillPath(BlackBrush, null!)).ParamName);
        }

        [Fact]
        public void FillPath_Rectangle_FillsLikeFillRectangle()
        {
            using var path = CreatePath(p => p.AddRectangle(new Rectangle(1, 2, 4, 3)));

            using var expected = TestImage.Draw(7, 6, g => g.FillRectangle(BlackBrush, 1, 2, 4, 3));
            using var actual = TestImage.Draw(7, 6, g => g.FillPath(BlackBrush, path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Theory]
        [InlineData(4, 4)]
        [InlineData(10, 6)]
        public void FillPath_Ellipse_FillsLikeFillEllipse(int width, int height)
        {
            using var path = CreatePath(p => p.AddEllipse(1, 1, width, height));

            using var expected = TestImage.Draw(width + 2, height + 2, g => g.FillEllipse(BlackBrush, 1, 1, width, height));
            using var actual = TestImage.Draw(width + 2, height + 2, g => g.FillPath(BlackBrush, path));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void FillPath_Triangle_FillsPixelsWhoseCentersAreInside()
        {
            using var path = CreatePath(p => p.AddPolygon(new[] { new Point(0, 0), new Point(6, 0), new Point(0, 6) }));

            using var bitmap = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                "#####.",
                "####..",
                "###...",
                "##....",
                "#.....",
                "......");
        }

        [Fact]
        public void FillPath_OpenFigure_IsFilledAsIfClosed()
        {
            using var open = CreatePath(p => p.AddLines(new[] { new Point(0, 0), new Point(6, 0), new Point(0, 6) }));
            using var closed = CreatePath(p => p.AddPolygon(new[] { new Point(0, 0), new Point(6, 0), new Point(0, 6) }));

            using var expected = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, closed));
            using var actual = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, open));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void FillPath_AlternateFillMode_LeavesNestedFigureEmpty()
        {
            using var path = CreatePath(p =>
            {
                p.AddRectangle(new Rectangle(0, 0, 6, 6));
                p.AddRectangle(new Rectangle(2, 2, 2, 2));
            });

            using var bitmap = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                "######",
                "######",
                "##..##",
                "##..##",
                "######",
                "######");
        }

        [Fact]
        public void FillPath_WindingFillMode_FillsNestedFigureWithSameDirection()
        {
            using var path = CreatePath(p =>
            {
                p.FillMode = FillMode.Winding;
                p.AddRectangle(new Rectangle(0, 0, 6, 6));
                p.AddRectangle(new Rectangle(2, 2, 2, 2));
            });

            using var bitmap = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                "######",
                "######",
                "######",
                "######",
                "######",
                "######");
        }

        [Fact]
        public void FillPath_WindingFillMode_LeavesNestedFigureWithOppositeDirectionEmpty()
        {
            using var path = CreatePath(p =>
            {
                p.FillMode = FillMode.Winding;
                p.AddRectangle(new Rectangle(0, 0, 6, 6));
                p.AddPolygon(new[] { new Point(2, 2), new Point(2, 4), new Point(4, 4), new Point(4, 2) });
            });

            using var bitmap = TestImage.Draw(6, 6, g => g.FillPath(BlackBrush, path));

            Assert.Equal(0, bitmap.GetPixel(2, 2).A);
            Assert.Equal(0, bitmap.GetPixel(3, 3).A);
            Assert.NotEqual(0, bitmap.GetPixel(1, 1).A);
        }

        [Fact]
        public void FillPath_Pie_StaysInItsQuadrant()
        {
            using var path = CreatePath(p => p.AddPie(1, 1, 12, 12, 0, 90));

            using var bitmap = TestImage.Draw(15, 15, g => g.FillPath(BlackBrush, path));

            Assert.NotEqual(0, bitmap.GetPixel(9, 9).A);
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Assert.True(x >= 7 && y >= 7 || bitmap.GetPixel(x, y).A == 0, $"Pixel ({x}, {y}) is outside the quadrant.");
                }
            }
        }

        [Fact]
        public void FillPath_TranslucentBrush_PaintsOverlappingFiguresOnce()
        {
            var brush = new SolidBrush(Color.FromArgb(128, 0, 0, 0));
            using var path = CreatePath(p =>
            {
                p.FillMode = FillMode.Winding;
                p.AddRectangle(new Rectangle(0, 0, 4, 4));
                p.AddRectangle(new Rectangle(2, 2, 4, 4));
            });

            using var bitmap = TestImage.Draw(6, 6, g => g.FillPath(brush, path));

            Assert.Equal(128, bitmap.GetPixel(3, 3).A);
            Assert.Equal(128, bitmap.GetPixel(0, 0).A);
            Assert.Equal(0, bitmap.GetPixel(5, 0).A);
        }

        [Fact]
        public void FillPath_PartlyOutsideImage_IsClipped()
        {
            using var path = CreatePath(p => p.AddRectangle(new Rectangle(-2, -2, 4, 4)));

            using var bitmap = TestImage.Draw(4, 4, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                "##..",
                "##..",
                "....",
                "....");
        }

        [Fact]
        public void FillPath_HugeCoordinates_IsClippedToImage()
        {
            using var path = CreatePath(p => p.AddPolygon(new[] { new PointF(-1e9f, 1), new PointF(1e9f, 1), new PointF(1e9f, 3), new PointF(-1e9f, 3) }));

            using var bitmap = TestImage.Draw(5, 5, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                ".....",
                "#####",
                "#####",
                ".....",
                ".....");
        }

        [Fact]
        public void FillPath_NonFiniteFigure_IsSkipped()
        {
            using var path = CreatePath(p =>
            {
                p.AddPolygon(new[] { new PointF(0, 0), new PointF(float.PositiveInfinity, 0), new PointF(0, 2) });
                p.AddRectangle(new Rectangle(2, 2, 2, 2));
            });

            using var bitmap = TestImage.Draw(4, 4, g => g.FillPath(BlackBrush, path));

            TestImage.AssertMask(bitmap,
                "....",
                "....",
                "..##",
                "..##");
        }

        [Fact]
        public void FillPath_EmptyOrFlat_DrawsNothing()
        {
            using var empty = new GraphicsPath();
            using var flat = CreatePath(p => p.AddLine(0, 1, 3, 1));

            using var bitmap = TestImage.Draw(4, 4, g =>
            {
                g.FillPath(BlackBrush, empty);
                g.FillPath(BlackBrush, flat);
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        private static GraphicsPath CreatePath(Action<GraphicsPath> build)
        {
            var path = new GraphicsPath();
            build(path);
            return path;
        }
    }
}
