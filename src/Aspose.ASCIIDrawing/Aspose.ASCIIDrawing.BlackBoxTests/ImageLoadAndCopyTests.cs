using System.Drawing;
using System.Text;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class ImageLoadAndCopyTests
    {
        private static readonly Font Font = new("Arial", 10);

        [Fact]
        public void FromFile_RoundTripsWhatSaveWrote()
        {
            using var original = DrawSample();
            string path = Path.Combine(Path.GetTempPath(), $"Aspose.ASCIIDrawing.{Guid.NewGuid():N}.txt");
            try
            {
                original.Save(path);

                using var loaded = Image.FromFile(path);

                Assert.IsType<Bitmap>(loaded);
                Assert.Equal(original.Size, loaded.Size);
                Assert.Equal(original.ToString(), loaded.ToString());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void FromStream_RoundTripsWhatSaveWrote()
        {
            using var original = DrawSample();
            using var stream = new MemoryStream();
            original.Save(stream);
            stream.Position = 0;

            using var loaded = Image.FromStream(stream, true, true);

            Assert.Equal(original.ToString(), loaded.ToString());
        }

        [Fact]
        public void Load_MapsCharactersToPixels()
        {
            using var bitmap = Load("a .\n%@\n");

            Assert.Equal(new Size(3, 2), bitmap.Size);
            Assert.Equal(Color.Black.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
            Assert.Equal(0, bitmap.GetPixel(1, 0).A);
            Assert.Equal(Color.FromArgb(227, 227, 227).ToArgb(), bitmap.GetPixel(2, 0).ToArgb());
            Assert.Equal(Color.FromArgb(28, 28, 28).ToArgb(), bitmap.GetPixel(0, 1).ToArgb());
            Assert.Equal(Color.Black.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
            Assert.Equal(["a .", "%@ "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Load_TextCharactersStayText()
        {
            using var bitmap = Load("é→ж");

            using var copy = TestImage.Draw(3, 1, g =>
            {
                g.FillRectangle(new SolidBrush(Color.White), 0, 0, 3, 1);
                g.DrawImage(bitmap, 0, 0);
            });

            Assert.Equal(["é→ж"], TestImage.SaveToLines(copy));
        }

        [Fact]
        public void Load_ShortLinesArePaddedWithTransparentPixels()
        {
            using var bitmap = Load("abc\r\nd\r\n");

            Assert.Equal(new Size(3, 2), bitmap.Size);
            Assert.Equal(0, bitmap.GetPixel(2, 1).A);
            Assert.Equal(["abc", "d  "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Load_LastLineBreakIsOptional()
        {
            using var withBreak = Load("ab\ncd\n");
            using var withoutBreak = Load("ab\ncd");
            using var blankLastRow = Load("ab\n\n");

            Assert.Equal(new Size(2, 2), withBreak.Size);
            Assert.Equal(new Size(2, 2), withoutBreak.Size);
            Assert.Equal(new Size(2, 2), blankLastRow.Size);
        }

        [Theory]
        [InlineData("")]
        [InlineData("\n")]
        [InlineData("\r\n\r\n")]
        public void Load_NoCharacters_Throws(string text)
        {
            Assert.Throws<ArgumentException>(() => Load(text));
        }

        [Fact]
        public void FromStream_ReadsFromThePositionAndLeavesTheStreamOpen()
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("skip\nab"));
            stream.Position = 5;

            using var bitmap = new Bitmap(stream);

            Assert.Equal(["ab"], TestImage.SaveToLines(bitmap));
            Assert.True(stream.CanRead);
        }

        [Fact]
        public void FromStream_ByteOrderMark_IsSkipped()
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("ab")).ToArray());

            using var bitmap = Image.FromStream(stream);

            Assert.Equal(new Size(2, 1), bitmap.Size);
        }

        [Fact]
        public void BitmapFromFile_LoadsLikeFromFile()
        {
            string path = Path.Combine(Path.GetTempPath(), $"Aspose.ASCIIDrawing.{Guid.NewGuid():N}.txt");
            try
            {
                File.WriteAllText(path, "x#\n");

                using var bitmap = new Bitmap(path);
                using var image = Image.FromFile(path, false);

                Assert.Equal(["x#"], TestImage.SaveToLines(bitmap));
                Assert.Equal(bitmap.ToString(), image.ToString());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void FromFile_MissingFile_Throws()
        {
            Assert.Throws<FileNotFoundException>(() => Image.FromFile(Path.Combine(Path.GetTempPath(), $"missing.{Guid.NewGuid():N}.txt")));
        }

        [Fact]
        public void Load_NullArguments_Throw()
        {
            Assert.Equal("filename", Assert.Throws<ArgumentNullException>(() => new Bitmap((string)null!)).ParamName);
            Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => new Bitmap((Stream)null!)).ParamName);
            Assert.Equal("original", Assert.Throws<ArgumentNullException>(() => new Bitmap((Image)null!)).ParamName);
            Assert.Equal("original", Assert.Throws<ArgumentNullException>(() => new Bitmap(null!, 2, 2)).ParamName);
        }

        [Fact]
        public void CopyConstructor_CopiesPixelsAndTextIndependently()
        {
            using var original = DrawSample();

            using var copy = new Bitmap(original);
            original.SetPixel(0, 0, Color.Red);

            Assert.Equal(original.Size, copy.Size);
            Assert.NotEqual(Color.Red.ToArgb(), copy.GetPixel(0, 0).ToArgb());
            using var expected = DrawSample();
            Assert.Equal(expected.ToString(), copy.ToString());
            Assert.Equal(expected.GetPixel(3, 2), copy.GetPixel(3, 2));
        }

        [Fact]
        public void Clone_CopiesIndependently()
        {
            using var original = DrawSample();

            using var clone = original.Clone();
            using var imageClone = (Bitmap)((Image)original).Clone();
            original.SetPixel(1, 1, Color.Red);

            Assert.NotSame(original, clone);
            using var expected = DrawSample();
            Assert.Equal(expected.ToString(), clone.ToString());
            Assert.Equal(expected.ToString(), imageClone.ToString());
        }

        [Fact]
        public void ScalingConstructor_DrawsTheImageStretched()
        {
            using var original = DrawSample();

            using var expected = TestImage.Draw(20, 5, g => g.DrawImage(original, 0, 0, 20, 5));
            using var scaled = new Bitmap(original, 20, 5);
            using var sized = new Bitmap(original, new Size(20, 5));

            Assert.Equal(expected.ToString(), scaled.ToString());
            Assert.Equal(expected.ToString(), sized.ToString());
        }

        [Fact]
        public void Size_IsWidthAndHeight()
        {
            using var bitmap = new Bitmap(7, 3);

            Assert.Equal(new Size(7, 3), bitmap.Size);
        }

        private static Bitmap DrawSample()
        {
            return TestImage.Draw(10, 6, g =>
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(200, 80, 80, 80)), 1, 1, 6, 3);
                g.DrawEllipse(new Pen(Color.Blue), 2, 0, 7, 5);
                using var path = new GraphicsPath();
                path.AddLine(0, 5, 9, 4);
                g.DrawPath(new Pen(Color.Gray), path);
                g.DrawString("Hi é", Font, new SolidBrush(Color.Red), 3, 2);
            });
        }

        private static Bitmap Load(string text)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            return new Bitmap(stream);
        }
    }
}
