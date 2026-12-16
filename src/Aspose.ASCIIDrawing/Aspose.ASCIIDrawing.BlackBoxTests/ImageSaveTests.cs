using System.Drawing;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class ImageSaveTests
    {
        [Fact]
        public void Save_WritesOneLinePerRowAndOneCharacterPerPixel()
        {
            using var bitmap = new Bitmap(3, 2);
            bitmap.SetPixel(0, 0, Color.Black);
            bitmap.SetPixel(2, 1, Color.Black);

            string text = TestImage.SaveToString(bitmap);

            Assert.Equal("@  " + Environment.NewLine + "  @" + Environment.NewLine, text);
        }

        [Fact]
        public void Save_NewBitmap_WritesSpaces()
        {
            using var bitmap = new Bitmap(4, 2);

            Assert.Equal(["    ", "    "], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(255, ' ')]
        [InlineData(227, '.')]
        [InlineData(198, ':')]
        [InlineData(170, '-')]
        [InlineData(142, '=')]
        [InlineData(113, '+')]
        [InlineData(85, '*')]
        [InlineData(57, '#')]
        [InlineData(28, '%')]
        [InlineData(0, '@')]
        public void Save_OpaqueGray_MapsDarknessToCharacterRamp(int gray, char expected)
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.FromArgb(255, gray, gray, gray));

            Assert.Equal([expected.ToString()], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(0, ' ')]
        [InlineData(128, '+')]
        [InlineData(255, '@')]
        public void Save_TranslucentBlack_IsLighterThanOpaqueBlack(int alpha, char expected)
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.FromArgb(alpha, 0, 0, 0));

            Assert.Equal([expected.ToString()], TestImage.SaveToLines(bitmap));
        }

        [Theory]
        [InlineData(255, 0, 0, '*')]
        [InlineData(0, 255, 0, '=')]
        [InlineData(0, 0, 255, '%')]
        public void Save_Color_UsesPerceivedLuminance(int r, int g, int b, char expected)
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.FromArgb(255, r, g, b));

            Assert.Equal([expected.ToString()], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Save_PixelsHoldingText_AreWrittenAsTheText()
        {
            using var bitmap = TestImage.Draw(5, 2, g =>
            {
                g.FillRectangle(new SolidBrush(Color.Black), 0, 1, 5, 1);
                g.DrawString("Hi", new Font("Arial", 10), new SolidBrush(Color.Black), 1, 0);
            });

            Assert.Equal([" Hi  ", "@@@@@"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Save_NonAsciiText_RoundTripsThroughTheFile()
        {
            using var bitmap = TestImage.Draw(3, 1, g =>
                g.DrawString("é→ж", new Font("Arial", 10), new SolidBrush(Color.Black), 0, 0));

            Assert.Equal(["é→ж"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void ToString_MatchesSavedFile()
        {
            using var bitmap = TestImage.Draw(4, 2, g =>
            {
                g.FillRectangle(new SolidBrush(Color.Black), 0, 1, 4, 1);
                g.DrawString("é", new Font("Arial", 10), new SolidBrush(Color.Black), 1, 0);
            });

            Assert.Equal(" é  " + Environment.NewLine + "@@@@" + Environment.NewLine, bitmap.ToString());
            Assert.Equal(TestImage.SaveToString(bitmap), bitmap.ToString());
        }

        [Fact]
        public void SaveToStream_WritesUtf8TextWithoutByteOrderMark()
        {
            using var bitmap = TestImage.Draw(2, 1, g =>
                g.DrawString("é@", new Font("Arial", 10), new SolidBrush(Color.Black), 0, 0));
            using var stream = new MemoryStream();

            bitmap.Save(stream);

            Assert.Equal(System.Text.Encoding.UTF8.GetBytes("é@" + Environment.NewLine), stream.ToArray());
        }

        [Fact]
        public void SaveToStream_WritesAtCurrentPositionAndLeavesStreamOpen()
        {
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetPixel(0, 0, Color.Black);
            using var stream = new MemoryStream();
            stream.WriteByte((byte)'>');

            bitmap.Save(stream);
            stream.WriteByte((byte)'<');

            Assert.Equal(System.Text.Encoding.UTF8.GetBytes(">@" + Environment.NewLine + "<"), stream.ToArray());
        }

        [Fact]
        public void SaveToStream_NullStream_Throws()
        {
            using var bitmap = new Bitmap(1, 1);

            Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => bitmap.Save((Stream)null!)).ParamName);
        }

        [Fact]
        public void Save_ExistingFile_IsOverwritten()
        {
            string path = Path.Combine(Path.GetTempPath(), $"Aspose.ASCIIDrawing.{Guid.NewGuid():N}.txt");
            try
            {
                File.WriteAllText(path, "previous content that is longer than the image");
                using var bitmap = new Bitmap(1, 1);
                bitmap.SetPixel(0, 0, Color.Black);

                bitmap.Save(path);

                Assert.Equal("@" + Environment.NewLine, File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
