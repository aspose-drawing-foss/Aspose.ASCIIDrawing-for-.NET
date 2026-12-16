using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class HatchBrushTests
    {
        private static readonly Font Font = new("Arial", 10);

        [Fact]
        public void Constructor_SetsProperties()
        {
            using var brush = new HatchBrush(HatchStyle.Cross, Color.Red, Color.Blue);

            Assert.Equal(HatchStyle.Cross, brush.HatchStyle);
            Assert.Equal(Color.Red, brush.ForegroundColor);
            Assert.Equal(Color.Blue, brush.BackgroundColor);
        }

        [Fact]
        public void Constructor_WithoutBackground_UsesOpaqueBlack()
        {
            using var brush = new HatchBrush(HatchStyle.Cross, Color.Red);

            Assert.Equal(Color.Black.ToArgb(), brush.BackgroundColor.ToArgb());
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(53)]
        public void Constructor_InvalidStyle_Throws(int style)
        {
            Assert.Equal("hatchstyle", Assert.Throws<InvalidEnumArgumentException>(() => new HatchBrush((HatchStyle)style, Color.Red)).ParamName);
        }

        [Fact]
        public void Clone_CopiesEverything()
        {
            using var brush = new HatchBrush(HatchStyle.Weave, Color.Red, Color.Blue);

            var clone = Assert.IsType<HatchBrush>(brush.Clone());

            Assert.NotSame(brush, clone);
            Assert.Equal(HatchStyle.Weave, clone.HatchStyle);
            Assert.Equal(Color.Red, clone.ForegroundColor);
            Assert.Equal(Color.Blue, clone.BackgroundColor);
        }

        [Fact]
        public void Cross_DrawsAGridEveryEightPixels()
        {
            using var bitmap = Fill(HatchStyle.Cross, 9, 9);

            TestImage.AssertMask(bitmap,
                "#########",
                "#.......#",
                "#.......#",
                "#.......#",
                "#.......#",
                "#.......#",
                "#.......#",
                "#.......#",
                "#########");
        }

        [Fact]
        public void Diagonals_RunTheRightWay()
        {
            using var forward = Fill(HatchStyle.ForwardDiagonal, 4, 4);
            using var backward = Fill(HatchStyle.BackwardDiagonal, 8, 2);

            TestImage.AssertMask(forward, "#...", ".#..", "..#.", "...#");
            TestImage.AssertMask(backward, ".......#", "......#.");
        }

        [Theory]
        [InlineData(HatchStyle.Percent05, 3)]
        [InlineData(HatchStyle.Percent10, 6)]
        [InlineData(HatchStyle.Percent20, 13)]
        [InlineData(HatchStyle.Percent25, 16)]
        [InlineData(HatchStyle.Percent30, 19)]
        [InlineData(HatchStyle.Percent40, 26)]
        [InlineData(HatchStyle.Percent50, 32)]
        [InlineData(HatchStyle.Percent60, 38)]
        [InlineData(HatchStyle.Percent70, 45)]
        [InlineData(HatchStyle.Percent75, 48)]
        [InlineData(HatchStyle.Percent80, 51)]
        [InlineData(HatchStyle.Percent90, 58)]
        public void Percent_FillsThatShareOfPixels(HatchStyle style, int count)
        {
            using var bitmap = Fill(style, 8, 8);

            Assert.Equal(count, TestImage.Mask(bitmap).Count(c => c == '#'));
        }

        [Fact]
        public void Percent50_IsACheckerboard()
        {
            using var bitmap = Fill(HatchStyle.Percent50, 4, 2);

            TestImage.AssertMask(bitmap, "#.#.", ".#.#");
        }

        [Fact]
        public void EveryStyle_HasItsOwnPattern()
        {
            var masks = new Dictionary<string, HatchStyle>();
            for (var style = HatchStyle.Horizontal; style <= HatchStyle.SolidDiamond; style++)
            {
                using var bitmap = Fill(style, 8, 8);
                string mask = TestImage.Mask(bitmap);

                Assert.Contains('#', mask);
                Assert.Contains('.', mask);
                Assert.False(masks.TryGetValue(mask, out var other), $"{style} has the same pattern as {other}.");
                masks[mask] = style;
            }
        }

        [Fact]
        public void Pattern_RepeatsEveryEightPixels()
        {
            using var bitmap = Fill(HatchStyle.Weave, 16, 16);

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Assert.Equal(bitmap.GetPixel(x, y), bitmap.GetPixel(x + 8, y + 8));
                }
            }
        }

        [Fact]
        public void BackgroundColor_FillsTheRest()
        {
            var brush = new HatchBrush(HatchStyle.Horizontal, Color.Black, Color.White);

            using var bitmap = TestImage.Draw(3, 2, g => g.FillRectangle(brush, 0, 0, 3, 2));

            Assert.Equal(["@@@", "   "], TestImage.SaveToLines(bitmap));
            Assert.Equal(Color.White.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
        }

        [Fact]
        public void Pattern_IsAlignedToTheImageNotTheShape()
        {
            using var whole = Fill(HatchStyle.DiagonalCross, 10, 10);
            using var parts = TestImage.Draw(10, 10, g =>
            {
                var brush = new HatchBrush(HatchStyle.DiagonalCross, Color.Black, Color.Transparent);
                g.FillRectangle(brush, 0, 0, 3, 10);
                g.FillRectangle(brush, 3, 0, 7, 10);
            });

            Assert.Equal(TestImage.Mask(whole), TestImage.Mask(parts));
        }

        [Fact]
        public void WorldTransform_DoesNotMoveThePattern()
        {
            using var expected = Fill(HatchStyle.Vertical, 10, 2);
            using var actual = TestImage.Draw(10, 2, g =>
            {
                g.TranslateTransform(3, 0);
                g.ScaleTransform(2, 1);
                g.FillRectangle(new HatchBrush(HatchStyle.Vertical, Color.Black, Color.Transparent), -2, 0, 10, 2);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void RenderingOrigin_MovesThePattern()
        {
            using var bitmap = TestImage.Draw(4, 3, g =>
            {
                g.RenderingOrigin = new Point(2, 1);
                g.FillRectangle(new HatchBrush(HatchStyle.Cross, Color.Black, Color.Transparent), 0, 0, 4, 3);
            });

            TestImage.AssertMask(bitmap,
                "..#.",
                "####",
                "..#.");
        }

        [Fact]
        public void RenderingOrigin_IsSavedAndRestored()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            var state = graphics.Save();
            graphics.RenderingOrigin = new Point(3, 4);
            graphics.Restore(state);

            Assert.Equal(Point.Empty, graphics.RenderingOrigin);
        }

        [Fact]
        public void HatchedText_IsWrittenWhereTheBrushIsNotTransparent()
        {
            using var bitmap = TestImage.Draw(4, 1, g =>
                g.DrawString("abcd", Font, new HatchBrush(HatchStyle.NarrowVertical, Color.Black, Color.Transparent), 0, 0));

            Assert.Equal(["a c "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void HatchBrush_WorksWithEveryFill()
        {
            var brush = new HatchBrush(HatchStyle.Percent50, Color.Black, Color.Transparent);
            using var path = new GraphicsPath();
            path.AddEllipse(0, 10, 9, 9);

            using var bitmap = TestImage.Draw(10, 30, g =>
            {
                g.FillRectangle(brush, 0, 0, 10, 4);
                g.FillEllipse(brush, 0, 4, 9, 5);
                g.FillPath(brush, path);
                g.FillPolygon(brush, new[] { new Point(0, 20), new Point(9, 20), new Point(0, 29) });
                g.FillPie(brush, 0, 20, 9, 9, 0, 90);
            });

            Assert.Equal(["@ @ @ @ @ ", " @ @ @ @ @"], TestImage.SaveToLines(bitmap)[..2]);
        }

        private static Bitmap Fill(HatchStyle style, int width, int height)
        {
            var brush = new HatchBrush(style, Color.Black, Color.Transparent);
            return TestImage.Draw(width, height, g => g.FillRectangle(brush, 0, 0, width, height));
        }
    }
}
