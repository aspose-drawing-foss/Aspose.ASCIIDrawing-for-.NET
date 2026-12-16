using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class RegionTests
    {
        private static readonly RectangleF InfiniteBounds = new(-4194304, -4194304, 8388608, 8388608);

        private static readonly Graphics G = Graphics.FromImage(new Bitmap(1, 1));

        [Fact]
        public void DefaultConstructor_IsInfinite()
        {
            using var region = new Region();

            Assert.True(region.IsInfinite(G));
            Assert.False(region.IsEmpty(G));
            Assert.Equal(InfiniteBounds, region.GetBounds(G));
            Assert.True(region.IsVisible(-1e6f, 1e6f));
        }

        [Fact]
        public void Rectangle_ContainsPointsOnItsTopLeftEdgesOnly()
        {
            using var region = new Region(new Rectangle(0, 0, 4, 4));

            Assert.Equal(new RectangleF(0, 0, 4, 4), region.GetBounds(G));
            Assert.True(region.IsVisible(0, 0));
            Assert.True(region.IsVisible(new PointF(3.9f, 3.9f)));
            Assert.False(region.IsVisible(new Point(4, 0)));
            Assert.False(region.IsVisible(0, 4));
            Assert.False(region.IsInfinite(G));
        }

        [Theory]
        [InlineData(0, 4)]
        [InlineData(4, 0)]
        [InlineData(-1, 4)]
        [InlineData(4, float.NaN)]
        public void Rectangle_WithoutPositiveSize_IsEmpty(float width, float height)
        {
            using var region = new Region(new RectangleF(1, 1, width, height));

            Assert.True(region.IsEmpty(G));
            Assert.Equal(RectangleF.Empty, region.GetBounds(G));
        }

        [Fact]
        public void Path_UsesItsFillMode()
        {
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, 6, 6));
            path.AddRectangle(new Rectangle(2, 2, 2, 2));

            using var alternate = new Region(path);
            path.FillMode = FillMode.Winding;
            using var winding = new Region(path);

            Assert.False(alternate.IsVisible(3, 3));
            Assert.True(alternate.IsVisible(1, 1));
            Assert.True(winding.IsVisible(3, 3));
        }

        [Fact]
        public void Path_LaterChangesDoNotAffectTheRegion()
        {
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, 2, 2));
            using var region = new Region(path);

            path.Reset();
            path.AddRectangle(new Rectangle(5, 5, 2, 2));

            Assert.True(region.IsVisible(1, 1));
            Assert.False(region.IsVisible(6, 6));
        }

        [Fact]
        public void Path_Ellipse_ContainsItsCenterButNotTheCorners()
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, 10, 6);
            using var region = new Region(path);

            Assert.True(region.IsVisible(5, 3));
            Assert.False(region.IsVisible(0.5f, 0.5f));
            Assert.Equal(new RectangleF(0, 0, 10, 6), region.GetBounds(G));
        }

        [Theory]
        [InlineData("Intersect", false, true, false)]
        [InlineData("Union", true, true, true)]
        [InlineData("Xor", true, false, true)]
        [InlineData("Exclude", true, false, false)]
        [InlineData("Complement", false, false, true)]
        public void Combinations_SelectTheRightParts(string operation, bool onlyFirst, bool both, bool onlySecond)
        {
            // The first rectangle covers x in [0, 5), the second [3, 8).
            using var region = new Region(new RectangleF(0, 0, 5, 1));
            var second = new RectangleF(3, 0, 5, 1);
            switch (operation)
            {
                case "Intersect": region.Intersect(second); break;
                case "Union": region.Union(second); break;
                case "Xor": region.Xor(second); break;
                case "Exclude": region.Exclude(second); break;
                case "Complement": region.Complement(second); break;
            }

            Assert.Equal(onlyFirst, region.IsVisible(1, 0.5f));
            Assert.Equal(both, region.IsVisible(4, 0.5f));
            Assert.Equal(onlySecond, region.IsVisible(6, 0.5f));
            Assert.False(region.IsVisible(9, 0.5f));
        }

        [Fact]
        public void CombiningWithEachKindOfOperand_Works()
        {
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(10, 0, 2, 2));
            using var other = new Region(new Rectangle(20, 0, 2, 2));
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            region.Union(new Rectangle(5, 0, 2, 2));
            region.Union(path);
            region.Union(other);

            Assert.True(region.IsVisible(1, 1));
            Assert.True(region.IsVisible(6, 1));
            Assert.True(region.IsVisible(11, 1));
            Assert.True(region.IsVisible(21, 1));
            Assert.False(region.IsVisible(15, 1));
        }

        [Fact]
        public void GetBounds_UnionAndIntersection_AreExactForRectangles()
        {
            using var union = new Region(new Rectangle(0, 0, 4, 4));
            using var intersection = new Region(new Rectangle(0, 0, 4, 4));

            union.Union(new Rectangle(2, 3, 5, 5));
            intersection.Intersect(new Rectangle(2, 3, 5, 5));

            Assert.Equal(RectangleF.FromLTRB(0, 0, 7, 8), union.GetBounds(G));
            Assert.Equal(RectangleF.FromLTRB(2, 3, 4, 4), intersection.GetBounds(G));
        }

        [Fact]
        public void Intersect_DisjointRegions_IsEmpty()
        {
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            region.Intersect(new Rectangle(5, 5, 2, 2));

            Assert.True(region.IsEmpty(G));
            Assert.Equal(RectangleF.Empty, region.GetBounds(G));
        }

        [Fact]
        public void Exclude_Everything_IsEmpty()
        {
            using var region = new Region(new Rectangle(1, 1, 2, 2));

            region.Exclude(new Rectangle(0, 0, 4, 4));

            Assert.True(region.IsEmpty(G));
            Assert.False(region.IsVisible(2, 2));
        }

        [Fact]
        public void Exclude_FromInfinite_LeavesAHole()
        {
            using var region = new Region();

            region.Exclude(new Rectangle(0, 0, 4, 4));

            Assert.False(region.IsInfinite(G));
            Assert.False(region.IsEmpty(G));
            Assert.False(region.IsVisible(2, 2));
            Assert.True(region.IsVisible(5, 2));
            Assert.True(region.IsVisible(-1000, -1000));
        }

        [Fact]
        public void IntersectWithInfinite_IsTheOtherRegion()
        {
            using var region = new Region();

            region.Intersect(new Rectangle(1, 2, 3, 4));

            Assert.Equal(new RectangleF(1, 2, 3, 4), region.GetBounds(G));
        }

        [Fact]
        public void MakeEmptyAndMakeInfinite_ReplaceTheRegion()
        {
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            region.MakeEmpty();
            Assert.True(region.IsEmpty(G));

            region.MakeInfinite();
            Assert.True(region.IsInfinite(G));
        }

        [Fact]
        public void IsEmpty_ConsidersPixelSamplePoints()
        {
            // Pixels are sampled half a pixel down and to the right of their centers, at x + 0.5 and y + 0.5.
            using var between = new Region(new RectangleF(0.6f, 0.6f, 0.8f, 0.8f));
            using var covering = new Region(new RectangleF(0.4f, 0.4f, 0.2f, 0.2f));
            using var bitmap = new Bitmap(1, 1);
            using var scaled = Graphics.FromImage(bitmap);
            scaled.ScaleTransform(10, 10);

            Assert.True(between.IsEmpty(G));
            Assert.False(covering.IsEmpty(G));
            Assert.False(between.IsEmpty(scaled));
        }

        [Fact]
        public void Translate_MovesTheRegion()
        {
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            region.Translate(3, 4);
            region.Translate(0.5f, 0);

            Assert.Equal(new RectangleF(3.5f, 4, 2, 2), region.GetBounds(G));
        }

        [Fact]
        public void Transform_MapsTheRegion()
        {
            using var region = new Region(new Rectangle(0, 0, 4, 2));
            using var matrix = new Matrix();
            matrix.Rotate(90);

            region.Transform(matrix);

            Assert.Equal(RectangleF.FromLTRB(-2, 0, 0, 4), region.GetBounds(G));
            Assert.True(region.IsVisible(-1, 3));
        }

        [Fact]
        public void TransformAndTranslate_KeepInfiniteRegionsInfinite()
        {
            using var region = new Region();
            using var matrix = new Matrix(2, 0, 0, 2, 5, 5);

            region.Transform(matrix);
            region.Translate(1, 1);

            Assert.True(region.IsInfinite(G));
        }

        [Fact]
        public void Clone_IsIndependent()
        {
            using var region = new Region(new Rectangle(0, 0, 2, 2));

            using var clone = region.Clone();
            clone.Union(new Rectangle(5, 0, 2, 2));

            Assert.False(region.IsVisible(6, 1));
            Assert.True(clone.IsVisible(6, 1));
        }

        [Fact]
        public void IsVisible_WithGraphics_IgnoresItsTransform()
        {
            using var region = new Region(new Rectangle(0, 0, 2, 2));
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.TranslateTransform(10, 10);

            Assert.True(region.IsVisible(1, 1, graphics));
            Assert.True(region.IsVisible(new Point(1, 1), null));
            Assert.True(region.IsVisible(new PointF(1, 1), graphics));
        }

        [Fact]
        public void NullArguments_Throw()
        {
            using var region = new Region();

            Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => new Region((GraphicsPath)null!)).ParamName);
            Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => region.Union((GraphicsPath)null!)).ParamName);
            Assert.Equal("region", Assert.Throws<ArgumentNullException>(() => region.Intersect((Region)null!)).ParamName);
            Assert.Equal("matrix", Assert.Throws<ArgumentNullException>(() => region.Transform(null!)).ParamName);
            Assert.Equal("g", Assert.Throws<ArgumentNullException>(() => region.GetBounds(null!)).ParamName);
            Assert.Equal("g", Assert.Throws<ArgumentNullException>(() => region.IsEmpty(null!)).ParamName);
            Assert.Equal("g", Assert.Throws<ArgumentNullException>(() => region.IsInfinite(null!)).ParamName);
        }
    }
}
