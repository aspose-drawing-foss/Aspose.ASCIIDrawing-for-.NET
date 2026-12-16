using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsDrawImageTests
    {
        private static readonly Font Font = new("Arial", 10);
        private static readonly SolidBrush BlackBrush = new(Color.Black);

        [Fact]
        public void DrawImage_AtPoint_CopiesPixelsAtTheirOwnSize()
        {
            using var source = new Bitmap(3, 2);
            source.SetPixel(0, 0, Color.Red);
            source.SetPixel(2, 1, Color.Blue);
            source.SetPixel(1, 1, Color.FromArgb(255, 10, 20, 30));

            using var bitmap = TestImage.Draw(6, 4, g => g.DrawImage(source, 2, 1));

            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(2, 1).ToArgb());
            Assert.Equal(Color.Blue.ToArgb(), bitmap.GetPixel(4, 2).ToArgb());
            Assert.Equal(Color.FromArgb(255, 10, 20, 30).ToArgb(), bitmap.GetPixel(3, 2).ToArgb());
            TestImage.AssertMask(bitmap,
                "......",
                "..#...",
                "...##.",
                "......");
        }

        [Fact]
        public void DrawImage_PointOverloads_DrawAlike()
        {
            using var source = Text("ab\ncd");

            using var expected = TestImage.Draw(4, 3, g => g.DrawImage(source, 1, 1));
            foreach (var draw in new Action<Graphics>[]
            {
                g => g.DrawImage(source, new Point(1, 1)),
                g => g.DrawImage(source, new PointF(1, 1)),
                g => g.DrawImage(source, 1f, 1f),
                g => g.DrawImageUnscaled(source, 1, 1),
                g => g.DrawImageUnscaled(source, new Point(1, 1)),
                g => g.DrawImageUnscaled(source, new Rectangle(1, 1, 1, 1)),
                g => g.DrawImageUnscaled(source, 1, 1, 9, 9),
            })
            {
                using var actual = TestImage.Draw(4, 3, draw);
                Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
            }

            Assert.Equal(["    ", " ab ", " cd "], TestImage.SaveToLines(expected));
        }

        [Fact]
        public void DrawImage_TransparentSourcePixels_LeaveTheImageUnchanged()
        {
            // A drawn space is text, so the gap is left by drawing the two letters separately.
            using var source = TestImage.Draw(3, 1, g =>
            {
                g.DrawString("a", Font, BlackBrush, 0, 0);
                g.DrawString("b", Font, BlackBrush, 2, 0);
            });

            using var bitmap = TestImage.Draw(3, 1, g =>
            {
                g.DrawString("xyz", Font, BlackBrush, 0, 0);
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal(["ayb"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_TranslucentSourcePixels_AreBlended()
        {
            using var source = new Bitmap(1, 1);
            source.SetPixel(0, 0, Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(1, 1, g =>
            {
                g.Clear(Color.White);
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal(Color.FromArgb(255, 127, 127, 127).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        }

        [Fact]
        public void DrawImage_Stretched_RepeatsPixels()
        {
            using var source = Text("ab");

            using var bitmap = TestImage.Draw(4, 2, g => g.DrawImage(source, 0, 0, 4, 2));

            Assert.Equal(["aabb", "aabb"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_Shrunk_TakesThePixelsUnderTheSamplePoints()
        {
            using var source = Text("abcd\nefgh");

            using var bitmap = TestImage.Draw(2, 1, g => g.DrawImage(source, new RectangleF(0, 0, 2, 1)));

            Assert.Equal(["fh"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_RectangleOverloads_DrawAlike()
        {
            using var source = Text("ab\ncd");

            using var expected = TestImage.Draw(5, 5, g => g.DrawImage(source, 1f, 1f, 4f, 4f));
            foreach (var draw in new Action<Graphics>[]
            {
                g => g.DrawImage(source, new Rectangle(1, 1, 4, 4)),
                g => g.DrawImage(source, new RectangleF(1, 1, 4, 4)),
                g => g.DrawImage(source, 1, 1, 4, 4),
                g => g.DrawImage(source, new[] { new Point(1, 1), new Point(5, 1), new Point(1, 5) }),
                g => g.DrawImage(source, new Rectangle(1, 1, 4, 4), new Rectangle(0, 0, 2, 2), GraphicsUnit.Pixel),
                g => g.DrawImage(source, new Rectangle(1, 1, 4, 4), 0, 0, 2, 2, GraphicsUnit.World),
                g => g.DrawImage(source, new Rectangle(1, 1, 4, 4), 0f, 0f, 2f, 2f, GraphicsUnit.Display),
            })
            {
                using var actual = TestImage.Draw(5, 5, draw);
                Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
            }

            Assert.Equal(["     ", " aabb", " aabb", " ccdd", " ccdd"], TestImage.SaveToLines(expected));
        }

        [Fact]
        public void DrawImage_NegativeWidth_FlipsTheImage()
        {
            using var source = Text("abc");

            using var bitmap = TestImage.Draw(3, 1, g => g.DrawImage(source, new RectangleF(3, 0, -3, 1)));

            Assert.Equal(["cba"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_NegativeSourceHeight_FlipsTheImage()
        {
            using var source = Text("a\nb");

            using var bitmap = TestImage.Draw(1, 2, g => g.DrawImage(source, new RectangleF(0, 0, 1, 2), new RectangleF(0, 2, 1, -2), GraphicsUnit.Pixel));

            Assert.Equal(["b", "a"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_SourceRectangle_DrawsPartOfTheImage()
        {
            using var source = Text("abcd\nefgh");

            using var bitmap = TestImage.Draw(4, 2, g =>
            {
                g.DrawImage(source, new Rectangle(0, 0, 2, 1), new Rectangle(1, 1, 2, 1), GraphicsUnit.Pixel);
                g.DrawImage(source, 2, 1, new Rectangle(2, 0, 2, 1), GraphicsUnit.Pixel);
                g.DrawImage(source, 0f, 1f, new RectangleF(0, 0, 1, 1), GraphicsUnit.Pixel);
            });

            Assert.Equal(["fg  ", "a cd"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_SourceRectangleBeyondTheImage_IsTransparentThere()
        {
            using var source = Text("abc");

            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.DrawString("wxyz", Font, BlackBrush, 0, 0);
                g.DrawImage(source, new Rectangle(0, 0, 4, 1), new Rectangle(1, 0, 4, 1), GraphicsUnit.Pixel);
            });

            Assert.Equal(["bcyz"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImageUnscaledAndClipped_CutsTheImageAtTheRectangle()
        {
            using var source = Text("abcd\nefgh");

            using var bitmap = TestImage.Draw(5, 2, g => g.DrawImageUnscaledAndClipped(source, new Rectangle(1, 0, 2, 5)));

            Assert.Equal([" ab  ", " ef  "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_Parallelogram_RotatesTheImage()
        {
            using var source = Text("ab");

            // The source's x axis runs down the image and its y axis to the left.
            using var bitmap = TestImage.Draw(1, 2, g => g.DrawImage(source, new[] { new PointF(1, 0), new PointF(1, 2), new PointF(0, 0) }));

            Assert.Equal(["a", "b"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_Parallelogram_ShearsTheImage()
        {
            using var source = new Bitmap(3, 3);
            using (var g = Graphics.FromImage(source))
            {
                g.Clear(Color.Black);
            }

            using var bitmap = TestImage.Draw(6, 3, g => g.DrawImage(source, new[] { new Point(0, 0), new Point(3, 0), new Point(3, 3) }));

            TestImage.AssertMask(bitmap,
                "###...",
                ".###..",
                "..###.");
        }

        [Fact]
        public void DrawImage_WorldTransform_MapsTheDestination()
        {
            using var source = Text("ab\ncd");

            using var expected = TestImage.Draw(6, 5, g => g.DrawImage(source, 1, 1, 4, 4));
            using var actual = TestImage.Draw(6, 5, g =>
            {
                g.TranslateTransform(1, 1);
                g.ScaleTransform(2, 2);
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
        }

        [Fact]
        public void DrawImage_RotateTransform_RotatesTheImage()
        {
            using var source = Text("abc");

            using var bitmap = TestImage.Draw(1, 3, g =>
            {
                g.TranslateTransform(1, 0);
                g.RotateTransform(90);
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal(["a", "b", "c"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_RespectsTheClip()
        {
            using var source = Text("abcd");

            using var bitmap = TestImage.Draw(4, 1, g =>
            {
                g.SetClip(new Rectangle(1, 0, 2, 1));
                g.DrawImage(source, 0, 0);
            });

            Assert.Equal([" bc "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_OntoItself_ReadsThePixelsAsTheyWere()
        {
            using var bitmap = Text("abc ");
            using var graphics = Graphics.FromImage(bitmap);

            graphics.DrawImage(bitmap, 1, 0);

            Assert.Equal(["aabc"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_PartlyOutside_IsCut()
        {
            using var source = Text("abc\ndef");

            using var bitmap = TestImage.Draw(2, 1, g => g.DrawImage(source, -1, -1));

            Assert.Equal(["ef"], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void DrawImage_EmptyDestinationOrSource_DrawsNothing()
        {
            using var source = Text("abc");

            using var bitmap = TestImage.Draw(3, 1, g =>
            {
                g.DrawImage(source, 0, 0, 0, 1);
                g.DrawImage(source, new RectangleF(0, 0, 3, 1), new RectangleF(0, 0, 0, 1), GraphicsUnit.Pixel);
                g.DrawImage(source, new RectangleF(0, 0, 3, 1), new RectangleF(float.NaN, 0, 3, 1), GraphicsUnit.Pixel);
                g.DrawImage(source, new[] { new PointF(0, 0), new PointF(3, 0), new PointF(6, 0) });
            });

            TestImage.AssertNothingPainted(bitmap);
        }

        [Fact]
        public void DrawImage_InvalidArguments_Throw()
        {
            using var source = new Bitmap(1, 1);
            using var bitmap = new Bitmap(2, 2);
            using var graphics = Graphics.FromImage(bitmap);
            var rect = new Rectangle(0, 0, 1, 1);

            Assert.Equal("image", Assert.Throws<ArgumentNullException>(() => graphics.DrawImage(null!, 0, 0)).ParamName);
            Assert.Equal("image", Assert.Throws<ArgumentNullException>(() => graphics.DrawImage(null!, rect)).ParamName);
            Assert.Equal("image", Assert.Throws<ArgumentNullException>(() => graphics.DrawImageUnscaledAndClipped(null!, rect)).ParamName);
            Assert.Equal("destPoints", Assert.Throws<ArgumentNullException>(() => graphics.DrawImage(source, (PointF[])null!)).ParamName);
            Assert.Equal("destPoints", Assert.Throws<ArgumentNullException>(() => graphics.DrawImage(source, (Point[])null!)).ParamName);
            Assert.Equal("destPoints", Assert.Throws<ArgumentException>(() => graphics.DrawImage(source, new[] { new Point(0, 0), new Point(1, 0) })).ParamName);
            Assert.Equal("srcUnit", Assert.Throws<InvalidEnumArgumentException>(() => graphics.DrawImage(source, rect, rect, (GraphicsUnit)9)).ParamName);
            Assert.Throws<NotSupportedException>(() => graphics.DrawImage(source, rect, rect, GraphicsUnit.Inch));
        }

        private static Bitmap Text(string text)
        {
            var lines = text.Split('\n');
            return TestImage.Draw(lines.Max(l => l.Length), lines.Length, g => g.DrawString(text, Font, BlackBrush, 0, 0));
        }
    }
}
