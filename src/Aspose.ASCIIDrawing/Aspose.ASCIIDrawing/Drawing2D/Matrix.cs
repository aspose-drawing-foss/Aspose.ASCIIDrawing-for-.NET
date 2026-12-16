using System.ComponentModel;
using System.Drawing;
using System.Numerics;

namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// A 3x2 affine transformation. A point (x, y) maps to (x * M11 + y * M21 + OffsetX, x * M12 + y * M22 + OffsetY).
    /// Operations are prepended by default: the new operation is applied to points before the existing transformation.
    /// </summary>
    public sealed class Matrix : ICloneable, IDisposable
    {
        private Matrix3x2 _matrix;

        /// <summary>
        /// Creates the identity transformation, which leaves points unchanged.
        /// </summary>
        public Matrix()
            : this(Matrix3x2.Identity)
        {
        }

        /// <summary>
        /// Creates a transformation from its elements; <paramref name="dx"/> and <paramref name="dy"/> are the offsets.
        /// </summary>
        public Matrix(float m11, float m12, float m21, float m22, float dx, float dy)
            : this(new Matrix3x2(m11, m12, m21, m22, dx, dy))
        {
        }

        /// <summary>
        /// Creates a transformation from a <see cref="Matrix3x2"/>, whose M31 and M32 are the offsets.
        /// </summary>
        public Matrix(Matrix3x2 matrix)
        {
            _matrix = matrix;
        }

        /// <summary>
        /// Creates the transformation that maps the rectangle onto a parallelogram, like
        /// <see cref="Matrix(RectangleF, PointF[])"/>.
        /// </summary>
        public Matrix(Rectangle rect, Point[] plgpts)
            : this((RectangleF)rect, ToPointF(plgpts))
        {
        }

        /// <summary>
        /// Creates the transformation that maps the rectangle onto the parallelogram whose upper-left, upper-right and
        /// lower-left corners are the three points.
        /// </summary>
        public Matrix(RectangleF rect, PointF[] plgpts)
        {
            ArgumentNullException.ThrowIfNull(plgpts);

            if (plgpts.Length != 3)
            {
                throw new ArgumentException("Exactly three points are required.", nameof(plgpts));
            }

            if (rect.Width == 0 || rect.Height == 0)
            {
                throw new ArgumentException("The rectangle must have a nonzero width and height.", nameof(rect));
            }

            double m11 = (plgpts[1].X - (double)plgpts[0].X) / rect.Width;
            double m12 = (plgpts[1].Y - (double)plgpts[0].Y) / rect.Width;
            double m21 = (plgpts[2].X - (double)plgpts[0].X) / rect.Height;
            double m22 = (plgpts[2].Y - (double)plgpts[0].Y) / rect.Height;
            _matrix = new Matrix3x2(
                (float)m11,
                (float)m12,
                (float)m21,
                (float)m22,
                (float)(plgpts[0].X - m11 * rect.X - m21 * rect.Y),
                (float)(plgpts[0].Y - m12 * rect.X - m22 * rect.Y));
        }

        /// <summary>
        /// The elements M11, M12, M21, M22, OffsetX and OffsetY, in that order.
        /// </summary>
        public float[] Elements => new[] { _matrix.M11, _matrix.M12, _matrix.M21, _matrix.M22, _matrix.M31, _matrix.M32 };

        /// <summary>
        /// The transformation as a <see cref="Matrix3x2"/>, whose M31 and M32 are the offsets.
        /// </summary>
        public Matrix3x2 MatrixElements
        {
            get => _matrix;
            set => _matrix = value;
        }

        /// <summary>
        /// The horizontal offset, added to the x coordinate.
        /// </summary>
        public float OffsetX => _matrix.M31;

        /// <summary>
        /// The vertical offset, added to the y coordinate.
        /// </summary>
        public float OffsetY => _matrix.M32;

        /// <summary>
        /// Whether the transformation leaves points unchanged.
        /// </summary>
        public bool IsIdentity => _matrix.IsIdentity;

        /// <summary>
        /// Whether the transformation can be inverted with <see cref="Invert"/>.
        /// </summary>
        public bool IsInvertible => Matrix3x2.Invert(_matrix, out _);

        /// <summary>
        /// Resets the transformation to the identity.
        /// </summary>
        public void Reset()
        {
            _matrix = Matrix3x2.Identity;
        }

        /// <summary>
        /// Replaces the matrix with its inverse. Throws <see cref="ArgumentException"/> if it is not invertible.
        /// </summary>
        public void Invert()
        {
            if (!Matrix3x2.Invert(_matrix, out var inverse))
            {
                throw new ArgumentException("The matrix is not invertible.");
            }

            _matrix = inverse;
        }

        /// <summary>
        /// Combines the transformation with another, prepending it: the other is applied to points first.
        /// </summary>
        public void Multiply(Matrix matrix)
        {
            Multiply(matrix, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Combines the transformation with another, in the given order.
        /// </summary>
        public void Multiply(Matrix matrix, MatrixOrder order)
        {
            ArgumentNullException.ThrowIfNull(matrix);
            Apply(matrix._matrix, order);
        }

        /// <summary>
        /// Prepends a translation by the offsets.
        /// </summary>
        public void Translate(float offsetX, float offsetY)
        {
            Translate(offsetX, offsetY, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Adds a translation by the offsets, in the given order.
        /// </summary>
        public void Translate(float offsetX, float offsetY, MatrixOrder order)
        {
            Apply(Matrix3x2.CreateTranslation(offsetX, offsetY), order);
        }

        /// <summary>
        /// Prepends a scaling by the factors.
        /// </summary>
        public void Scale(float scaleX, float scaleY)
        {
            Scale(scaleX, scaleY, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Adds a scaling by the factors, in the given order.
        /// </summary>
        public void Scale(float scaleX, float scaleY, MatrixOrder order)
        {
            Apply(Matrix3x2.CreateScale(scaleX, scaleY), order);
        }

        /// <summary>
        /// Prepends a rotation like <see cref="Rotate(float, MatrixOrder)"/>.
        /// </summary>
        public void Rotate(float angle)
        {
            Rotate(angle, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Rotates by the angle in degrees, clockwise on the image since its y-axis points down. Multiples of 90 degrees
        /// rotate exactly.
        /// </summary>
        public void Rotate(float angle, MatrixOrder order)
        {
            Apply(CreateRotation(angle), order);
        }

        /// <summary>
        /// Prepends a rotation about the point like <see cref="RotateAt(float, PointF, MatrixOrder)"/>.
        /// </summary>
        public void RotateAt(float angle, PointF point)
        {
            RotateAt(angle, point, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Rotates like <see cref="Rotate(float, MatrixOrder)"/>, but about the point instead of the origin.
        /// </summary>
        public void RotateAt(float angle, PointF point, MatrixOrder order)
        {
            Apply(Matrix3x2.CreateTranslation(-point.X, -point.Y) * CreateRotation(angle) * Matrix3x2.CreateTranslation(point.X, point.Y), order);
        }

        /// <summary>
        /// Prepends a shear like <see cref="Shear(float, float, MatrixOrder)"/>.
        /// </summary>
        public void Shear(float shearX, float shearY)
        {
            Shear(shearX, shearY, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Shears the x coordinate by <paramref name="shearX"/> times y and the y coordinate by <paramref name="shearY"/> times x.
        /// </summary>
        public void Shear(float shearX, float shearY, MatrixOrder order)
        {
            Apply(new Matrix3x2(1, shearY, shearX, 1, 0, 0), order);
        }

        /// <summary>
        /// Transforms the points in place.
        /// </summary>
        public void TransformPoints(PointF[] pts)
        {
            ArgumentNullException.ThrowIfNull(pts);

            for (int i = 0; i < pts.Length; i++)
            {
                pts[i] = TransformPoint(_matrix, pts[i]);
            }
        }

        /// <summary>
        /// Transforms the points, rounding the results to the nearest integers.
        /// </summary>
        public void TransformPoints(Point[] pts)
        {
            ArgumentNullException.ThrowIfNull(pts);

            for (int i = 0; i < pts.Length; i++)
            {
                pts[i] = Round(TransformPoint(_matrix, pts[i]));
            }
        }

        /// <summary>
        /// Transforms the points as vectors: they are scaled, rotated and sheared but not translated.
        /// </summary>
        public void TransformVectors(PointF[] pts)
        {
            ArgumentNullException.ThrowIfNull(pts);

            for (int i = 0; i < pts.Length; i++)
            {
                pts[i] = TransformVector(_matrix, pts[i]);
            }
        }

        /// <summary>
        /// Transforms the points as vectors, like <see cref="TransformVectors(PointF[])"/>, rounding the results to the
        /// nearest integers.
        /// </summary>
        public void TransformVectors(Point[] pts)
        {
            ArgumentNullException.ThrowIfNull(pts);

            for (int i = 0; i < pts.Length; i++)
            {
                pts[i] = Round(TransformVector(_matrix, pts[i]));
            }
        }

        /// <summary>
        /// The same as <see cref="TransformVectors(Point[])"/>.
        /// </summary>
        public void VectorTransformPoints(Point[] pts)
        {
            TransformVectors(pts);
        }

        /// <summary>
        /// Creates a copy of the transformation.
        /// </summary>
        public object Clone()
        {
            return new Matrix(_matrix);
        }

        /// <summary>
        /// Whether the object is a <see cref="Matrix"/> with the same elements.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Matrix other && _matrix == other._matrix;
        }

        /// <summary>
        /// Returns a hash code computed from the elements.
        /// </summary>
        public override int GetHashCode()
        {
            return _matrix.GetHashCode();
        }

        /// <summary>
        /// Does nothing: a matrix holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        internal static PointF TransformPoint(in Matrix3x2 matrix, PointF point)
        {
            return new PointF(
                (float)(point.X * (double)matrix.M11 + point.Y * (double)matrix.M21 + matrix.M31),
                (float)(point.X * (double)matrix.M12 + point.Y * (double)matrix.M22 + matrix.M32));
        }

        internal static Matrix3x2 CreateRotation(double degrees)
        {
            double angle = degrees % 360;
            if (angle < 0)
            {
                angle += 360;
            }

            // Exact for right angles, so rotated rectangles stay axis-aligned.
            (float cos, float sin) = angle switch
            {
                0 => (1f, 0f),
                90 => (0f, 1f),
                180 => (-1f, 0f),
                270 => (0f, -1f),
                _ => ((float)Math.Cos(angle * Math.PI / 180), (float)Math.Sin(angle * Math.PI / 180)),
            };

            return new Matrix3x2(cos, sin, -sin, cos, 0, 0);
        }

        private void Apply(Matrix3x2 operation, MatrixOrder order)
        {
            if (!Enum.IsDefined(order))
            {
                throw new InvalidEnumArgumentException(nameof(order), (int)order, typeof(MatrixOrder));
            }

            // Points are row vectors, so the matrix on the left is applied first.
            _matrix = order == MatrixOrder.Prepend ? operation * _matrix : _matrix * operation;
        }

        private static PointF TransformVector(in Matrix3x2 matrix, PointF vector)
        {
            return new PointF(
                (float)(vector.X * (double)matrix.M11 + vector.Y * (double)matrix.M21),
                (float)(vector.X * (double)matrix.M12 + vector.Y * (double)matrix.M22));
        }

        private static Point Round(PointF point)
        {
            return new Point((int)Math.Floor(point.X + 0.5), (int)Math.Floor(point.Y + 0.5));
        }

        private static PointF[] ToPointF(Point[] points)
        {
            ArgumentNullException.ThrowIfNull(points, "plgpts");
            return Array.ConvertAll(points, p => (PointF)p);
        }
    }
}
