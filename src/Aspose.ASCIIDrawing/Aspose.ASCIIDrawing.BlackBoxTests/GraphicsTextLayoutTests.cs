using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsTextLayoutTests
    {
        private static readonly Font Font = new("Arial", 10);
        private static readonly SolidBrush BlackBrush = new(Color.Black);
        private static readonly Graphics G = Graphics.FromImage(new Bitmap(1, 1));

        [Theory]
        [InlineData("abc", 3, 1)]
        [InlineData("ab\ncde", 3, 2)]
        [InlineData("a\tb\r\n", 2, 2)]
        [InlineData("  ab", 4, 1)]
        [InlineData("ab  ", 2, 1)]
        [InlineData("\n", 0, 2)]
        public void MeasureString_CountsCharactersAndLines(string text, float width, float height)
        {
            Assert.Equal(new SizeF(width, height), G.MeasureString(text, Font));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void MeasureString_NullOrEmpty_IsEmpty(string? text)
        {
            Assert.Equal(SizeF.Empty, G.MeasureString(text, Font, new SizeF(10, 10), null, out int fitted, out int lines));
            Assert.Equal(0, fitted);
            Assert.Equal(0, lines);
        }

        [Fact]
        public void MeasureString_MeasureTrailingSpaces_CountsThem()
        {
            using var format = new StringFormat(StringFormatFlags.MeasureTrailingSpaces);

            Assert.Equal(new SizeF(4, 1), G.MeasureString("ab  ", Font, 0, format));
        }

        [Fact]
        public void MeasureString_WrapsAtSpaces()
        {
            Assert.Equal(new SizeF(9, 2), G.MeasureString("the quick brown fox", Font, 10));
        }

        [Fact]
        public void MeasureString_WordWiderThanTheBox_IsBrokenInside()
        {
            Assert.Equal(new SizeF(4, 3), G.MeasureString("abcdefghij", Font, 4));
        }

        [Fact]
        public void MeasureString_FractionalWidth_HoldsTheCellsWhoseCentersFit()
        {
            Assert.Equal(new SizeF(4, 3), G.MeasureString("abcdefghij", Font, new SizeF(3.5f, 0)));
        }

        [Fact]
        public void MeasureString_NoWrap_TrimsToTheWidth()
        {
            using var noWrap = new StringFormat(StringFormatFlags.NoWrap);
            using var noTrimming = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.None };

            Assert.Equal(new SizeF(4, 1), G.MeasureString("abcdefghij", Font, 4, noWrap));
            Assert.Equal(new SizeF(10, 1), G.MeasureString("abcdefghij", Font, 4, noTrimming));
        }

        [Fact]
        public void MeasureString_HeightLimit_ReportsWhatFits()
        {
            var size = G.MeasureString("a\nbb\nccc", Font, new SizeF(5, 2), null, out int fitted, out int lines);

            Assert.Equal(new SizeF(2, 2), size);
            Assert.Equal(2, lines);
            Assert.Equal(4, fitted);
        }

        [Fact]
        public void MeasureString_EverythingFits_ReportsTheWholeText()
        {
            G.MeasureString("one two\nthree", Font, new SizeF(20, 5), null, out int fitted, out int lines);

            Assert.Equal(13, fitted);
            Assert.Equal(2, lines);
        }

        [Fact]
        public void MeasureString_NoClip_KeepsLinesBeyondTheHeight()
        {
            using var format = new StringFormat(StringFormatFlags.NoClip);

            Assert.Equal(new SizeF(1, 3), G.MeasureString("a\nb\nc", Font, new SizeF(5, 2), format));
        }

        [Fact]
        public void MeasureString_OriginAndWidthOverloads_MatchLayoutArea()
        {
            const string text = "the quick brown fox";

            Assert.Equal(G.MeasureString(text, Font), G.MeasureString(text, Font, new PointF(7, 3), null));
            Assert.Equal(G.MeasureString(text, Font, new SizeF(10, 0)), G.MeasureString(text, Font, 10, null));
        }

        [Fact]
        public void MeasureString_IgnoresTheWorldTransform()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.ScaleTransform(3, 2);

            Assert.Equal(new SizeF(9, 2), graphics.MeasureString("the quick brown fox", Font, 10));
        }

        [Fact]
        public void MeasureString_MatchesTheDrawnText()
        {
            const string text = "Lorem ipsum dolor sit amet,\nconsectetur adipiscing elit.";
            var size = G.MeasureString(text, Font, 12);

            using var bitmap = TestImage.Draw(20, 10, g => g.DrawString(text, Font, BlackBrush, new RectangleF(0, 0, 12, 0)));

            var lines = TestImage.SaveToLines(bitmap).Select(l => l.TrimEnd()).Where(l => l.Length > 0).ToList();
            Assert.Equal(size.Height, lines.Count);
            Assert.Equal(size.Width, lines.Max(l => l.Length));
        }

        [Fact]
        public void MeasureString_NullFont_Throws()
        {
            Assert.Equal("font", Assert.Throws<ArgumentNullException>(() => G.MeasureString("a", null!)).ParamName);
        }

        [Fact]
        public void DrawString_Rectangle_WrapsInsideIt()
        {
            using var bitmap = Draw(8, 4, "hello world", new RectangleF(1, 1, 5, 3));

            Assert.Equal(["        ", " hello  ", " world  ", "        "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(StringAlignment.Near, "ab     ")]
        [InlineData(StringAlignment.Center, "  ab   ")]
        [InlineData(StringAlignment.Far, "     ab")]
        public void DrawString_Rectangle_AlignsLines(StringAlignment alignment, string expected)
        {
            using var format = new StringFormat { Alignment = alignment };

            using var bitmap = Draw(7, 1, "ab", new RectangleF(0, 0, 7, 1), format);

            Assert.Equal([expected], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(StringAlignment.Near, 0)]
        [InlineData(StringAlignment.Center, 2)]
        [InlineData(StringAlignment.Far, 4)]
        public void DrawString_Rectangle_AlignsTheBlockOfLines(StringAlignment alignment, int row)
        {
            using var format = new StringFormat { LineAlignment = alignment };

            using var bitmap = Draw(1, 5, "a", new RectangleF(0, 0, 1, 5), format);

            var lines = TestImage.SaveToLines(bitmap);
            Assert.Equal("a", lines[row]);
            Assert.Equal(4, lines.Count(l => l == " "));
        }

        [Fact]
        public void DrawString_Rectangle_CentersEachLine()
        {
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            using var bitmap = Draw(9, 5, "one\nthree", new RectangleF(1, 0, 7, 5), format);

            // Two lines in five rows leave three spare rows: one above, two below.
            Assert.Equal(["         ", "   one   ", "  three  ", "         ", "         "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Rectangle_AlignmentIgnoresTrailingSpaces()
        {
            using var format = new StringFormat { Alignment = StringAlignment.Far };

            using var bitmap = Draw(5, 1, "ab  ", new RectangleF(0, 0, 5, 1), format);

            Assert.Equal(["   ab"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_RightToLeft_SwapsNearAndFar()
        {
            using var format = new StringFormat(StringFormatFlags.DirectionRightToLeft);

            using var bitmap = Draw(5, 1, "ab", new RectangleF(0, 0, 5, 1), format);

            Assert.Equal(["   ab"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Rectangle_CutsOffTextOutsideIt()
        {
            using var noWrap = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.None };

            using var bitmap = TestImage.Draw(8, 4, g =>
            {
                g.DrawString("abcdefgh", Font, BlackBrush, new RectangleF(1, 0, 3, 1), noWrap);
                g.DrawString("a\nb\nc", Font, BlackBrush, new RectangleF(0, 1, 1, 2));
            });

            Assert.Equal([" abc    ", "a       ", "b       ", "        "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_NoClip_DrawsOutsideTheRectangle()
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap | StringFormatFlags.NoClip) { Trimming = StringTrimming.None };

            using var bitmap = TestImage.Draw(8, 4, g =>
            {
                g.DrawString("abcdefgh", Font, BlackBrush, new RectangleF(1, 0, 3, 1), format);
                g.DrawString("a\nb\nc", Font, BlackBrush, new RectangleF(0, 1, 1, 2), format);
            });

            Assert.Equal([" abcdefg", "a       ", "b       ", "c       "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(0, 0, 5, 3)]
        [InlineData(0.3f, 0.7f, 3, 2)]
        [InlineData(1.5f, 0.5f, 2.2f, 2.6f)]
        [InlineData(-2, -1, 4, 3)]
        public void DrawString_Rectangle_FillsThePixelsFillRectangleWould(float x, float y, float width, float height)
        {
            var rect = new RectangleF(x, y, width, height);
            using var format = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.None };
            const string text = "xxxxxxxxxx\nxxxxxxxxxx\nxxxxxxxxxx\nxxxxxxxxxx";

            using var expected = TestImage.Draw(8, 6, g => g.FillRectangle(BlackBrush, rect));
            using var actual = Draw(8, 6, text, rect, format);

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void DrawString_RectangleHoldingNoPixel_DrawsNothingUnlessUnclipped()
        {
            var rect = new RectangleF(0.2f, 0, 0.5f, 1);
            using var noClip = new StringFormat(StringFormatFlags.NoClip);

            using var clipped = Draw(3, 1, "ab", rect);
            using var unclipped = Draw(3, 1, "ab", rect, noClip);

            TestImage.AssertNothingPainted(clipped);
            Assert.Equal(["ab "], TestImage.SaveToLines(unclipped));
        }

        [Fact]
        public void DrawString_ZeroSizeRectangle_DrawsLikeAPoint()
        {
            using var expected = TestImage.Draw(10, 3, g => g.DrawString("abc def\ngh", Font, BlackBrush, 1.4f, 0.6f));
            using var actual = Draw(10, 3, "abc def\ngh", new RectangleF(1.4f, 0.6f, 0, 0));

            Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
        }

        [Fact]
        public void DrawString_ZeroWidth_WrapsNothingButLimitsHeight()
        {
            using var bitmap = Draw(12, 3, "abc def ghi\nx", new RectangleF(0, 0, 0, 1));

            Assert.Equal(["abc def ghi ", "            ", "            "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(StringAlignment.Near, "     abc ")]
        [InlineData(StringAlignment.Center, "    abc  ")]
        [InlineData(StringAlignment.Far, "   abc   ")]
        public void DrawString_Point_AlignsAroundIt(StringAlignment alignment, string expected)
        {
            using var format = new StringFormat { Alignment = alignment };

            using var bitmap = TestImage.Draw(9, 1, g => g.DrawString("abc", Font, BlackBrush, 5, 0, format));

            Assert.Equal([expected], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Point_CentersEachLineAndTheBlock()
        {
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            using var bitmap = TestImage.Draw(7, 5, g => g.DrawString("abc\nd\nefghi", Font, BlackBrush, new PointF(3, 2), format));

            Assert.Equal(["       ", "  abc  ", "   d   ", " efghi ", "       "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Point_FarLineAlignmentEndsAtThePoint()
        {
            using var format = new StringFormat { LineAlignment = StringAlignment.Far };

            using var bitmap = TestImage.Draw(2, 4, g => g.DrawString("a\nb", Font, BlackBrush, 0, 2, format));

            Assert.Equal(["  ", "a ", "b ", "  "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Point_DoesNotWrapOrClip()
        {
            using var bitmap = TestImage.Draw(12, 1, g => g.DrawString("abc def ghi", Font, BlackBrush, 0, 0, new StringFormat()));

            Assert.Equal(["abc def ghi "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_EllipsisCharacter_TrimsTheLastLineShown()
        {
            using var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };

            using var bitmap = Draw(9, 1, "one two three four", new RectangleF(0, 0, 9, 1), format);

            Assert.Equal(["one tw..."], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_EllipsisWord_TrimsAtAWord()
        {
            using var format = new StringFormat { Trimming = StringTrimming.EllipsisWord };

            using var bitmap = Draw(9, 1, "one two three four", new RectangleF(0, 0, 9, 1), format);

            Assert.Equal(["one...   "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_EllipsisOnLastLine_AppendsWhenThereIsRoom()
        {
            using var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };

            using var bitmap = Draw(9, 2, "one\ntwo\nthree", new RectangleF(0, 0, 9, 2), format);

            Assert.Equal(["one      ", "two...   "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(StringTrimming.Character, "Hello wonder")]
        [InlineData(StringTrimming.Word, "Hello       ")]
        [InlineData(StringTrimming.EllipsisCharacter, "Hello won...")]
        [InlineData(StringTrimming.EllipsisWord, "Hello...    ")]
        [InlineData(StringTrimming.None, "Hello wonder")]
        public void DrawString_NoWrap_TrimsWideLines(StringTrimming trimming, string expected)
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap) { Trimming = trimming };

            using var bitmap = Draw(12, 1, "Hello wonderful world", new RectangleF(0, 0, 12, 1), format);

            Assert.Equal([expected], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_EllipsisPath_KeepsTheFileName()
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisPath };

            using var bitmap = Draw(14, 1, @"C:\dir\sub\file.txt", new RectangleF(0, 0, 14, 1), format);

            Assert.Equal([@"C:...\file.txt"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_EllipsisInTinyRectangle_IsCut()
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter };

            using var bitmap = Draw(2, 1, "abcdef", new RectangleF(0, 0, 2, 1), format);

            Assert.Equal([".."], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Rectangle_IsMappedThroughTheTransform()
        {
            using var bitmap = TestImage.Draw(8, 3, g =>
            {
                g.TranslateTransform(1, 1);
                g.ScaleTransform(2, 1);
                g.DrawString("abc def", Font, BlackBrush, new RectangleF(0, 0, 3, 2));
            });

            Assert.Equal(["        ", " abc    ", " def    "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_Rectangle_RespectsTheClip()
        {
            using var bitmap = TestImage.Draw(6, 1, g =>
            {
                g.SetClip(new Rectangle(2, 0, 2, 1));
                g.DrawString("abcdef", Font, BlackBrush, new RectangleF(0, 0, 6, 1));
            });

            Assert.Equal(["  cd  "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawString_FormatOverloads_DrawLikeEachOther()
        {
            using var format = new StringFormat { Alignment = StringAlignment.Far };

            using var expected = TestImage.Draw(6, 1, g => g.DrawString("ab", Font, BlackBrush, 4, 0, format));
            using var actual = TestImage.Draw(6, 1, g => g.DrawString("ab", Font, BlackBrush, new PointF(4, 0), format));
            using var withoutFormat = TestImage.Draw(6, 1, g => g.DrawString("ab", Font, BlackBrush, new RectangleF(0, 0, 6, 1)));

            Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
            Assert.Equal(["ab    "], TestImage.SaveToLines(withoutFormat));
        }

        [Fact]
        public void DrawString_NullArguments_Throw()
        {
            using var bitmap = new Bitmap(2, 2);
            using var graphics = Graphics.FromImage(bitmap);
            var rect = new RectangleF(0, 0, 2, 2);

            Assert.Equal("font", Assert.Throws<ArgumentNullException>(() => graphics.DrawString("a", null!, BlackBrush, rect)).ParamName);
            Assert.Equal("brush", Assert.Throws<ArgumentNullException>(() => graphics.DrawString("a", Font, null!, rect, null)).ParamName);
            Assert.Equal("font", Assert.Throws<ArgumentNullException>(() => graphics.DrawString("a", null!, BlackBrush, 0, 0, null)).ParamName);
        }

        private static Bitmap Draw(int width, int height, string text, RectangleF rect, StringFormat? format = null)
        {
            return TestImage.Draw(width, height, g => g.DrawString(text, Font, BlackBrush, rect, format));
        }
    }
}
