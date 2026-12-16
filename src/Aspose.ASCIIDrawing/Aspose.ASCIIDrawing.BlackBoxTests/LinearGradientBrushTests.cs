using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class LinearGradientBrushTests
    {
        [Fact]
        public void BlackToWhite_RunsAcrossTheCharacterRamp()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            using var bitmap = TestImage.Draw(10, 1, g => g.FillRectangle(brush, 0, 0, 10, 1));

            Assert.Equal(["@%#*+=-:. "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Pixels_TakeTheColorAtTheMiddleOfTheirArea()
        {
            var brush = new LinearGradientBrush(new Point(0, 0), new Point(10, 0), Color.FromArgb(0, 0, 0), Color.FromArgb(200, 100, 50));

            using var bitmap = TestImage.Draw(10, 1, g => g.FillRectangle(brush, 0, 0, 10, 1));

            Assert.Equal(Color.FromArgb(10, 5, 3).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
            Assert.Equal(Color.FromArgb(190, 95, 48).ToArgb(), bitmap.GetPixel(9, 0).ToArgb());
        }

        [Fact]
        public void Alpha_IsBlendedToo()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(2, 0), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(200, 0, 0, 0));

            using var bitmap = TestImage.Draw(2, 1, g => g.FillRectangle(brush, 0, 0, 2, 1));

            Assert.Equal(50, bitmap.GetPixel(0, 0).A);
            Assert.Equal(150, bitmap.GetPixel(1, 0).A);
        }

        [Fact]
        public void Tile_RepeatsBeyondTheEnds()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            using var bitmap = TestImage.Draw(20, 1, g => g.FillRectangle(brush, 0, 0, 20, 1));

            Assert.Equal(WrapMode.Tile, brush.WrapMode);
            Assert.Equal(bitmap.GetPixel(0, 0), bitmap.GetPixel(10, 0));
            Assert.Equal(bitmap.GetPixel(9, 0), bitmap.GetPixel(19, 0));
        }

        [Theory]
        [InlineData(WrapMode.TileFlipX)]
        [InlineData(WrapMode.TileFlipY)]
        [InlineData(WrapMode.TileFlipXY)]
        public void TileFlip_MirrorsEveryOtherRepeat(WrapMode mode)
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White) { WrapMode = mode };

            using var bitmap = TestImage.Draw(20, 1, g => g.FillRectangle(brush, -10, 0, 30, 1));

            Assert.Equal(bitmap.GetPixel(9, 0), bitmap.GetPixel(10, 0));
            Assert.Equal(bitmap.GetPixel(0, 0), bitmap.GetPixel(19, 0));
        }

        [Fact]
        public void WrapMode_Clamp_IsNotAllowed()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            Assert.Throws<ArgumentException>(() => brush.WrapMode = WrapMode.Clamp);
            Assert.Throws<InvalidEnumArgumentException>(() => brush.WrapMode = (WrapMode)7);
            Assert.Equal(WrapMode.Tile, brush.WrapMode);
        }

        [Fact]
        public void Points_GradientRunsAtRightAnglesToTheirLine()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(0, 8), Color.Black, Color.White);

            using var bitmap = TestImage.Draw(3, 8, g => g.FillRectangle(brush, 0, 0, 3, 8));

            Assert.Equal(bitmap.GetPixel(0, 3), bitmap.GetPixel(2, 3));
            Assert.True(bitmap.GetPixel(0, 1).R < bitmap.GetPixel(0, 6).R);
        }

        [Fact]
        public void Horizontal_MatchesTheAngleZero()
        {
            var rect = new RectangleF(0, 0, 10, 4);
            var mode = new LinearGradientBrush(rect, Color.Black, Color.White, LinearGradientMode.Horizontal);
            var angle = new LinearGradientBrush(rect, Color.Black, Color.White, 0f);
            var points = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            using var fromMode = TestImage.Draw(10, 4, g => g.FillRectangle(mode, rect));
            using var fromAngle = TestImage.Draw(10, 4, g => g.FillRectangle(angle, rect));
            using var fromPoints = TestImage.Draw(10, 4, g => g.FillRectangle(points, rect));

            Assert.Equal(fromPoints.ToString(), fromMode.ToString());
            Assert.Equal(fromPoints.ToString(), fromAngle.ToString());
        }

        [Fact]
        public void Vertical_RunsTopToBottom()
        {
            var brush = new LinearGradientBrush(new Rectangle(0, 0, 1, 10), Color.Black, Color.White, LinearGradientMode.Vertical);

            using var bitmap = TestImage.Draw(1, 10, g => g.FillRectangle(brush, 0, 0, 1, 10));

            Assert.Equal(["@", "%", "#", "*", "+", "=", "-", ":", ".", " "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void ForwardDiagonal_RunsCornerToCornerAlongTheOtherDiagonal()
        {
            var brush = new LinearGradientBrush(new RectangleF(0, 0, 20, 10), Color.Black, Color.White, LinearGradientMode.ForwardDiagonal);

            using var bitmap = TestImage.Draw(20, 10, g => g.FillRectangle(brush, 0, 0, 20, 10));

            // The other corners lie on either side of the middle color, mirrored around it.
            Assert.True(bitmap.GetPixel(0, 0).R < 20);
            Assert.True(bitmap.GetPixel(19, 9).R > 235);
            Assert.InRange(bitmap.GetPixel(19, 0).R + bitmap.GetPixel(0, 9).R, 254, 256);
        }

        [Fact]
        public void BackwardDiagonal_StartsAtTheUpperRight()
        {
            var brush = new LinearGradientBrush(new Rectangle(0, 0, 20, 10), Color.Black, Color.White, LinearGradientMode.BackwardDiagonal);

            using var bitmap = TestImage.Draw(20, 10, g => g.FillRectangle(brush, 0, 0, 20, 10));

            Assert.True(bitmap.GetPixel(19, 0).R < 20);
            Assert.True(bitmap.GetPixel(0, 9).R > 235);
            Assert.InRange(bitmap.GetPixel(0, 0).R + bitmap.GetPixel(19, 9).R, 254, 256);
        }

        [Fact]
        public void ScaleableAngle_MeasuresTheAngleOnTheSquaredRectangle()
        {
            var rect = new Rectangle(0, 0, 20, 10);
            var scaled = new LinearGradientBrush(rect, Color.Black, Color.White, 45, true);
            var diagonal = new LinearGradientBrush(rect, Color.Black, Color.White, LinearGradientMode.ForwardDiagonal);
            var unscaled = new LinearGradientBrush(rect, Color.Black, Color.White, 45f, false);

            using var fromScaled = TestImage.Draw(20, 10, g => g.FillRectangle(scaled, rect));
            using var fromDiagonal = TestImage.Draw(20, 10, g => g.FillRectangle(diagonal, rect));
            using var fromUnscaled = TestImage.Draw(20, 10, g => g.FillRectangle(unscaled, rect));

            Assert.Equal(fromDiagonal.ToString(), fromScaled.ToString());
            Assert.NotEqual(fromDiagonal.ToString(), fromUnscaled.ToString());
        }

        [Fact]
        public void WorldTransform_MovesTheGradientWithTheShape()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            using var expected = TestImage.Draw(15, 1, g => g.FillRectangle(brush, 0, 0, 10, 1));
            using var actual = TestImage.Draw(15, 1, g =>
            {
                g.TranslateTransform(5, 0);
                g.FillRectangle(brush, 0, 0, 10, 1);
            });

            Assert.Equal(expected.GetPixel(3, 0), actual.GetPixel(8, 0));
            Assert.Equal(TestImage.SaveToLines(expected)[0][..10], TestImage.SaveToLines(actual)[0][5..]);
        }

        [Fact]
        public void LinearColors_CanBeReplaced()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White);

            brush.LinearColors = new[] { Color.Red, Color.Blue };
            var colors = brush.LinearColors;
            colors[0] = Color.Green;

            Assert.Equal(new[] { Color.Red, Color.Blue }, brush.LinearColors);
            Assert.Throws<ArgumentException>(() => brush.LinearColors = new[] { Color.Red });
            Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => brush.LinearColors = null!).ParamName);
        }

        [Fact]
        public void Rectangle_IsTheDefiningRectangle()
        {
            var fromRect = new LinearGradientBrush(new RectangleF(1, 2, 3, 4), Color.Black, Color.White, 30f);
            var fromPoints = new LinearGradientBrush(new PointF(5, 1), new PointF(2, 7), Color.Black, Color.White);

            Assert.Equal(new RectangleF(1, 2, 3, 4), fromRect.Rectangle);
            Assert.Equal(RectangleF.FromLTRB(2, 1, 5, 7), fromPoints.Rectangle);
        }

        [Fact]
        public void Clone_IsIndependent()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(10, 0), Color.Black, Color.White) { WrapMode = WrapMode.TileFlipX, GammaCorrection = true };

            var clone = Assert.IsType<LinearGradientBrush>(brush.Clone());
            brush.LinearColors = new[] { Color.Red, Color.Blue };

            Assert.Equal(new[] { Color.Black, Color.White }, clone.LinearColors);
            Assert.Equal(WrapMode.TileFlipX, clone.WrapMode);
            Assert.True(clone.GammaCorrection);
        }

        [Fact]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentException>(() => new LinearGradientBrush(new PointF(1, 1), new PointF(1, 1), Color.Black, Color.White));
            Assert.Throws<ArgumentException>(() => new LinearGradientBrush(new PointF(0, 0), new PointF(float.NaN, 1), Color.Black, Color.White));
            Assert.Equal("rect", Assert.Throws<ArgumentException>(() => new LinearGradientBrush(new RectangleF(0, 0, 0, 5), Color.Black, Color.White, 0f)).ParamName);
            Assert.Equal("linearGradientMode", Assert.Throws<InvalidEnumArgumentException>(() => new LinearGradientBrush(new RectangleF(0, 0, 5, 5), Color.Black, Color.White, (LinearGradientMode)4)).ParamName);
        }

        [Fact]
        public void GradientText_TakesTheColorAtEachCharacter()
        {
            var brush = new LinearGradientBrush(new PointF(0, 0), new PointF(4, 0), Color.Black, Color.White);

            using var bitmap = TestImage.Draw(4, 1, g => g.DrawString("abcd", new Font("Arial", 10), brush, 0, 0));

            Assert.Equal(["abcd"], TestImage.SaveToLines(bitmap));
            Assert.True(bitmap.GetPixel(0, 0).R < bitmap.GetPixel(3, 0).R);
        }
    }
}
