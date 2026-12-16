using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// An area made of rectangles and paths combined with set operations, for example to clip drawing with
    /// <see cref="Graphics.SetClip(Region, CombineMode)"/>. A point is inside when it is inside the combined paths under their
    /// fill modes, with the rule of <see cref="Graphics.FillPath"/>, so clipping to a path keeps exactly the pixels filling it would paint.
    /// </summary>
    public sealed class Region : IDisposable
    {
        private RegionNode _node;

        /// <summary>
        /// Creates an infinite region.
        /// </summary>
        public Region()
            : this(RegionNode.Infinite)
        {
        }

        /// <summary>
        /// Creates a region covering the rectangle, like <see cref="Region(RectangleF)"/>.
        /// </summary>
        public Region(Rectangle rect)
            : this((RectangleF)rect)
        {
        }

        /// <summary>
        /// Creates a region covering the rectangle. A rectangle without a positive width and height gives an empty region.
        /// </summary>
        public Region(RectangleF rect)
            : this(RegionNode.FromRectangle(rect, Matrix3x2.Identity))
        {
        }

        /// <summary>
        /// Creates a region covering the area the path encloses under its fill mode, treating open figures as closed.
        /// Later changes to the path do not affect the region.
        /// </summary>
        public Region(GraphicsPath path)
            : this(RegionNode.FromPath(path ?? throw new ArgumentNullException(nameof(path)), Matrix3x2.Identity))
        {
        }

        internal Region(RegionNode node)
        {
            _node = node;
        }

        internal RegionNode Node => _node;

        /// <summary>
        /// Makes the region infinite, covering every point.
        /// </summary>
        public void MakeInfinite()
        {
            _node = RegionNode.Infinite;
        }

        /// <summary>
        /// Makes the region empty, covering no point.
        /// </summary>
        public void MakeEmpty()
        {
            _node = RegionNode.Empty;
        }

        /// <summary>
        /// Reduces this region to the part that is also inside the rectangle.
        /// </summary>
        public void Intersect(Rectangle rect) => Combine(CombineMode.Intersect, rect);

        /// <summary>
        /// Reduces this region to the part that is also inside the rectangle.
        /// </summary>
        public void Intersect(RectangleF rect) => Combine(CombineMode.Intersect, rect);

        /// <summary>
        /// Reduces this region to the part that is also inside the path.
        /// </summary>
        public void Intersect(GraphicsPath path) => Combine(CombineMode.Intersect, path);

        /// <summary>
        /// Reduces this region to the part that is also inside the other region.
        /// </summary>
        public void Intersect(Region region) => Combine(CombineMode.Intersect, region);

        /// <summary>
        /// Adds the rectangle's area to this region.
        /// </summary>
        public void Union(Rectangle rect) => Combine(CombineMode.Union, rect);

        /// <summary>
        /// Adds the rectangle's area to this region.
        /// </summary>
        public void Union(RectangleF rect) => Combine(CombineMode.Union, rect);

        /// <summary>
        /// Adds the path's area to this region.
        /// </summary>
        public void Union(GraphicsPath path) => Combine(CombineMode.Union, path);

        /// <summary>
        /// Adds the other region's area to this region.
        /// </summary>
        public void Union(Region region) => Combine(CombineMode.Union, region);

        /// <summary>
        /// Replaces this region with the area inside either it or the rectangle, but not both.
        /// </summary>
        public void Xor(Rectangle rect) => Combine(CombineMode.Xor, rect);

        /// <summary>
        /// Replaces this region with the area inside either it or the rectangle, but not both.
        /// </summary>
        public void Xor(RectangleF rect) => Combine(CombineMode.Xor, rect);

        /// <summary>
        /// Replaces this region with the area inside either it or the path, but not both.
        /// </summary>
        public void Xor(GraphicsPath path) => Combine(CombineMode.Xor, path);

        /// <summary>
        /// Replaces this region with the area inside either it or the other region, but not both.
        /// </summary>
        public void Xor(Region region) => Combine(CombineMode.Xor, region);

        /// <summary>
        /// Removes the rectangle's area from this region.
        /// </summary>
        public void Exclude(Rectangle rect) => Combine(CombineMode.Exclude, rect);

        /// <summary>
        /// Removes the rectangle's area from this region.
        /// </summary>
        public void Exclude(RectangleF rect) => Combine(CombineMode.Exclude, rect);

        /// <summary>
        /// Removes the path's area from this region.
        /// </summary>
        public void Exclude(GraphicsPath path) => Combine(CombineMode.Exclude, path);

        /// <summary>
        /// Removes the other region's area from this region.
        /// </summary>
        public void Exclude(Region region) => Combine(CombineMode.Exclude, region);

        /// <summary>
        /// Replaces this region with the part of the rectangle outside it.
        /// </summary>
        public void Complement(Rectangle rect) => Combine(CombineMode.Complement, rect);

        /// <summary>
        /// Replaces this region with the part of the rectangle outside it.
        /// </summary>
        public void Complement(RectangleF rect) => Combine(CombineMode.Complement, rect);

        /// <summary>
        /// Replaces this region with the part of the path outside it.
        /// </summary>
        public void Complement(GraphicsPath path) => Combine(CombineMode.Complement, path);

        /// <summary>
        /// Replaces this region with the part of the other region outside it.
        /// </summary>
        public void Complement(Region region) => Combine(CombineMode.Complement, region);

        /// <summary>
        /// Moves the region by the offsets.
        /// </summary>
        public void Translate(int dx, int dy)
        {
            Translate((float)dx, dy);
        }

        /// <summary>
        /// Moves the region by the offsets.
        /// </summary>
        public void Translate(float dx, float dy)
        {
            _node = _node.Transform(Matrix3x2.CreateTranslation(dx, dy));
        }

        /// <summary>
        /// Transforms the region. An infinite region stays infinite.
        /// </summary>
        public void Transform(Matrix matrix)
        {
            ArgumentNullException.ThrowIfNull(matrix);
            _node = _node.Transform(matrix.MatrixElements);
        }

        /// <summary>
        /// Gets a rectangle containing the region. It is exact for rectangles, paths and their intersections; parts removed by
        /// exclusion or xor do not shrink it. An empty region has empty bounds, and an infinite one reaches 4194304 units
        /// from the origin in every direction, as in GDI+.
        /// </summary>
        public RectangleF GetBounds(Graphics g)
        {
            ArgumentNullException.ThrowIfNull(g);
            return GetBounds(_node);
        }

        /// <summary>
        /// Tells whether the region covers no pixel when drawn through the graphics' world transformation: no pixel's sample
        /// point, half a pixel down and to the right of its center, lies inside.
        /// </summary>
        public bool IsEmpty(Graphics g)
        {
            ArgumentNullException.ThrowIfNull(g);
            return _node.Transform(g.TransformElements).CoversNoPixel();
        }

        /// <summary>
        /// Tells whether the region is infinite, as made by <see cref="Region()"/> or <see cref="MakeInfinite"/>.
        /// </summary>
        public bool IsInfinite(Graphics g)
        {
            ArgumentNullException.ThrowIfNull(g);
            return _node.IsInfinite;
        }

        /// <summary>
        /// Tells whether the point is inside the region.
        /// </summary>
        public bool IsVisible(Point point) => IsVisible((float)point.X, point.Y);

        /// <summary>
        /// Tells whether the point is inside the region.
        /// </summary>
        public bool IsVisible(PointF point) => IsVisible(point.X, point.Y);

        /// <summary>
        /// Tells whether the point is inside the region.
        /// </summary>
        public bool IsVisible(float x, float y) => _node.Contains(x, y);

        /// <summary>
        /// Tells whether the point is inside the region. The region and the point are both in world coordinates, so the
        /// graphics does not affect the result.
        /// </summary>
        public bool IsVisible(float x, float y, Graphics? g) => IsVisible(x, y);

        /// <summary>
        /// Tells whether the point is inside the region, like <see cref="IsVisible(float, float, Graphics?)"/>.
        /// </summary>
        public bool IsVisible(Point point, Graphics? g) => IsVisible(point);

        /// <summary>
        /// Tells whether the point is inside the region, like <see cref="IsVisible(float, float, Graphics?)"/>.
        /// </summary>
        public bool IsVisible(PointF point, Graphics? g) => IsVisible(point);

        /// <summary>
        /// Creates a copy of the region.
        /// </summary>
        public Region Clone()
        {
            return new Region(_node);
        }

        /// <summary>
        /// Does nothing: a region holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        internal static RectangleF GetBounds(RegionNode node)
        {
            if (node.Left > node.Right || node.Top > node.Bottom)
            {
                return RectangleF.Empty;
            }

            double extent = RegionNode.InfiniteExtent;
            return RectangleF.FromLTRB(
                (float)Math.Clamp(node.Left, -extent, extent),
                (float)Math.Clamp(node.Top, -extent, extent),
                (float)Math.Clamp(node.Right, -extent, extent),
                (float)Math.Clamp(node.Bottom, -extent, extent));
        }

        internal static void ValidateCombineMode(CombineMode mode, string paramName)
        {
            if (!Enum.IsDefined(mode))
            {
                throw new InvalidEnumArgumentException(paramName, (int)mode, typeof(CombineMode));
            }
        }

        private void Combine(CombineMode mode, RectangleF rect)
        {
            _node = RegionNode.Combine(_node, mode, RegionNode.FromRectangle(rect, Matrix3x2.Identity));
        }

        private void Combine(CombineMode mode, GraphicsPath path)
        {
            ArgumentNullException.ThrowIfNull(path);
            _node = RegionNode.Combine(_node, mode, RegionNode.FromPath(path, Matrix3x2.Identity));
        }

        private void Combine(CombineMode mode, Region region)
        {
            ArgumentNullException.ThrowIfNull(region);
            _node = RegionNode.Combine(_node, mode, region._node);
        }
    }
}
