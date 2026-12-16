using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsClipTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);
        private static readonly Font Font = new("Arial", 10);

        [Fact]
        public void Clip_IsInfiniteByDefault()
        {
            using var bitmap = new Bitmap(5, 4);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.True(graphics.Clip.IsInfinite(graphics));
            Assert.False(graphics.IsClipEmpty);
            Assert.False(graphics.IsVisibleClipEmpty);
            Assert.Equal(new RectangleF(-4194304, -4194304, 8388608, 8388608), graphics.ClipBounds);
            Assert.Equal(new RectangleF(0, 0, 5, 4), graphics.VisibleClipBounds);
        }

        [Theory]
        [InlineData(1, 1, 3, 2)]
        [InlineData(-2, -2, 4, 4)]
        public void SetClip_IntegerRectangle_KeepsThePixelsFillRectangleWouldPaint(int x, int y, int width, int height)
        {
            using var expected = TestImage.Draw(6, 5, g => g.FillRectangle(BlackBrush, x, y, width, height));
            using var actual = TestImage.Draw(6, 5, g =>
            {
                g.SetClip(new Rectangle(x, y, width, height));
                g.FillRectangle(BlackBrush, -10, -10, 100, 100);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void SetClip_FractionalRectangle_SamplesPixelsLikeFillPath()
        {
            var rect = new RectangleF(0.5f, 1.25f, 3.5f, 2);
            using var path = new GraphicsPath();
            path.AddRectangle(rect);

            using var expected = TestImage.Draw(6, 5, g => g.FillPath(BlackBrush, path));
            using var actual = TestImage.Draw(6, 5, g =>
            {
                g.SetClip(rect);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(actual,
                "......",
                "####..",
                "####..",
                "......",
                "......");
            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void SetClip_Path_KeepsThePixelsFillPathWouldPaint()
        {
            using var path = new GraphicsPath();
            path.AddEllipse(1, 1, 14, 9);
            path.AddPolygon(new[] { new PointF(8, 0), new PointF(16, 12), new PointF(3, 11) });

            using var expected = TestImage.Draw(18, 13, g => g.FillPath(BlackBrush, path));
            using var actual = TestImage.Draw(18, 13, g =>
            {
                g.SetClip(path);
                g.Clear(Color.Black);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void Clip_LimitsEveryKindOfDrawing()
        {
            using var bitmap = TestImage.Draw(7, 5, g =>
            {
                g.SetClip(new Rectangle(2, 1, 3, 3));
                g.DrawLine(BlackPen, 0, 1, 6, 1);
                g.DrawRectangle(BlackPen, 0, 0, 6, 4);
                g.FillEllipse(BlackBrush, 0, 2, 7, 3);
                g.DrawString("abcdefg", Font, BlackBrush, 0, 3);
            });

            Assert.Equal(["       ", "  @@@  ", "  @@@  ", "  cde  ", "       "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Clear_OnlyClearsTheClip()
        {
            using var bitmap = TestImage.Draw(4, 2, g =>
            {
                g.Clear(Color.Black);
                g.SetClip(new Rectangle(1, 0, 2, 1));
                g.Clear(Color.Transparent);
            });

            TestImage.AssertMask(bitmap,
                "#..#",
                "####");
        }

        [Theory]
        [InlineData(CombineMode.Replace, "...#####")]
        [InlineData(CombineMode.Intersect, "...##...")]
        [InlineData(CombineMode.Union, "########")]
        [InlineData(CombineMode.Xor, "###..###")]
        [InlineData(CombineMode.Exclude, "###.....")]
        [InlineData(CombineMode.Complement, ".....###")]
        public void SetClip_CombineModes(CombineMode mode, string expected)
        {
            using var bitmap = TestImage.Draw(8, 1, g =>
            {
                g.SetClip(new Rectangle(0, 0, 5, 1));
                g.SetClip(new Rectangle(3, 0, 5, 1), mode);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap, expected);
        }

        [Fact]
        public void IntersectClipAndExcludeClip_NarrowTheClip()
        {
            using var region = new Region(new Rectangle(4, 0, 1, 3));

            using var bitmap = TestImage.Draw(6, 3, g =>
            {
                g.IntersectClip(new Rectangle(1, 0, 5, 3));
                g.IntersectClip(new RectangleF(0, 0, 5, 3));
                g.ExcludeClip(new Rectangle(2, 1, 1, 1));
                g.ExcludeClip(region);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap,
                ".###..",
                ".#.#..",
                ".###..");
        }

        [Fact]
        public void IntersectClip_Region_UsesItsArea()
        {
            using var path = new GraphicsPath();
            path.AddPolygon(new[] { new Point(0, 0), new Point(6, 0), new Point(0, 6) });
            using var region = new Region(path);

            using var bitmap = TestImage.Draw(6, 6, g =>
            {
                g.IntersectClip(region);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap,
                "#####.",
                "####..",
                "###...",
                "##....",
                "#.....",
                "......");
        }

        [Fact]
        public void SetClip_IsMappedThroughTheWorldTransform()
        {
            using var bitmap = TestImage.Draw(6, 3, g =>
            {
                g.TranslateTransform(2, 1);
                g.SetClip(new Rectangle(0, 0, 3, 1));
                g.ResetTransform();
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap,
                "......",
                "..###.",
                "......");
        }

        [Fact]
        public void SetClip_RotatedRectangle_KeepsThePixelsARotatedFillWouldPaint()
        {
            using var matrix = new Matrix();
            matrix.RotateAt(30, new PointF(10, 10));

            using var expected = TestImage.Draw(21, 21, g =>
            {
                g.Transform = matrix;
                g.FillRectangle(BlackBrush, 4, 6, 12, 8);
            });
            using var actual = TestImage.Draw(21, 21, g =>
            {
                g.Transform = matrix;
                g.SetClip(new RectangleF(4, 6, 12, 8));
                g.ResetTransform();
                g.Clear(Color.Black);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ClipAndClipBounds_AreInWorldCoordinates()
        {
            using var bitmap = new Bitmap(10, 10);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.TranslateTransform(2, 0);
            graphics.SetClip(new Rectangle(0, 0, 2, 2));

            Assert.Equal(new RectangleF(0, 0, 2, 2), graphics.ClipBounds);
            Assert.True(graphics.Clip.IsVisible(1, 1));

            graphics.ResetTransform();

            Assert.Equal(new RectangleF(2, 0, 2, 2), graphics.ClipBounds);
            Assert.True(graphics.Clip.IsVisible(3, 1));
        }

        [Fact]
        public void Clip_SetterCopiesAndGetterReturnsACopy()
        {
            using var bitmap = new Bitmap(10, 10);
            using var graphics = Graphics.FromImage(bitmap);
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            graphics.Clip = region;
            region.Union(new Rectangle(5, 5, 2, 2));
            graphics.Clip.MakeInfinite();

            Assert.Equal(new RectangleF(0, 0, 2, 2), graphics.ClipBounds);
        }

        [Fact]
        public void Clip_SetterMapsThroughTheWorldTransform()
        {
            using var bitmap = TestImage.Draw(5, 2, g =>
            {
                g.ScaleTransform(2, 1);
                g.Clip = new Region(new RectangleF(1, 0, 1, 1));
                g.ResetTransform();
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap,
                "..##.",
                ".....");
        }

        [Fact]
        public void ResetClip_RemovesTheLimit()
        {
            using var bitmap = new Bitmap(3, 1);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.SetClip(new Rectangle(0, 0, 1, 1));
            graphics.ResetClip();
            graphics.Clear(Color.Black);

            TestImage.AssertMask(bitmap, "###");
            Assert.True(graphics.Clip.IsInfinite(graphics));
        }

        [Fact]
        public void TranslateClip_MovesByWorldUnits()
        {
            using var bitmap = TestImage.Draw(8, 1, g =>
            {
                g.SetClip(new Rectangle(0, 0, 2, 1));
                g.ScaleTransform(2, 2);
                g.TranslateClip(1, 0);
                g.TranslateClip(0.5f, 0);
                g.ResetTransform();
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap, "...##...");
        }

        [Fact]
        public void SetClip_Graphics_CopiesItsClip()
        {
            using var source = new Bitmap(5, 1);
            using var sourceGraphics = Graphics.FromImage(source);
            sourceGraphics.TranslateTransform(1, 0);
            sourceGraphics.SetClip(new Rectangle(0, 0, 2, 1));

            using var bitmap = TestImage.Draw(5, 1, g =>
            {
                g.TranslateTransform(10, 0);
                g.SetClip(sourceGraphics);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap, ".##..");
        }

        [Fact]
        public void Restore_BringsBackTheSavedClip()
        {
            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.SetClip(new Rectangle(0, 0, 3, 1));
                var state = g.Save();
                g.SetClip(new Rectangle(0, 0, 1, 1));
                g.Restore(state);
                g.Clear(Color.Black);
            });

            TestImage.AssertMask(bitmap, "###.");
        }

        [Fact]
        public void EmptyClip_DrawsNothing()
        {
            using var bitmap = new Bitmap(4, 4);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.SetClip(new Rectangle(0, 0, 2, 2));
            graphics.IntersectClip(new Rectangle(3, 3, 1, 1));
            graphics.Clear(Color.Black);
            graphics.DrawString("x", Font, BlackBrush, 1, 1);

            Assert.True(graphics.IsClipEmpty);
            Assert.True(graphics.IsVisibleClipEmpty);
            Assert.Equal(RectangleF.Empty, graphics.ClipBounds);
            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void ClipOffTheImage_IsNotEmptyButNotVisible()
        {
            using var bitmap = new Bitmap(4, 4);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.SetClip(new Rectangle(10, 10, 2, 2));

            Assert.False(graphics.IsClipEmpty);
            Assert.True(graphics.IsVisibleClipEmpty);
            Assert.Equal(RectangleF.Empty, graphics.VisibleClipBounds);
        }

        [Fact]
        public void VisibleClipBounds_IsClippedToTheImage()
        {
            using var bitmap = new Bitmap(8, 6);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SetClip(new Rectangle(4, -3, 10, 5));

            Assert.Equal(RectangleF.FromLTRB(4, 0, 8, 2), graphics.VisibleClipBounds);

            graphics.TranslateTransform(1, 1);

            Assert.Equal(RectangleF.FromLTRB(3, -1, 7, 1), graphics.VisibleClipBounds);
        }

        [Fact]
        public void IsVisible_Point_ChecksImageAndClip()
        {
            using var bitmap = new Bitmap(4, 4);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.True(graphics.IsVisible(3, 3));
            Assert.False(graphics.IsVisible(4, 0));
            Assert.False(graphics.IsVisible(new PointF(-0.1f, 0)));

            graphics.SetClip(new Rectangle(1, 1, 2, 2));

            Assert.True(graphics.IsVisible(new Point(1, 1)));
            Assert.False(graphics.IsVisible(0.5f, 1.5f));

            graphics.TranslateTransform(1, 1);

            Assert.True(graphics.IsVisible(0, 0));
            Assert.False(graphics.IsVisible(2, 2));
        }

        [Fact]
        public void IsVisible_Rectangle_TellsWhetherAFillWouldPaint()
        {
            using var bitmap = new Bitmap(6, 6);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SetClip(new Rectangle(2, 2, 2, 2));

            Assert.True(graphics.IsVisible(new Rectangle(0, 0, 3, 3)));
            Assert.True(graphics.IsVisible(2.6f, 2.6f, 5f, 5f));
            Assert.False(graphics.IsVisible(3.6f, 3.6f, 5f, 5f));
            Assert.False(graphics.IsVisible(new RectangleF(0, 0, 2, 6)));
            Assert.False(graphics.IsVisible(4, 0, 2, 6));
            Assert.False(graphics.IsVisible(new Rectangle(2, 2, 0, 2)));
        }

        [Fact]
        public void InvalidArguments_Throw()
        {
            using var bitmap = new Bitmap(2, 2);
            using var graphics = Graphics.FromImage(bitmap);
            var mode = (CombineMode)9;

            Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => graphics.Clip = null!).ParamName);
            Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => graphics.SetClip((GraphicsPath)null!)).ParamName);
            Assert.Equal("g", Assert.Throws<ArgumentNullException>(() => graphics.SetClip((Graphics)null!)).ParamName);
            Assert.Equal("region", Assert.Throws<ArgumentNullException>(() => graphics.IntersectClip((Region)null!)).ParamName);
            Assert.Equal("region", Assert.Throws<ArgumentNullException>(() => graphics.ExcludeClip((Region)null!)).ParamName);
            Assert.Equal("combineMode", Assert.Throws<InvalidEnumArgumentException>(() => graphics.SetClip(new Rectangle(0, 0, 1, 1), mode)).ParamName);
            Assert.Equal("combineMode", Assert.Throws<InvalidEnumArgumentException>(() => graphics.SetClip(new Region(), mode)).ParamName);
            Assert.True(graphics.Clip.IsInfinite(graphics));
        }
    }
}
