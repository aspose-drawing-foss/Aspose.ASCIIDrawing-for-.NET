using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class PenStyleTests
    {
        private static readonly Pen BlackPen = new(Color.Black);

        [Fact]
        public void Pen_HasPlainDefaults()
        {
            using var pen = new Pen(Color.Black);

            Assert.Equal(DashStyle.Solid, pen.DashStyle);
            Assert.Empty(pen.DashPattern);
            Assert.Equal(0f, pen.DashOffset);
            Assert.Equal(DashCap.Flat, pen.DashCap);
            Assert.Equal(LineCap.Flat, pen.StartCap);
            Assert.Equal(LineCap.Flat, pen.EndCap);
            Assert.Equal(LineJoin.Miter, pen.LineJoin);
            Assert.Equal(10f, pen.MiterLimit);
        }

        [Theory]
        [InlineData(DashStyle.Dash, new float[] { 3, 1 })]
        [InlineData(DashStyle.Dot, new float[] { 1, 1 })]
        [InlineData(DashStyle.DashDot, new float[] { 3, 1, 1, 1 })]
        [InlineData(DashStyle.DashDotDot, new float[] { 3, 1, 1, 1, 1, 1 })]
        public void DashPattern_DescribesTheStyle(DashStyle style, float[] pattern)
        {
            using var pen = new Pen(Color.Black) { DashStyle = style };

            Assert.Equal(pattern, pen.DashPattern);
        }

        [Fact]
        public void DashPattern_SettingItMakesTheStyleCustom()
        {
            using var pen = new Pen(Color.Black);
            var pattern = new float[] { 2, 3 };

            pen.DashPattern = pattern;
            pattern[0] = 9;

            Assert.Equal(DashStyle.Custom, pen.DashStyle);
            Assert.Equal(new float[] { 2, 3 }, pen.DashPattern);
        }

        [Fact]
        public void DashPattern_InvalidValues_Throw()
        {
            using var pen = new Pen(Color.Black);

            Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => pen.DashPattern = null!).ParamName);
            Assert.Throws<ArgumentException>(() => pen.DashPattern = Array.Empty<float>());
            Assert.Throws<ArgumentException>(() => pen.DashPattern = new float[] { 1, 0 });
            Assert.Throws<ArgumentException>(() => pen.DashPattern = new float[] { 1, float.NaN });
            Assert.Equal(DashStyle.Solid, pen.DashStyle);
        }

        [Fact]
        public void InvalidEnumValues_Throw()
        {
            using var pen = new Pen(Color.Black);

            Assert.Throws<InvalidEnumArgumentException>(() => pen.DashStyle = (DashStyle)6);
            Assert.Throws<InvalidEnumArgumentException>(() => pen.DashCap = (DashCap)1);
            Assert.Throws<InvalidEnumArgumentException>(() => pen.StartCap = (LineCap)4);
            Assert.Throws<InvalidEnumArgumentException>(() => pen.EndCap = (LineCap)0x15);
            Assert.Throws<InvalidEnumArgumentException>(() => pen.LineJoin = (LineJoin)4);
            Assert.Equal("dashCap", Assert.Throws<InvalidEnumArgumentException>(() => pen.SetLineCap(LineCap.Round, LineCap.Round, (DashCap)1)).ParamName);
        }

        [Fact]
        public void MiterLimit_BelowOne_CountsAsOne()
        {
            using var pen = new Pen(Color.Black) { MiterLimit = 0.25f };

            Assert.Equal(1f, pen.MiterLimit);
        }

        [Fact]
        public void SetLineCap_SetsAllThree()
        {
            using var pen = new Pen(Color.Black);

            pen.SetLineCap(LineCap.Round, LineCap.ArrowAnchor, DashCap.Triangle);

            Assert.Equal(LineCap.Round, pen.StartCap);
            Assert.Equal(LineCap.ArrowAnchor, pen.EndCap);
            Assert.Equal(DashCap.Triangle, pen.DashCap);
        }

        [Fact]
        public void Clone_CopiesTheStyle()
        {
            using var pen = new Pen(Color.Red, 3)
            {
                DashPattern = new float[] { 2, 1 },
                DashOffset = 1.5f,
                DashCap = DashCap.Round,
                StartCap = LineCap.Square,
                EndCap = LineCap.DiamondAnchor,
                LineJoin = LineJoin.Bevel,
                MiterLimit = 4,
            };

            using var clone = (Pen)pen.Clone();

            Assert.Equal(DashStyle.Custom, clone.DashStyle);
            Assert.Equal(new float[] { 2, 1 }, clone.DashPattern);
            Assert.Equal(1.5f, clone.DashOffset);
            Assert.Equal(DashCap.Round, clone.DashCap);
            Assert.Equal(LineCap.Square, clone.StartCap);
            Assert.Equal(LineCap.DiamondAnchor, clone.EndCap);
            Assert.Equal(LineJoin.Bevel, clone.LineJoin);
            Assert.Equal(4f, clone.MiterLimit);
        }

        [Fact]
        public void SharedPens_StylesCannotBeChanged()
        {
            Assert.Throws<ArgumentException>(() => Pens.Black.DashStyle = DashStyle.Dash);
            Assert.Throws<ArgumentException>(() => Pens.Black.DashPattern = new float[] { 1, 1 });
            Assert.Throws<ArgumentException>(() => Pens.Black.DashOffset = 1);
            Assert.Throws<ArgumentException>(() => Pens.Black.DashCap = DashCap.Round);
            Assert.Throws<ArgumentException>(() => Pens.Black.StartCap = LineCap.Round);
            Assert.Throws<ArgumentException>(() => Pens.Black.EndCap = LineCap.Round);
            Assert.Throws<ArgumentException>(() => Pens.Black.LineJoin = LineJoin.Round);
            Assert.Throws<ArgumentException>(() => Pens.Black.MiterLimit = 2);
            Assert.Throws<ArgumentException>(() => Pens.Black.SetLineCap(LineCap.Round, LineCap.Round, DashCap.Round));
            Assert.Equal(DashStyle.Solid, Pens.Black.DashStyle);
        }

        [Theory]
        [InlineData(DashStyle.Dash, "###.###.###.")]
        [InlineData(DashStyle.Dot, "#.#.#.#.#.#.")]
        [InlineData(DashStyle.DashDot, "###.#.###.#.")]
        [InlineData(DashStyle.DashDotDot, "###.#.#.###.")]
        [InlineData(DashStyle.Solid, "############")]
        public void DashStyle_ThinLine_KeepsThePixelsInDashes(DashStyle style, string expected)
        {
            var pen = new Pen(Color.Black) { DashStyle = style };

            using var bitmap = TestImage.Draw(12, 1, g => g.DrawLine(pen, 0, 0, 11, 0));

            TestImage.AssertMask(bitmap, expected);
        }

        [Fact]
        public void DashOffset_ShiftsThePattern()
        {
            var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dash, DashOffset = 1 };

            using var bitmap = TestImage.Draw(12, 1, g => g.DrawLine(pen, 0, 0, 11, 0));

            TestImage.AssertMask(bitmap, "##.###.###.#");
        }

        [Fact]
        public void CustomPattern_OddLength_AlternatesAcrossRepeats()
        {
            var pen = new Pen(Color.Black) { DashPattern = new float[] { 2, 1, 1 } };

            using var bitmap = TestImage.Draw(16, 1, g => g.DrawLine(pen, 0, 0, 15, 0));

            TestImage.AssertMask(bitmap, "##.#..#.##.#..#.");
        }

        [Fact]
        public void Dashes_ContinueAroundCorners()
        {
            var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dot };

            using var bitmap = TestImage.Draw(8, 4, g => g.DrawRectangle(pen, 0, 0, 7, 3));

            TestImage.AssertMask(bitmap,
                "#.#.#.#.",
                ".......#",
                "#.......",
                ".#.#.#.#");
        }

        [Fact]
        public void Dashes_ThickLine_ScaleWithTheWidth()
        {
            var pen = new Pen(Color.Black, 3) { DashStyle = DashStyle.Dash };

            using var bitmap = TestImage.Draw(24, 5, g => g.DrawLine(pen, 0, 2, 23, 2));

            TestImage.AssertMask(bitmap,
                "........................",
                "#########...#########...",
                "#########...#########...",
                "#########...#########...",
                "........................");
        }

        [Fact]
        public void Dashes_FollowCurves()
        {
            var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dash };

            using var solid = TestImage.Draw(21, 13, g => g.DrawEllipse(BlackPen, 0, 0, 20, 12));
            using var dashed = TestImage.Draw(21, 13, g => g.DrawEllipse(pen, 0, 0, 20, 12));

            int solidCount = TestImage.Mask(solid).Count(c => c == '#');
            int dashedCount = TestImage.Mask(dashed).Count(c => c == '#');
            Assert.InRange(dashedCount, solidCount * 6 / 10, solidCount * 9 / 10);
        }

        [Theory]
        [InlineData(DashCap.Round)]
        [InlineData(DashCap.Triangle)]
        public void DashCap_ReachesIntoTheGaps(DashCap cap)
        {
            var flat = new Pen(Color.Black, 5) { DashPattern = new float[] { 2, 2 } };
            var capped = (Pen)flat.Clone();
            capped.DashCap = cap;

            using var flatBitmap = TestImage.Draw(40, 7, g => g.DrawLine(flat, 0, 3, 39, 3));
            using var cappedBitmap = TestImage.Draw(40, 7, g => g.DrawLine(capped, 0, 3, 39, 3));

            // Dashes cover [0, 10), [20, 30), ...: the caps reach into the gap next to them, the middle of the gap stays open.
            Assert.Equal(0, flatBitmap.GetPixel(11, 3).A);
            Assert.NotEqual(0, cappedBitmap.GetPixel(11, 3).A);
            Assert.Equal(0, cappedBitmap.GetPixel(12, 1).A);
            Assert.Equal(0, cappedBitmap.GetPixel(15, 3).A);
            Assert.True(TestImage.Mask(cappedBitmap).Count(c => c == '#') > TestImage.Mask(flatBitmap).Count(c => c == '#'));
        }

        [Fact]
        public void SquareCap_ExtendsTheLineByHalfItsWidth()
        {
            var pen = new Pen(Color.Black, 3);
            pen.SetLineCap(LineCap.Square, LineCap.Square, DashCap.Flat);

            using var expected = TestImage.Draw(10, 5, g => g.DrawLine(new Pen(Color.Black, 3), 0.5f, 2, 7.5f, 2));
            using var actual = TestImage.Draw(10, 5, g => g.DrawLine(pen, 2, 2, 6, 2));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void RoundCap_AddsAHalfDisk()
        {
            var pen = new Pen(Color.Black, 5) { StartCap = LineCap.Round };

            using var bitmap = TestImage.Draw(10, 7, g => g.DrawLine(pen, 3, 3, 7, 3));

            Assert.NotEqual(0, bitmap.GetPixel(1, 3).A);
            Assert.NotEqual(0, bitmap.GetPixel(1, 2).A);
            Assert.Equal(0, bitmap.GetPixel(1, 1).A);
            Assert.Equal(0, bitmap.GetPixel(0, 3).A);
            Assert.Equal(0, bitmap.GetPixel(8, 3).A);
        }

        [Fact]
        public void TriangleCap_AddsAPoint()
        {
            var pen = new Pen(Color.Black, 5) { EndCap = LineCap.Triangle };

            using var bitmap = TestImage.Draw(11, 7, g => g.DrawLine(pen, 2, 3, 6, 3));

            TestImage.AssertMask(bitmap,
                "...........",
                "..#####....",
                "..######...",
                "..#######..",
                "..######...",
                "..#####....",
                "...........");
        }

        [Theory]
        [InlineData(LineCap.Square)]
        [InlineData(LineCap.Round)]
        [InlineData(LineCap.Triangle)]
        public void ExtendingCaps_DoNotShowOnThinLines(LineCap cap)
        {
            var pen = new Pen(Color.Black);
            pen.SetLineCap(cap, cap, DashCap.Flat);

            using var expected = TestImage.Draw(8, 3, g => g.DrawLine(BlackPen, 1, 1, 6, 1));
            using var actual = TestImage.Draw(8, 3, g => g.DrawLine(pen, 1, 1, 6, 1));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ArrowAnchor_DrawsAnArrowHead()
        {
            var pen = new Pen(Color.Black) { EndCap = LineCap.ArrowAnchor };

            using var bitmap = TestImage.Draw(7, 5, g => g.DrawLine(pen, 0, 2, 6, 2));

            TestImage.AssertMask(bitmap,
                ".......",
                "....#..",
                "#######",
                "....#..",
                ".......");
        }

        [Fact]
        public void ArrowAnchor_PointsAlongTheLine()
        {
            var pen = new Pen(Color.Black) { StartCap = LineCap.ArrowAnchor };

            using var bitmap = TestImage.Draw(5, 7, g => g.DrawLine(pen, 2, 0, 2, 6));

            TestImage.AssertMask(bitmap,
                "..#..",
                "..#..",
                ".###.",
                "..#..",
                "..#..",
                "..#..",
                "..#..");
        }

        [Theory]
        [InlineData(LineCap.SquareAnchor, "###", "###", "###")]
        [InlineData(LineCap.RoundAnchor, ".#.", "###", ".#.")]
        [InlineData(LineCap.DiamondAnchor, ".#.", "###", ".#.")]
        public void Anchors_AreCenteredOnTheEnd(LineCap cap, string row0, string row1, string row2)
        {
            var pen = new Pen(Color.Black) { StartCap = cap };

            using var bitmap = TestImage.Draw(3, 3, g => g.DrawLine(pen, 1, 1, 1, 1.0001f));

            TestImage.AssertMask(bitmap, row0, row1, row2);
        }

        [Fact]
        public void Anchors_GrowWithThePen()
        {
            var pen = new Pen(Color.Black, 2) { EndCap = LineCap.SquareAnchor };

            using var bitmap = TestImage.Draw(9, 7, g => g.DrawLine(pen, 0, 3, 4, 3));

            Assert.NotEqual(0, bitmap.GetPixel(6, 1).A);
            Assert.NotEqual(0, bitmap.GetPixel(6, 5).A);
            Assert.Equal(0, bitmap.GetPixel(7, 3).A);
        }

        [Fact]
        public void ClosedFigures_HaveNoCaps()
        {
            var pen = new Pen(Color.Black, 3);
            pen.SetLineCap(LineCap.ArrowAnchor, LineCap.Round, DashCap.Flat);

            using var expected = TestImage.Draw(12, 10, g => g.DrawRectangle(new Pen(Color.Black, 3), 2, 2, 7, 5));
            using var actual = TestImage.Draw(12, 10, g => g.DrawRectangle(pen, 2, 2, 7, 5));

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Theory]
        [InlineData(LineJoin.Miter, true, true)]
        [InlineData(LineJoin.Bevel, false, true)]
        [InlineData(LineJoin.Round, false, true)]
        [InlineData(LineJoin.MiterClipped, true, true)]
        public void LineJoin_ShapesTheOutsideOfCorners(LineJoin join, bool cornerTip, bool nearCorner)
        {
            var pen = new Pen(Color.Black, 5) { LineJoin = join };

            using var bitmap = TestImage.Draw(15, 15, g => g.DrawLines(pen, new[] { new Point(2, 2), new Point(10, 2), new Point(10, 12) }));

            Assert.Equal(cornerTip, bitmap.GetPixel(12, 0).A != 0);
            Assert.Equal(nearCorner, bitmap.GetPixel(11, 1).A != 0);
        }

        [Fact]
        public void MiterClipped_CutsSharpCornersAtTheLimit()
        {
            using var path = new GraphicsPath();
            path.AddLines(new[] { new PointF(2, 3), new PointF(25, 5), new PointF(2, 7) });

            var clipped = new Pen(Color.Black, 3) { LineJoin = LineJoin.MiterClipped, MiterLimit = 4 };
            var beveled = new Pen(Color.Black, 3) { MiterLimit = 4 };
            var mitered = new Pen(Color.Black, 3) { MiterLimit = 30 };

            using var clippedBitmap = TestImage.Draw(45, 11, g => g.DrawPath(clipped, path));
            using var beveledBitmap = TestImage.Draw(45, 11, g => g.DrawPath(beveled, path));
            using var miteredBitmap = TestImage.Draw(45, 11, g => g.DrawPath(mitered, path));

            Assert.NotEqual(0, clippedBitmap.GetPixel(31, 5).A);
            Assert.Equal(0, clippedBitmap.GetPixel(32, 5).A);
            Assert.Equal(0, beveledBitmap.GetPixel(27, 5).A);
            Assert.NotEqual(0, miteredBitmap.GetPixel(40, 5).A);
        }

        [Fact]
        public void StyledPens_WorkWithEveryOutlineMethod()
        {
            var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dot };

            using var bitmap = TestImage.Draw(30, 30, g =>
            {
                g.DrawLine(pen, 0, 0, 29, 0);
                g.DrawLines(pen, new[] { new Point(0, 2), new Point(29, 2) });
                g.DrawRectangle(pen, 0, 4, 29, 3);
                g.DrawEllipse(pen, 0, 9, 29, 6);
                g.DrawPolygon(pen, new[] { new Point(0, 17), new Point(29, 17), new Point(15, 20) });
                g.DrawArc(pen, 0, 21, 29, 8, 0, 180);
                g.DrawBezier(pen, 0, 29, 10, 25, 20, 25, 29, 29);
            });

            // Every row that holds a line is dotted: no two neighbours along the top line are both painted.
            var top = TestImage.Mask(bitmap).Split('\n')[0];
            Assert.DoesNotContain("##", top);
            Assert.Contains("#.#", top);
        }

        [Fact]
        public void StyledPens_FollowTheWorldTransform()
        {
            var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dash };

            using var expected = TestImage.Draw(30, 3, g => g.DrawLine(pen, 2, 1, 25, 1));
            using var actual = TestImage.Draw(30, 3, g =>
            {
                g.TranslateTransform(2, 1);
                g.DrawLine(pen, 0, 0, 23, 0);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }
    }
}
