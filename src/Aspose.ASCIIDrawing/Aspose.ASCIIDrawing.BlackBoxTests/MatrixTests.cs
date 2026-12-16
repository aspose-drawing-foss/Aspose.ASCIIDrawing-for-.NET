using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class MatrixTests
    {
        [Fact]
        public void DefaultConstructor_IsIdentity()
        {
            using var matrix = new Matrix();

            Assert.Equal(new[] { 1f, 0, 0, 1, 0, 0 }, matrix.Elements);
            Assert.True(matrix.IsIdentity);
            Assert.True(matrix.IsInvertible);
        }

        [Fact]
        public void ElementsConstructor_SetsElements()
        {
            using var matrix = new Matrix(1, 2, 3, 4, 5, 6);

            Assert.Equal(new[] { 1f, 2, 3, 4, 5, 6 }, matrix.Elements);
            Assert.Equal(5f, matrix.OffsetX);
            Assert.Equal(6f, matrix.OffsetY);
            Assert.False(matrix.IsIdentity);
        }

        [Fact]
        public void MatrixElements_RoundTrip()
        {
            var elements = new Matrix3x2(1, 2, 3, 4, 5, 6);
            using var matrix = new Matrix(elements);

            Assert.Equal(elements, matrix.MatrixElements);

            matrix.MatrixElements = Matrix3x2.CreateTranslation(7, 8);

            Assert.Equal(new[] { 1f, 0, 0, 1, 7, 8 }, matrix.Elements);
        }

        [Fact]
        public void Elements_ReturnsACopy()
        {
            using var matrix = new Matrix();

            matrix.Elements[4] = 10;

            Assert.True(matrix.IsIdentity);
        }

        [Fact]
        public void TransformPoints_AppliesElements()
        {
            using var matrix = new Matrix(1, 2, 3, 4, 5, 6);
            var points = new[] { new PointF(1, 1), new PointF(2, 0) };

            matrix.TransformPoints(points);

            Assert.Equal(new[] { new PointF(9, 12), new PointF(7, 10) }, points);
        }

        [Fact]
        public void Translate_MovesPoints()
        {
            using var matrix = new Matrix();

            matrix.Translate(3, -2);

            Assert.Equal(new PointF(4, -1), Transform(matrix, 1, 1));
        }

        [Fact]
        public void Scale_ScalesPoints()
        {
            using var matrix = new Matrix();

            matrix.Scale(2, -3);

            Assert.Equal(new PointF(2, -6), Transform(matrix, 1, 2));
        }

        [Fact]
        public void Prepend_AppliesNewOperationFirst()
        {
            using var matrix = new Matrix();
            matrix.Translate(10, 0);

            matrix.Scale(2, 2);

            Assert.Equal(new PointF(12, 2), Transform(matrix, 1, 1));
        }

        [Fact]
        public void Append_AppliesNewOperationLast()
        {
            using var matrix = new Matrix();
            matrix.Translate(10, 0);

            matrix.Scale(2, 2, MatrixOrder.Append);

            Assert.Equal(new PointF(22, 2), Transform(matrix, 1, 1));
        }

        [Fact]
        public void Rotate_IsClockwiseOnTheImage()
        {
            using var matrix = new Matrix();

            matrix.Rotate(90);

            Assert.Equal(new[] { 0f, 1, -1, 0, 0, 0 }, matrix.Elements);
            Assert.Equal(new PointF(0, 1), Transform(matrix, 1, 0));
            Assert.Equal(new PointF(-1, 0), Transform(matrix, 0, 1));
        }

        [Theory]
        [InlineData(180, -1, 0)]
        [InlineData(270, 0, -1)]
        [InlineData(-90, 0, -1)]
        [InlineData(360, 1, 0)]
        [InlineData(450, 0, 1)]
        public void Rotate_RightAngles_AreExact(float angle, float x, float y)
        {
            using var matrix = new Matrix();

            matrix.Rotate(angle);

            Assert.Equal(new PointF(x, y), Transform(matrix, 1, 0));
        }

        [Fact]
        public void Rotate_OtherAngles_UseSineAndCosine()
        {
            using var matrix = new Matrix();

            matrix.Rotate(30);

            var point = Transform(matrix, 2, 0);
            Assert.Equal(2 * Math.Cos(Math.PI / 6), point.X, 5);
            Assert.Equal(1, point.Y, 5);
        }

        [Fact]
        public void RotateAt_RotatesAboutThePoint()
        {
            using var matrix = new Matrix();

            matrix.RotateAt(90, new PointF(5, 5));

            Assert.Equal(new PointF(5, 6), Transform(matrix, 6, 5));
            Assert.Equal(new PointF(5, 5), Transform(matrix, 5, 5));
        }

        [Fact]
        public void RotateAt_Append_RotatesAfterExistingTransformation()
        {
            using var matrix = new Matrix();
            matrix.Translate(1, 0);

            matrix.RotateAt(90, new PointF(5, 5), MatrixOrder.Append);

            Assert.Equal(new PointF(5, 6), Transform(matrix, 5, 5));
        }

        [Fact]
        public void Shear_ShearsEachCoordinateByTheOther()
        {
            using var horizontal = new Matrix();
            using var vertical = new Matrix();

            horizontal.Shear(2, 0);
            vertical.Shear(0, 3);

            Assert.Equal(new PointF(3, 1), Transform(horizontal, 1, 1));
            Assert.Equal(new PointF(1, 4), Transform(vertical, 1, 1));
        }

        [Fact]
        public void Multiply_PrependsByDefault()
        {
            using var matrix = new Matrix();
            matrix.Translate(10, 0);
            using var scale = new Matrix(2, 0, 0, 2, 0, 0);

            matrix.Multiply(scale);

            Assert.Equal(new PointF(12, 2), Transform(matrix, 1, 1));
        }

        [Fact]
        public void Multiply_Append_AppliesOtherMatrixLast()
        {
            using var matrix = new Matrix();
            matrix.Translate(10, 0);
            using var scale = new Matrix(2, 0, 0, 2, 0, 0);

            matrix.Multiply(scale, MatrixOrder.Append);

            Assert.Equal(new PointF(22, 2), Transform(matrix, 1, 1));
        }

        [Fact]
        public void Multiply_ByItself_Squares()
        {
            using var matrix = new Matrix(2, 0, 0, 3, 1, 1);

            matrix.Multiply(matrix);

            Assert.Equal(new[] { 4f, 0, 0, 9, 3, 4 }, matrix.Elements);
        }

        [Fact]
        public void Invert_UndoesTheTransformation()
        {
            using var matrix = new Matrix();
            matrix.Translate(3, 4);
            matrix.Scale(2, 4);

            matrix.Invert();

            Assert.Equal(new[] { 0.5f, 0, 0, 0.25f, -1.5f, -1 }, matrix.Elements);
            Assert.Equal(new PointF(1, 1), Transform(matrix, 5, 8));
        }

        [Fact]
        public void Invert_RoundTripsPoints()
        {
            using var matrix = new Matrix(2, 1, -1, 3, 5, 7);
            using var inverse = (Matrix)matrix.Clone();

            inverse.Invert();

            var point = Transform(inverse, Transform(matrix, 3, -2).X, Transform(matrix, 3, -2).Y);
            Assert.Equal(3, point.X, 4);
            Assert.Equal(-2, point.Y, 4);
        }

        [Fact]
        public void Invert_SingularMatrix_Throws()
        {
            using var matrix = new Matrix();
            matrix.Scale(0, 1);

            Assert.False(matrix.IsInvertible);
            Assert.Throws<ArgumentException>(() => matrix.Invert());
            Assert.Equal(new[] { 0f, 0, 0, 1, 0, 0 }, matrix.Elements);
        }

        [Fact]
        public void Reset_RestoresIdentity()
        {
            using var matrix = new Matrix(1, 2, 3, 4, 5, 6);

            matrix.Reset();

            Assert.True(matrix.IsIdentity);
        }

        [Fact]
        public void TransformPoints_IntegerPoints_AreRounded()
        {
            using var matrix = new Matrix();
            matrix.Scale(0.5f, 0.5f);
            var points = new[] { new Point(3, 5), new Point(-3, 4) };

            matrix.TransformPoints(points);

            Assert.Equal(new[] { new Point(2, 3), new Point(-1, 2) }, points);
        }

        [Fact]
        public void TransformVectors_IgnoreTranslation()
        {
            using var matrix = new Matrix(2, 0, 0, 3, 10, 20);
            var vectors = new[] { new PointF(1, 1) };
            var intVectors = new[] { new Point(1, 1) };
            var legacy = new[] { new Point(1, 1) };

            matrix.TransformVectors(vectors);
            matrix.TransformVectors(intVectors);
            matrix.VectorTransformPoints(legacy);

            Assert.Equal(new PointF(2, 3), vectors[0]);
            Assert.Equal(new Point(2, 3), intVectors[0]);
            Assert.Equal(new Point(2, 3), legacy[0]);
        }

        [Fact]
        public void ParallelogramConstructor_MapsRectangleCorners()
        {
            var rect = new RectangleF(2, 3, 4, 2);
            var corners = new[] { new PointF(10, 10), new PointF(10, 14), new PointF(8, 10) };
            using var matrix = new Matrix(rect, corners);

            Assert.Equal(corners[0], Transform(matrix, 2, 3));
            Assert.Equal(corners[1], Transform(matrix, 6, 3));
            Assert.Equal(corners[2], Transform(matrix, 2, 5));
            Assert.Equal(new PointF(8, 14), Transform(matrix, 6, 5));
        }

        [Fact]
        public void ParallelogramConstructor_IntegerOverload_MapsRectangleCorners()
        {
            using var matrix = new Matrix(new Rectangle(0, 0, 10, 5), new[] { new Point(1, 2), new Point(21, 2), new Point(1, 7) });

            Assert.Equal(new[] { 2f, 0, 0, 1, 1, 2 }, matrix.Elements);
        }

        [Fact]
        public void ParallelogramConstructor_InvalidArguments_Throw()
        {
            var three = new[] { new PointF(0, 0), new PointF(1, 0), new PointF(0, 1) };

            Assert.Equal("plgpts", Assert.Throws<ArgumentNullException>(() => new Matrix(new RectangleF(0, 0, 1, 1), null!)).ParamName);
            Assert.Equal("plgpts", Assert.Throws<ArgumentNullException>(() => new Matrix(new Rectangle(0, 0, 1, 1), null!)).ParamName);
            Assert.Equal("plgpts", Assert.Throws<ArgumentException>(() => new Matrix(new RectangleF(0, 0, 1, 1), three[..2])).ParamName);
            Assert.Equal("rect", Assert.Throws<ArgumentException>(() => new Matrix(new RectangleF(0, 0, 0, 1), three)).ParamName);
        }

        [Fact]
        public void Clone_IsIndependent()
        {
            using var matrix = new Matrix(1, 2, 3, 4, 5, 6);

            using var clone = (Matrix)matrix.Clone();
            clone.Translate(1, 1);

            Assert.Equal(new[] { 1f, 2, 3, 4, 5, 6 }, matrix.Elements);
            Assert.NotEqual(matrix, clone);
        }

        [Fact]
        public void Equals_ComparesElements()
        {
            using var a = new Matrix(1, 2, 3, 4, 5, 6);
            using var b = new Matrix(1, 2, 3, 4, 5, 6);
            using var c = new Matrix(1, 2, 3, 4, 5, 7);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.False(a.Equals(c));
            Assert.False(a.Equals(null));
        }

        [Fact]
        public void InvalidOrder_Throws()
        {
            using var matrix = new Matrix();
            var order = (MatrixOrder)5;

            Assert.Throws<InvalidEnumArgumentException>(() => matrix.Translate(1, 1, order));
            Assert.Throws<InvalidEnumArgumentException>(() => matrix.Scale(1, 1, order));
            Assert.Throws<InvalidEnumArgumentException>(() => matrix.Rotate(1, order));
            Assert.Throws<InvalidEnumArgumentException>(() => matrix.RotateAt(1, PointF.Empty, order));
            Assert.Throws<InvalidEnumArgumentException>(() => matrix.Shear(1, 1, order));
            Assert.Throws<InvalidEnumArgumentException>(() => matrix.Multiply(new Matrix(), order));
            Assert.True(matrix.IsIdentity);
        }

        [Fact]
        public void NullArguments_Throw()
        {
            using var matrix = new Matrix();

            Assert.Equal("matrix", Assert.Throws<ArgumentNullException>(() => matrix.Multiply(null!)).ParamName);
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => matrix.TransformPoints((PointF[])null!)).ParamName);
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => matrix.TransformPoints((Point[])null!)).ParamName);
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => matrix.TransformVectors((PointF[])null!)).ParamName);
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => matrix.TransformVectors((Point[])null!)).ParamName);
        }

        private static PointF Transform(Matrix matrix, float x, float y)
        {
            var points = new[] { new PointF(x, y) };
            matrix.TransformPoints(points);
            return points[0];
        }
    }
}
