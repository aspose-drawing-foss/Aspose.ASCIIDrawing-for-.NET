using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsTransformTests
    {
        private static readonly Pen BlackPen = new(Color.Black);
        private static readonly SolidBrush BlackBrush = new(Color.Black);
        private static readonly Font Font = new("Arial", 10);

        public static TheoryData<string> Primitives => new()
        {
            "DrawLine", "DrawLines", "DrawRectangle", "DrawThickRectangle", "FillRectangle", "DrawEllipse", "DrawThickEllipse",
            "FillEllipse", "DrawPath", "FillPath", "DrawPolygon", "FillPolygon", "DrawArc", "FillPie", "DrawBezier", "DrawString",
        };

        [Fact]
        public void Transform_IsIdentityByDefault()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.True(graphics.Transform.IsIdentity);
            Assert.Equal(Matrix3x2.Identity, graphics.TransformElements);
        }

        [Fact]
        public void Transform_GetterReturnsACopy()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.Transform.Translate(5, 5);

            Assert.True(graphics.Transform.IsIdentity);
        }

        [Fact]
        public void Transform_SetterCopiesTheMatrix()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            using var matrix = new Matrix(1, 0, 0, 1, 3, 4);

            graphics.Transform = matrix;
            matrix.Reset();

            Assert.Equal(new[] { 1f, 0, 0, 1, 3, 4 }, graphics.Transform.Elements);
        }

        [Fact]
        public void TransformElements_RoundTrip()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            var elements = new Matrix3x2(2, 0, 0, 3, 4, 5);

            graphics.TransformElements = elements;

            Assert.Equal(elements, graphics.TransformElements);
            Assert.Equal(new[] { 2f, 0, 0, 3, 4, 5 }, graphics.Transform.Elements);
        }

        [Fact]
        public void TransformMethods_ComposeLikeMatrix()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            using var expected = new Matrix();
            using var multiplier = new Matrix(1, 2, 3, 4, 5, 6);

            graphics.TranslateTransform(1, 2);
            graphics.ScaleTransform(3, 4);
            graphics.RotateTransform(30, MatrixOrder.Append);
            graphics.MultiplyTransform(multiplier);
            graphics.TranslateTransform(-1, 0, MatrixOrder.Append);
            graphics.ScaleTransform(2, 2, MatrixOrder.Append);
            graphics.RotateTransform(-10);
            graphics.MultiplyTransform(multiplier, MatrixOrder.Append);

            expected.Translate(1, 2);
            expected.Scale(3, 4);
            expected.Rotate(30, MatrixOrder.Append);
            expected.Multiply(multiplier);
            expected.Translate(-1, 0, MatrixOrder.Append);
            expected.Scale(2, 2, MatrixOrder.Append);
            expected.Rotate(-10);
            expected.Multiply(multiplier, MatrixOrder.Append);

            Assert.Equal(expected, graphics.Transform);
        }

        [Fact]
        public void ResetTransform_RestoresIdentity()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.TranslateTransform(2, 3);
            graphics.RotateTransform(30);

            graphics.ResetTransform();

            Assert.True(graphics.Transform.IsIdentity);
        }

        [Fact]
        public void InvalidArguments_Throw()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => graphics.Transform = null!).ParamName);
            Assert.Equal("matrix", Assert.Throws<ArgumentNullException>(() => graphics.MultiplyTransform(null!)).ParamName);
            Assert.Equal("gstate", Assert.Throws<ArgumentNullException>(() => graphics.Restore(null!)).ParamName);
            Assert.Throws<InvalidEnumArgumentException>(() => graphics.TranslateTransform(1, 1, (MatrixOrder)2));
            Assert.True(graphics.Transform.IsIdentity);
        }

        [Theory]
        [MemberData(nameof(Primitives))]
        public void TranslateTransform_DrawsLikeOffsetCoordinates(string primitive)
        {
            using var expected = TestImage.Draw(30, 24, g => Draw(g, primitive, 7, 5));
            using var actual = TestImage.Draw(30, 24, g =>
            {
                g.TranslateTransform(7, 5);
                Draw(g, primitive, 0, 0);
            });

            Assert.Equal(TestImage.SaveToString(expected), TestImage.SaveToString(actual));
            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ScaleTransform_ScalesShapes()
        {
            using var bitmap = TestImage.Draw(6, 4, g =>
            {
                g.ScaleTransform(2, 3);
                g.FillRectangle(BlackBrush, 1, 0, 2, 1);
            });

            TestImage.AssertMask(bitmap,
                "..####",
                "..####",
                "..####",
                "......");
        }

        [Fact]
        public void ScaleTransform_ScalesPenWidth()
        {
            using var expected = TestImage.Draw(12, 8, g => g.DrawLine(new Pen(Color.Black, 3), 0, 3, 9, 3));
            using var actual = TestImage.Draw(12, 8, g =>
            {
                g.ScaleTransform(3, 3);
                g.DrawLine(BlackPen, 0, 1, 3, 1);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ScaleTransform_ThinPenStaysOnePixelWhenShrunk()
        {
            using var bitmap = TestImage.Draw(6, 3, g =>
            {
                g.ScaleTransform(0.5f, 0.5f);
                g.DrawLine(new Pen(Color.Black, 2), 0, 2, 10, 2);
            });

            TestImage.AssertMask(bitmap,
                "......",
                "######",
                "......");
        }

        [Fact]
        public void ScaleTransform_NegativeScale_FlipsShapes()
        {
            using var bitmap = TestImage.Draw(6, 2, g =>
            {
                g.TranslateTransform(6, 0);
                g.ScaleTransform(-1, 1);
                g.FillRectangle(BlackBrush, 0, 0, 2, 1);
                g.DrawRectangle(BlackPen, 0, 1, 5, 0);
            });

            TestImage.AssertMask(bitmap,
                "....##",
                ".#####");
        }

        [Fact]
        public void RotateTransform_RightAngle_KeepsRectanglesOnTheGrid()
        {
            using var bitmap = TestImage.Draw(5, 4, g =>
            {
                g.TranslateTransform(4, 0);
                g.RotateTransform(90);
                g.FillRectangle(BlackBrush, 0, 0, 3, 1);
                g.DrawRectangle(BlackPen, 0, 2, 3, 2);
            });

            TestImage.AssertMask(bitmap,
                "####.",
                "#.##.",
                "#.##.",
                "###..");
        }

        [Fact]
        public void RotateTransform_RotatesClockwise()
        {
            using var bitmap = TestImage.Draw(5, 5, g =>
            {
                g.TranslateTransform(2, 2);
                g.RotateTransform(90);
                g.DrawLine(BlackPen, 0, 0, 2, 0);
            });

            TestImage.AssertMask(bitmap,
                ".....",
                ".....",
                "..#..",
                "..#..",
                "..#..");
        }

        [Fact]
        public void RotateTransform_FillRectangle_FillsLikeTransformedPolygon()
        {
            using var matrix = RotationAbout(10, 10, 30);
            var corners = Transformed(matrix, new PointF(4, 6), new PointF(16, 6), new PointF(16, 14), new PointF(4, 14));

            using var expected = TestImage.Draw(21, 21, g => g.FillPolygon(BlackBrush, corners));
            using var actual = TestImage.Draw(21, 21, g =>
            {
                g.Transform = matrix;
                g.FillRectangle(BlackBrush, 4, 6, 12, 8);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
            Assert.NotEqual(0, actual.GetPixel(10, 10).A);
            Assert.Equal(0, actual.GetPixel(4, 6).A);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public void RotateTransform_DrawRectangle_DrawsLikeTransformedPolygon(int penWidth)
        {
            var pen = new Pen(Color.Black, penWidth);
            using var matrix = RotationAbout(10, 10, 30);
            var corners = Transformed(matrix, new PointF(4, 6), new PointF(16, 6), new PointF(16, 14), new PointF(4, 14));

            using var expected = TestImage.Draw(21, 21, g => g.DrawPolygon(pen, corners));
            using var actual = TestImage.Draw(21, 21, g =>
            {
                g.Transform = matrix;
                g.DrawRectangle(pen, 4, 6, 12, 8);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void RotateTransform_FillRectangles_OverlapIsFilledOnce()
        {
            var brush = new SolidBrush(Color.FromArgb(128, 0, 0, 0));

            using var bitmap = TestImage.Draw(21, 21, g =>
            {
                g.Transform = RotationAbout(10, 10, 30);
                g.FillRectangles(brush, new[] { new RectangleF(4, 4, 8, 8), new RectangleF(8, 8, 8, 8) });
            });

            Assert.Equal(128, bitmap.GetPixel(10, 10).A);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public void RotateTransform_DrawEllipse_DrawsLikeTransformedPath(int penWidth)
        {
            var pen = new Pen(Color.Black, penWidth);
            using var matrix = RotationAbout(12, 12, 30);
            using var path = new GraphicsPath();
            path.AddEllipse(2, 6, 20, 12);
            path.Transform(matrix);

            using var expected = TestImage.Draw(25, 25, g => g.DrawPath(pen, path));
            using var actual = TestImage.Draw(25, 25, g =>
            {
                g.Transform = matrix;
                g.DrawEllipse(pen, 2, 6, 20, 12);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void RotateTransform_FillEllipse_FillsLikeTransformedPath()
        {
            using var matrix = RotationAbout(12, 12, 30);
            using var path = new GraphicsPath();
            path.AddEllipse(2, 6, 20, 12);
            path.Transform(matrix);

            using var expected = TestImage.Draw(25, 25, g => g.FillPath(BlackBrush, path));
            using var actual = TestImage.Draw(25, 25, g =>
            {
                g.Transform = matrix;
                g.FillEllipse(BlackBrush, 2, 6, 20, 12);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ScaleTransform_CurvesAreFlattenedOnTheImage()
        {
            // Flattened before scaling, the ellipse would be a polygon with corners visible at this size.
            using var path = new GraphicsPath();
            path.AddEllipse(0.2f, 0.2f, 3.6f, 2.4f);
            using var scaled = (GraphicsPath)path.Clone();
            using var scale = new Matrix(10, 0, 0, 10, 0, 0);
            scaled.Transform(scale);

            using var expected = TestImage.Draw(40, 28, g => g.DrawPath(BlackPen, scaled));
            using var actual = TestImage.Draw(40, 28, g =>
            {
                g.ScaleTransform(10, 10);
                g.DrawPath(new Pen(Color.Black, 0), path);
            });

            Assert.Equal(TestImage.Mask(expected), TestImage.Mask(actual));
        }

        [Fact]
        public void ShearTransform_FillsParallelogram()
        {
            using var shear = new Matrix();
            shear.Shear(1, 0);

            using var bitmap = TestImage.Draw(7, 3, g =>
            {
                g.Transform = shear;
                g.FillRectangle(BlackBrush, 0, 0, 3, 3);
            });

            TestImage.AssertMask(bitmap,
                "###....",
                ".###...",
                "..###..");
        }

        [Fact]
        public void DrawString_TransformMovesStartOnly()
        {
            using var bitmap = TestImage.Draw(8, 3, g =>
            {
                g.ScaleTransform(2, 2);
                g.RotateTransform(90, MatrixOrder.Append);
                g.TranslateTransform(5, 0, MatrixOrder.Append);
                g.DrawString("ab\ncd", Font, BlackBrush, 0.5f, 1);
            });

            // (0.5, 1) is scaled to (1, 2), rotated to (-2, 1) and moved to (3, 1).
            Assert.Equal(["        ", "   ab   ", "   cd   "], TestImage.SaveToLines(bitmap));
        }

        [Fact]
        public void Restore_BringsBackTheSavedTransform()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.TranslateTransform(1, 2);

            var state = graphics.Save();
            graphics.ScaleTransform(3, 3);
            graphics.Restore(state);

            Assert.Equal(new[] { 1f, 0, 0, 1, 1, 2 }, graphics.Transform.Elements);
        }

        [Fact]
        public void Restore_DiscardsLaterStates()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            var outer = graphics.Save();
            graphics.TranslateTransform(1, 2);
            var inner = graphics.Save();
            graphics.ScaleTransform(3, 3);

            graphics.Restore(outer);
            graphics.Restore(inner);

            Assert.True(graphics.Transform.IsIdentity);
        }

        [Fact]
        public void Restore_SameStateTwice_SecondHasNoEffect()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            var state = graphics.Save();
            graphics.Restore(state);
            graphics.TranslateTransform(1, 2);
            graphics.Restore(state);

            Assert.Equal(new[] { 1f, 0, 0, 1, 1, 2 }, graphics.Transform.Elements);
        }

        [Fact]
        public void Restore_NestedStates_UnwindInOrder()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            var first = graphics.Save();
            graphics.TranslateTransform(1, 0);
            var second = graphics.Save();
            graphics.TranslateTransform(1, 0);

            graphics.Restore(second);
            Assert.Equal(1f, graphics.Transform.OffsetX);

            graphics.Restore(first);
            Assert.True(graphics.Transform.IsIdentity);
        }

        [Fact]
        public void Restore_StateOfAnotherGraphics_IsIgnored()
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            using var other = Graphics.FromImage(bitmap);
            var state = other.Save();
            graphics.TranslateTransform(1, 2);

            graphics.Restore(state);

            Assert.Equal(2f, graphics.Transform.OffsetY);
        }

        [Fact]
        public void GraphicsPath_Transform_MovesEveryPoint()
        {
            using var path = new GraphicsPath();
            path.AddLine(0, 0, 1, 0);
            path.AddBezier(1, 0, 2, 1, 3, 1, 4, 0);
            using var matrix = new Matrix(2, 0, 0, 3, 1, 1);

            path.Transform(matrix);

            Assert.Equal(
                new[] { new PointF(1, 1), new PointF(3, 1), new PointF(5, 4), new PointF(7, 4), new PointF(9, 1) },
                path.PathPoints);
        }

        [Fact]
        public void GraphicsPath_Transform_NullMatrix_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Equal("matrix", Assert.Throws<ArgumentNullException>(() => path.Transform(null!)).ParamName);
        }

        private static void Draw(Graphics g, string primitive, float x, float y)
        {
            var thick = new Pen(Color.Black, 3);
            switch (primitive)
            {
                case "DrawLine":
                    g.DrawLine(BlackPen, x + 1, y + 2, x + 15, y + 9);
                    break;
                case "DrawLines":
                    g.DrawLines(thick, new[] { new PointF(x + 2, y + 2), new PointF(x + 14, y + 4), new PointF(x + 6, y + 12) });
                    break;
                case "DrawRectangle":
                    g.DrawRectangle(BlackPen, x + 1, y + 1, 12, 7);
                    break;
                case "DrawThickRectangle":
                    g.DrawRectangle(thick, x + 2, y + 2, 12, 7);
                    break;
                case "FillRectangle":
                    g.FillRectangle(BlackBrush, x + 1.5f, y + 1, 12, 7.5f);
                    break;
                case "DrawEllipse":
                    g.DrawEllipse(BlackPen, x + 1, y + 1, 15, 9);
                    break;
                case "DrawThickEllipse":
                    g.DrawEllipse(thick, x + 2, y + 2, 15, 9);
                    break;
                case "FillEllipse":
                    g.FillEllipse(BlackBrush, x + 1, y + 1, 15, 9);
                    break;
                case "DrawPath":
                case "FillPath":
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(x + 1, y + 1, 10, 6);
                        path.AddRectangle(new RectangleF(x + 4, y + 3, 9, 8));
                        if (primitive == "DrawPath")
                        {
                            g.DrawPath(thick, path);
                        }
                        else
                        {
                            g.FillPath(BlackBrush, path);
                        }
                    }

                    break;
                case "DrawPolygon":
                    g.DrawPolygon(BlackPen, new[] { new PointF(x + 1, y + 1), new PointF(x + 12, y + 3), new PointF(x + 5, y + 10) });
                    break;
                case "FillPolygon":
                    g.FillPolygon(BlackBrush, new[] { new PointF(x + 1, y + 1), new PointF(x + 12, y + 3), new PointF(x + 5, y + 10) });
                    break;
                case "DrawArc":
                    g.DrawArc(BlackPen, x + 1, y + 1, 14, 10, 20, 230);
                    break;
                case "FillPie":
                    g.FillPie(BlackBrush, x + 1, y + 1, 14, 10, -30, 120);
                    break;
                case "DrawBezier":
                    g.DrawBezier(BlackPen, x + 1, y + 8, x + 5, y - 4, x + 15, y + 16, x + 19, y + 1);
                    break;
                case "DrawString":
                    g.DrawString("Hi\nthere", Font, BlackBrush, x + 1.4f, y + 2);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(primitive), primitive, null);
            }
        }

        private static Matrix RotationAbout(float x, float y, float angle)
        {
            var matrix = new Matrix();
            matrix.RotateAt(angle, new PointF(x, y));
            return matrix;
        }

        private static PointF[] Transformed(Matrix matrix, params PointF[] points)
        {
            matrix.TransformPoints(points);
            return points;
        }
    }
}
