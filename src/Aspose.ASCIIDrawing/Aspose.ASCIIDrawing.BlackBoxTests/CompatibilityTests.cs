using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;
using Aspose.ASCIIDrawing.Imaging;
using Aspose.ASCIIDrawing.Text;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class CompatibilityTests
    {
        private static readonly Font Font = new("Arial", 10);

        [Fact]
        public void Settings_HaveTheGdiPlusDefaults()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal(SmoothingMode.None, graphics.SmoothingMode);
            Assert.Equal(InterpolationMode.Bilinear, graphics.InterpolationMode);
            Assert.Equal(PixelOffsetMode.Default, graphics.PixelOffsetMode);
            Assert.Equal(CompositingQuality.Default, graphics.CompositingQuality);
            Assert.Equal(CompositingMode.SourceOver, graphics.CompositingMode);
            Assert.Equal(TextRenderingHint.SystemDefault, graphics.TextRenderingHint);
            Assert.Equal(4, graphics.TextContrast);
            Assert.Equal(GraphicsUnit.Display, graphics.PageUnit);
            Assert.Equal(1f, graphics.PageScale);
            Assert.Equal(96f, graphics.DpiX);
            Assert.Equal(96f, graphics.DpiY);
        }

        [Theory]
        [InlineData(SmoothingMode.Default, SmoothingMode.None)]
        [InlineData(SmoothingMode.HighSpeed, SmoothingMode.None)]
        [InlineData(SmoothingMode.HighQuality, SmoothingMode.AntiAlias)]
        [InlineData(SmoothingMode.None, SmoothingMode.None)]
        [InlineData(SmoothingMode.AntiAlias, SmoothingMode.AntiAlias)]
        public void SmoothingMode_ReadsBackAsGdiPlusReportsIt(SmoothingMode value, SmoothingMode expected)
        {
            using var graphics = Graphics.FromImage(new Bitmap(1, 1));

            graphics.SmoothingMode = value;

            Assert.Equal(expected, graphics.SmoothingMode);
        }

        [Theory]
        [InlineData(InterpolationMode.Default, InterpolationMode.Bilinear)]
        [InlineData(InterpolationMode.Low, InterpolationMode.Bilinear)]
        [InlineData(InterpolationMode.High, InterpolationMode.HighQualityBicubic)]
        [InlineData(InterpolationMode.NearestNeighbor, InterpolationMode.NearestNeighbor)]
        [InlineData(InterpolationMode.HighQualityBilinear, InterpolationMode.HighQualityBilinear)]
        public void InterpolationMode_ReadsBackAsGdiPlusReportsIt(InterpolationMode value, InterpolationMode expected)
        {
            using var graphics = Graphics.FromImage(new Bitmap(1, 1));

            graphics.InterpolationMode = value;

            Assert.Equal(expected, graphics.InterpolationMode);
        }

        [Fact]
        public void OtherSettings_RoundTrip()
        {
            using var graphics = Graphics.FromImage(new Bitmap(1, 1));

            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.CompositingQuality = CompositingQuality.GammaCorrected;
            graphics.CompositingMode = CompositingMode.SourceCopy;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            graphics.TextContrast = 12;
            graphics.PageUnit = GraphicsUnit.Millimeter;
            graphics.PageScale = 2.5f;

            Assert.Equal(PixelOffsetMode.Half, graphics.PixelOffsetMode);
            Assert.Equal(CompositingQuality.GammaCorrected, graphics.CompositingQuality);
            Assert.Equal(CompositingMode.SourceCopy, graphics.CompositingMode);
            Assert.Equal(TextRenderingHint.ClearTypeGridFit, graphics.TextRenderingHint);
            Assert.Equal(12, graphics.TextContrast);
            Assert.Equal(GraphicsUnit.Millimeter, graphics.PageUnit);
            Assert.Equal(2.5f, graphics.PageScale);
        }

        [Fact]
        public void InvalidSettings_Throw()
        {
            using var graphics = Graphics.FromImage(new Bitmap(1, 1));

            Assert.Throws<ArgumentException>(() => graphics.SmoothingMode = SmoothingMode.Invalid);
            Assert.Throws<ArgumentException>(() => graphics.InterpolationMode = InterpolationMode.Invalid);
            Assert.Throws<ArgumentException>(() => graphics.PixelOffsetMode = PixelOffsetMode.Invalid);
            Assert.Throws<ArgumentException>(() => graphics.CompositingQuality = CompositingQuality.Invalid);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.SmoothingMode = (SmoothingMode)5);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.InterpolationMode = (InterpolationMode)8);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.CompositingMode = (CompositingMode)2);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.TextRenderingHint = (TextRenderingHint)6);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.PageUnit = (GraphicsUnit)7);
            Assert.Throws<ArgumentException>(() => graphics.PageUnit = GraphicsUnit.World);
            Assert.Throws<ArgumentException>(() => graphics.TextContrast = -1);
            Assert.Throws<ArgumentException>(() => graphics.TextContrast = 13);
            Assert.Throws<ArgumentException>(() => graphics.PageScale = 0);
            Assert.Throws<ArgumentException>(() => graphics.PageScale = float.NaN);
            Assert.Throws<ArgumentException>(() => graphics.PageScale = 2e9f);

            Assert.Equal(SmoothingMode.None, graphics.SmoothingMode);
            Assert.Equal(GraphicsUnit.Display, graphics.PageUnit);
            Assert.Equal(1f, graphics.PageScale);
        }

        [Fact]
        public void StubSettings_DoNotAffectDrawing()
        {
            using var expected = TestImage.Draw(20, 10, DrawSample);
            using var actual = TestImage.Draw(20, 10, g =>
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.TextContrast = 0;
                g.PageUnit = GraphicsUnit.Inch;
                g.PageScale = 3;
                g.Flush();
                g.Flush(FlushIntention.Sync);
                DrawSample(g);
            });

            Assert.Equal(expected.ToString(), actual.ToString());
            Assert.Equal(expected.GetPixel(5, 5), actual.GetPixel(5, 5));
        }

        [Fact]
        public void Restore_BringsBackTheSettings()
        {
            using var graphics = Graphics.FromImage(new Bitmap(1, 1));

            var state = graphics.Save();
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.CompositingMode = CompositingMode.SourceCopy;
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            graphics.TextContrast = 0;
            graphics.PageUnit = GraphicsUnit.Pixel;
            graphics.PageScale = 2;
            graphics.Restore(state);

            Assert.Equal(SmoothingMode.None, graphics.SmoothingMode);
            Assert.Equal(InterpolationMode.Bilinear, graphics.InterpolationMode);
            Assert.Equal(PixelOffsetMode.Default, graphics.PixelOffsetMode);
            Assert.Equal(CompositingQuality.Default, graphics.CompositingQuality);
            Assert.Equal(CompositingMode.SourceOver, graphics.CompositingMode);
            Assert.Equal(TextRenderingHint.SystemDefault, graphics.TextRenderingHint);
            Assert.Equal(4, graphics.TextContrast);
            Assert.Equal(GraphicsUnit.Display, graphics.PageUnit);
            Assert.Equal(1f, graphics.PageScale);
        }

        [Fact]
        public void SourceCopy_ReplacesInsteadOfBlending()
        {
            var translucent = Color.FromArgb(128, 0, 0, 255);

            using var blended = TestImage.Draw(1, 1, g =>
            {
                g.Clear(Color.White);
                g.FillRectangle(new SolidBrush(translucent), 0, 0, 1, 1);
            });
            using var copied = TestImage.Draw(1, 1, g =>
            {
                g.Clear(Color.White);
                g.CompositingMode = CompositingMode.SourceCopy;
                g.FillRectangle(new SolidBrush(translucent), 0, 0, 1, 1);
            });

            Assert.Equal(255, blended.GetPixel(0, 0).A);
            Assert.Equal(translucent.ToArgb(), copied.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void SourceCopy_TransparentDrawingErases()
        {
            using var bitmap = TestImage.Draw(6, 2, g =>
            {
                g.DrawString("abcdef", Font, new SolidBrush(Color.Black), 0, 0);
                g.FillRectangle(new SolidBrush(Color.Black), 0, 1, 6, 1);
                g.CompositingMode = CompositingMode.SourceCopy;
                g.FillRectangle(new SolidBrush(Color.Transparent), 0, 0, 2, 1);
                g.DrawLine(new Pen(Color.Transparent), 2, 0, 3, 0);
                g.DrawString("x", Font, new SolidBrush(Color.Transparent), 4, 0);
                g.DrawLine(new Pen(Color.Transparent), 0, 1, 2, 1);
            });

            // The fill, the line and the transparent "x" each erased what was under them.
            Assert.Equal(["     f", "   @@@"], TestImage.SaveToLines(bitmap));
            Assert.Equal(0, bitmap.GetPixel(4, 0).A);
        }

        [Fact]
        public void SourceCopy_DrawImageCopiesTransparentPixels()
        {
            using var source = new Bitmap(2, 1);
            source.SetPixel(1, 0, Color.Red);

            using var bitmap = TestImage.Draw(2, 1, g =>
            {
                g.DrawString("ab", Font, new SolidBrush(Color.Black), 0, 0);
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal(0, bitmap.GetPixel(0, 0).A);
            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
            Assert.Equal([" *"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void SourceCopy_TextIsStillWritten()
        {
            using var bitmap = TestImage.Draw(3, 1, g =>
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawString("abc", Font, new SolidBrush(Color.FromArgb(100, 0, 0, 0)), 0, 0);
            });

            Assert.Equal(["abc"], TestImage.SaveToLines(bitmap));
            Assert.Equal(100, bitmap.GetPixel(1, 0).A);
        }

        [Fact]
        public void Image_ReportsDefaultResolutionAndFormat()
        {
            using var bitmap = new Bitmap(4, 3);

            Assert.Equal(96f, bitmap.HorizontalResolution);
            Assert.Equal(96f, bitmap.VerticalResolution);
            Assert.Equal(PixelFormat.Format32bppArgb, bitmap.PixelFormat);
            Assert.Equal(new SizeF(4, 3), bitmap.PhysicalDimension);
        }

        [Fact]
        public void SetResolution_IsReportedAndCopied()
        {
            using var bitmap = new Bitmap(2, 2);

            bitmap.SetResolution(300, 72.5f);
            using var copy = new Bitmap(bitmap);
            using var clone = bitmap.Clone();

            Assert.Equal(300f, bitmap.HorizontalResolution);
            Assert.Equal(72.5f, bitmap.VerticalResolution);
            Assert.Equal(300f, copy.HorizontalResolution);
            Assert.Equal(72.5f, clone.VerticalResolution);
        }

        [Fact]
        public void SetResolution_DoesNotAffectSaving()
        {
            using var bitmap = TestImage.Draw(3, 1, g => g.DrawString("abc", Font, new SolidBrush(Color.Black), 0, 0));
            string before = bitmap.ToString();

            bitmap.SetResolution(600, 600);

            Assert.Equal(before, bitmap.ToString());
        }

        [Theory]
        [InlineData(0f, 96f, "xDpi")]
        [InlineData(-1f, 96f, "xDpi")]
        [InlineData(96f, float.NaN, "yDpi")]
        [InlineData(96f, float.PositiveInfinity, "yDpi")]
        public void SetResolution_InvalidValues_Throw(float x, float y, string paramName)
        {
            using var bitmap = new Bitmap(1, 1);

            Assert.Equal(paramName, Assert.Throws<ArgumentException>(() => bitmap.SetResolution(x, y)).ParamName);
            Assert.Equal(96f, bitmap.HorizontalResolution);
        }

        [Theory]
        [InlineData(PixelFormat.Format24bppRgb)]
        [InlineData(PixelFormat.Format8bppIndexed)]
        [InlineData(PixelFormat.Format32bppArgb)]
        public void PixelFormatConstructor_AlwaysMakesTransparentArgbBitmaps(PixelFormat format)
        {
            using var bitmap = new Bitmap(3, 2, format);

            Assert.Equal(new Size(3, 2), bitmap.Size);
            Assert.Equal(PixelFormat.Format32bppArgb, bitmap.PixelFormat);
            Assert.Equal(0, bitmap.GetPixel(2, 1).A);
        }

        [Fact]
        public void PixelFormatConstructor_InvalidFormat_Throws()
        {
            Assert.Equal("format", Assert.Throws<InvalidEnumArgumentException>(() => new Bitmap(1, 1, (PixelFormat)12345)).ParamName);
        }

        private static void DrawSample(Graphics g)
        {
            using var image = new Bitmap(2, 2);
            image.SetPixel(0, 0, Color.Red);

            g.FillEllipse(new SolidBrush(Color.FromArgb(150, 0, 0, 255)), 1, 1, 15, 8);
            g.DrawLine(new Pen(Color.Black, 2), 0, 9, 19, 0);
            g.DrawImage(image, 14, 6, 6, 4);
            g.DrawString("ok", Font, new SolidBrush(Color.Black), new RectangleF(2, 2, 6, 3));
        }
    }
}
