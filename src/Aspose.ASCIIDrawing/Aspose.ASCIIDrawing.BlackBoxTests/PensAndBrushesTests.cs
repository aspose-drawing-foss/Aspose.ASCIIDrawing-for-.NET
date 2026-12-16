using System.Drawing;
using System.Reflection;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class PensAndBrushesTests
    {
        [Fact]
        public void Pens_HaveTheNamedColorAndWidthOne()
        {
            Assert.Equal(Color.Black, Pens.Black.Color);
            Assert.Equal(Color.CornflowerBlue, Pens.CornflowerBlue.Color);
            Assert.Equal(Color.Transparent, Pens.Transparent.Color);
            Assert.Equal(1f, Pens.Red.Width);
        }

        [Fact]
        public void Pens_ReturnTheSameInstanceEachTime()
        {
            Assert.Same(Pens.Black, Pens.Black);
            Assert.NotSame(Pens.Black, Pens.White);
        }

        [Fact]
        public void Pens_CoverEveryNamedColor()
        {
            foreach (var property in NamedColors())
            {
                var pen = (Pen)typeof(Pens).GetProperty(property.Name)!.GetValue(null)!;
                Assert.Equal(property.GetValue(null), pen.Color);
            }
        }

        [Fact]
        public void Pens_CannotBeChanged()
        {
            Assert.Throws<ArgumentException>(() => Pens.Black.Color = Color.Red);
            Assert.Throws<ArgumentException>(() => Pens.Black.Width = 3);

            Assert.Equal(Color.Black, Pens.Black.Color);
            Assert.Equal(1f, Pens.Black.Width);
        }

        [Fact]
        public void Pen_Clone_CopiesPropertiesAndCanBeChanged()
        {
            using var pen = (Pen)Pens.Black.Clone();

            Assert.NotSame(Pens.Black, pen);
            Assert.Equal(Color.Black, pen.Color);
            Assert.Equal(1f, pen.Width);

            pen.Color = Color.Red;
            pen.Width = 3;

            Assert.Equal(Color.Red, pen.Color);
            Assert.Equal(Color.Black, Pens.Black.Color);
        }

        [Fact]
        public void Pen_Clone_CopiesWidth()
        {
            using var pen = new Pen(Color.Blue, 2.5f);

            using var clone = (Pen)pen.Clone();

            Assert.Equal(2.5f, clone.Width);
        }

        [Fact]
        public void Brushes_AreSolidBrushesOfTheNamedColor()
        {
            Assert.Equal(Color.Black, Assert.IsType<SolidBrush>(Brushes.Black).Color);
            Assert.Equal(Color.Transparent, Assert.IsType<SolidBrush>(Brushes.Transparent).Color);
        }

        [Fact]
        public void Brushes_ReturnTheSameInstanceEachTime()
        {
            Assert.Same(Brushes.Black, Brushes.Black);
            Assert.NotSame(Brushes.Black, Brushes.White);
        }

        [Fact]
        public void Brushes_CoverEveryNamedColor()
        {
            foreach (var property in NamedColors())
            {
                var brush = (SolidBrush)typeof(Brushes).GetProperty(property.Name)!.GetValue(null)!;
                Assert.Equal(property.GetValue(null), brush.Color);
            }
        }

        [Fact]
        public void Brushes_CannotBeChanged()
        {
            var brush = (SolidBrush)Brushes.Black;

            Assert.Throws<ArgumentException>(() => brush.Color = Color.Red);
            Assert.Equal(Color.Black, brush.Color);
        }

        [Fact]
        public void SolidBrush_Clone_CopiesColorAndCanBeChanged()
        {
            using var brush = (SolidBrush)Brushes.Black.Clone();

            Assert.NotSame(Brushes.Black, brush);
            Assert.Equal(Color.Black, brush.Color);

            brush.Color = Color.Red;

            Assert.Equal(Color.Red, brush.Color);
        }

        [Fact]
        public void PensAndBrushes_Draw()
        {
            using var bitmap = TestImage.Draw(3, 2, g =>
            {
                g.DrawLine(Pens.Red, 0, 0, 2, 0);
                g.FillRectangle(Brushes.Blue, 0, 1, 3, 1);
            });

            Assert.Equal(Color.Red.ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
            Assert.Equal(Color.Blue.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
        }

        [Fact]
        public void PensAndBrushes_CanBeDisposed()
        {
            Pens.Black.Dispose();
            Brushes.Black.Dispose();

            Assert.Equal(Color.Black, Pens.Black.Color);
        }

        // The named colors of System.Drawing.Color that Pens and Brushes mirror.
        private static IEnumerable<PropertyInfo> NamedColors()
        {
            return typeof(Color).GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(Color) && p.Name != nameof(Color.RebeccaPurple));
        }
    }
}
