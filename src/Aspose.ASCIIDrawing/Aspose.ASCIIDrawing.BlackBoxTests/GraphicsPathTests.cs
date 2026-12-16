using System.ComponentModel;
using System.Drawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class GraphicsPathTests
    {
        private const byte Start = (byte)PathPointType.Start;
        private const byte Line = (byte)PathPointType.Line;
        private const byte Bezier = (byte)PathPointType.Bezier;
        private const byte Close = (byte)PathPointType.CloseSubpath;

        [Fact]
        public void NewPath_IsEmpty()
        {
            using var path = new GraphicsPath();

            Assert.Equal(0, path.PointCount);
            Assert.Empty(path.PathPoints);
            Assert.Empty(path.PathTypes);
            Assert.Equal(FillMode.Alternate, path.FillMode);
            Assert.Equal(RectangleF.Empty, path.GetBounds());
        }

        [Fact]
        public void Constructor_FillMode_SetsFillMode()
        {
            using var path = new GraphicsPath(FillMode.Winding);

            Assert.Equal(FillMode.Winding, path.FillMode);
        }

        [Fact]
        public void FillMode_Invalid_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Throws<InvalidEnumArgumentException>(() => path.FillMode = (FillMode)2);
            Assert.Throws<InvalidEnumArgumentException>(() => new GraphicsPath((FillMode)(-1)));
        }

        [Fact]
        public void AddLine_StartsFigureThenConnects()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 5, 0);
            path.AddLine(5, 0, 5, 5);

            Assert.Equal(new[] { new PointF(0, 0), new PointF(5, 0), new PointF(5, 5) }, path.PathPoints);
            Assert.Equal(new[] { Start, Line, Line }, path.PathTypes);
        }

        [Fact]
        public void AddLine_DisjointLines_AreConnected()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 1, 0);
            path.AddLine(3, 3, 4, 4);

            Assert.Equal(new[] { Start, Line, Line, Line }, path.PathTypes);
        }

        [Fact]
        public void AddLine_AllOverloads_AddTheSamePoints()
        {
            using var fromFloats = new GraphicsPath();
            using var fromInts = new GraphicsPath();
            using var fromPoints = new GraphicsPath();
            using var fromPointFs = new GraphicsPath();

            fromFloats.AddLine(1f, 2f, 3f, 4f);
            fromInts.AddLine(1, 2, 3, 4);
            fromPoints.AddLine(new Point(1, 2), new Point(3, 4));
            fromPointFs.AddLine(new PointF(1, 2), new PointF(3, 4));

            Assert.Equal(fromFloats.PathPoints, fromInts.PathPoints);
            Assert.Equal(fromFloats.PathPoints, fromPoints.PathPoints);
            Assert.Equal(fromFloats.PathPoints, fromPointFs.PathPoints);
        }

        [Fact]
        public void AddLines_NullOrEmpty_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => path.AddLines((PointF[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => path.AddLines((Point[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddLines(Array.Empty<PointF>())).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddLines(Array.Empty<Point>())).ParamName);
        }

        [Fact]
        public void AddLines_RepeatedPoints_AreAddedOnce()
        {
            using var path = new GraphicsPath();

            path.AddLines(new[] { new Point(0, 0), new Point(0, 0), new Point(2, 0), new Point(2, 0) });

            Assert.Equal(new[] { new PointF(0, 0), new PointF(2, 0) }, path.PathPoints);
        }

        [Fact]
        public void StartFigure_NextLineStartsNewFigure()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 1, 0);
            path.StartFigure();
            path.AddLine(3, 3, 4, 4);

            Assert.Equal(new[] { Start, Line, Start, Line }, path.PathTypes);
        }

        [Fact]
        public void CloseFigure_MarksLastPointAndStartsNewFigure()
        {
            using var path = new GraphicsPath();

            path.AddLines(new[] { new Point(0, 0), new Point(4, 0), new Point(4, 4) });
            path.CloseFigure();
            path.AddLine(5, 5, 6, 6);

            Assert.Equal(new[] { Start, Line, (byte)(Line | Close), Start, Line }, path.PathTypes);
        }

        [Fact]
        public void CloseAllFigures_ClosesEveryFigure()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 1, 0);
            path.StartFigure();
            path.AddLine(3, 3, 4, 4);
            path.CloseAllFigures();

            Assert.Equal(new[] { Start, (byte)(Line | Close), Start, (byte)(Line | Close) }, path.PathTypes);
        }

        [Fact]
        public void AddRectangle_AddsClosedFigureClockwiseFromTopLeft()
        {
            using var path = new GraphicsPath();

            path.AddRectangle(new Rectangle(1, 2, 4, 3));

            Assert.Equal(new[] { new PointF(1, 2), new PointF(5, 2), new PointF(5, 5), new PointF(1, 5) }, path.PathPoints);
            Assert.Equal(new[] { Start, Line, Line, (byte)(Line | Close) }, path.PathTypes);
        }

        [Fact]
        public void AddRectangle_AlwaysStartsNewFigure()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 1, 0);
            path.AddRectangle(new RectangleF(1, 0, 2, 2));
            path.AddLine(7, 7, 8, 8);

            Assert.Equal(new[] { Start, Line, Start, Line, Line, (byte)(Line | Close), Start, Line }, path.PathTypes);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(3, 0)]
        public void AddRectangle_Empty_AddsNothing(int width, int height)
        {
            using var path = new GraphicsPath();

            path.AddRectangle(new Rectangle(1, 1, width, height));

            Assert.Equal(0, path.PointCount);
        }

        [Fact]
        public void AddRectangles_AddsEachRectangle()
        {
            using var path = new GraphicsPath();

            path.AddRectangles(new[] { new Rectangle(0, 0, 1, 1), new Rectangle(2, 2, 1, 1) });

            Assert.Equal(8, path.PointCount);
            Assert.Equal(Start, path.PathTypes[4]);
        }

        [Fact]
        public void AddRectangles_NullOrEmpty_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => path.AddRectangles((RectangleF[])null!)).ParamName);
            Assert.Equal("rects", Assert.Throws<ArgumentNullException>(() => path.AddRectangles((Rectangle[])null!)).ParamName);
            Assert.Equal("rects", Assert.Throws<ArgumentException>(() => path.AddRectangles(Array.Empty<RectangleF>())).ParamName);
        }

        [Fact]
        public void AddEllipse_AddsFourClosedBeziersClockwiseFromTheRight()
        {
            using var path = new GraphicsPath();

            path.AddEllipse(0, 0, 10, 6);

            var points = path.PathPoints;
            var types = path.PathTypes;
            Assert.Equal(13, points.Length);
            Assert.Equal(Start, types[0]);
            Assert.All(types[1..12], type => Assert.Equal(Bezier, type));
            Assert.Equal((byte)(Bezier | Close), types[12]);
            AssertPoint(new PointF(10, 3), points[0]);
            AssertPoint(new PointF(5, 6), points[3]);
            AssertPoint(new PointF(0, 3), points[6]);
            AssertPoint(new PointF(5, 0), points[9]);
            AssertPoint(new PointF(10, 3), points[12]);
        }

        [Fact]
        public void AddEllipse_AllOverloads_AddTheSamePoints()
        {
            using var fromFloats = new GraphicsPath();
            using var fromInts = new GraphicsPath();
            using var fromRectangle = new GraphicsPath();
            using var fromRectangleF = new GraphicsPath();

            fromFloats.AddEllipse(1f, 2f, 6f, 4f);
            fromInts.AddEllipse(1, 2, 6, 4);
            fromRectangle.AddEllipse(new Rectangle(1, 2, 6, 4));
            fromRectangleF.AddEllipse(new RectangleF(1, 2, 6, 4));

            Assert.Equal(fromFloats.PathPoints, fromInts.PathPoints);
            Assert.Equal(fromFloats.PathPoints, fromRectangle.PathPoints);
            Assert.Equal(fromFloats.PathPoints, fromRectangleF.PathPoints);
        }

        [Fact]
        public void AddArc_QuarterTurn_IsOneBezier()
        {
            using var path = new GraphicsPath();

            path.AddArc(0, 0, 10, 6, 0, 90);

            Assert.Equal(new[] { Start, Bezier, Bezier, Bezier }, path.PathTypes);
            AssertPoint(new PointF(10, 3), path.PathPoints[0]);
            AssertPoint(new PointF(5, 6), path.PathPoints[3]);
        }

        [Fact]
        public void AddArc_NegativeSweep_RunsCounterclockwise()
        {
            using var path = new GraphicsPath();

            path.AddArc(0, 0, 10, 6, 0, -90);

            AssertPoint(new PointF(5, 0), path.GetLastPoint());
        }

        [Fact]
        public void AddArc_AnglesAreMeasuredOnTheEllipseAsDrawn()
        {
            using var path = new GraphicsPath();

            path.AddArc(0, 0, 20, 10, 0, 45);

            // The point of the ellipse on the diagonal from its center (10, 5).
            double x = 10 / Math.Sqrt(5);
            AssertPoint(new PointF((float)(10 + x), (float)(5 + x)), path.GetLastPoint());
        }

        [Fact]
        public void AddArc_ContinuesCurrentFigure()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 10, 3);
            path.AddArc(0, 0, 10, 6, 0, 90);

            Assert.Equal(new[] { Start, Line, Bezier, Bezier, Bezier }, path.PathTypes);
        }

        [Fact]
        public void AddArc_SweepBeyondFullTurn_IsClampedToFullTurn()
        {
            using var full = new GraphicsPath();
            using var beyond = new GraphicsPath();

            full.AddArc(0, 0, 10, 6, 30, 360);
            beyond.AddArc(0, 0, 10, 6, 30, 720);

            Assert.Equal(full.PathPoints, beyond.PathPoints);
        }

        [Fact]
        public void AddPie_IsClosedFigureFromTheCenter()
        {
            using var path = new GraphicsPath();

            path.AddLine(20, 20, 21, 21);
            path.AddPie(0, 0, 10, 6, 0, 90);

            var types = path.PathTypes;
            Assert.Equal(new[] { Start, Line, Start, Line, Bezier, Bezier, (byte)(Bezier | Close) }, types);
            AssertPoint(new PointF(5, 3), path.PathPoints[2]);
            AssertPoint(new PointF(10, 3), path.PathPoints[3]);
        }

        [Fact]
        public void AddPolygon_AddsClosedFigure()
        {
            using var path = new GraphicsPath();

            path.AddLine(20, 20, 21, 21);
            path.AddPolygon(new[] { new Point(0, 0), new Point(4, 0), new Point(0, 4) });

            Assert.Equal(new[] { Start, Line, Start, Line, (byte)(Line | Close) }, path.PathTypes);
        }

        [Fact]
        public void AddPolygon_InvalidPoints_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => path.AddPolygon((PointF[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentNullException>(() => path.AddPolygon((Point[])null!)).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddPolygon(new PointF[2])).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddPolygon(new Point[2])).ParamName);
        }

        [Fact]
        public void AddBezier_AddsStartAndThreeBezierPoints()
        {
            using var path = new GraphicsPath();

            path.AddBezier(0, 0, 1, 2, 3, 4, 5, 6);

            Assert.Equal(new[] { new PointF(0, 0), new PointF(1, 2), new PointF(3, 4), new PointF(5, 6) }, path.PathPoints);
            Assert.Equal(new[] { Start, Bezier, Bezier, Bezier }, path.PathTypes);
        }

        [Fact]
        public void AddBezier_ControlPointsEqualToEndPoints_AreKept()
        {
            using var path = new GraphicsPath();

            path.AddBezier(new Point(0, 0), new Point(0, 0), new Point(5, 5), new Point(5, 5));

            Assert.Equal(4, path.PointCount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(6)]
        public void AddBeziers_WrongPointCount_Throws(int count)
        {
            using var path = new GraphicsPath();

            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddBeziers(new PointF[count])).ParamName);
            Assert.Equal("points", Assert.Throws<ArgumentException>(() => path.AddBeziers(new Point[count])).ParamName);
        }

        [Fact]
        public void AddBeziers_ConnectedCurves_ShareEndPoints()
        {
            using var path = new GraphicsPath();

            path.AddBeziers(new PointF[7]);

            Assert.Equal(new[] { Start, Bezier, Bezier, Bezier, Bezier, Bezier, Bezier }, path.PathTypes);
        }

        [Theory]
        [InlineData(true, new byte[] { 0, 1, 1, 1 })]
        [InlineData(false, new byte[] { 0, 1, 0, 1 })]
        public void AddPath_ConnectsOnlyWhenAsked(bool connect, byte[] expectedTypes)
        {
            using var path = new GraphicsPath();
            using var other = new GraphicsPath();
            path.AddLine(0, 0, 1, 0);
            other.AddLine(2, 0, 3, 0);

            path.AddPath(other, connect);

            Assert.Equal(expectedTypes, path.PathTypes);
            Assert.Equal(new[] { new PointF(0, 0), new PointF(1, 0), new PointF(2, 0), new PointF(3, 0) }, path.PathPoints);
        }

        [Fact]
        public void AddPath_ClosedFigure_IsNotConnected()
        {
            using var path = new GraphicsPath();
            using var other = new GraphicsPath();
            path.AddLine(0, 0, 1, 0);
            path.CloseFigure();
            other.AddLine(2, 0, 3, 0);

            path.AddPath(other, true);

            Assert.Equal(Start, path.PathTypes[2]);
        }

        [Fact]
        public void AddPath_ToItself_DuplicatesThePoints()
        {
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, 2, 2));

            path.AddPath(path, false);

            Assert.Equal(8, path.PointCount);
        }

        [Fact]
        public void AddPath_Null_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Equal("addingPath", Assert.Throws<ArgumentNullException>(() => path.AddPath(null!, false)).ParamName);
        }

        [Fact]
        public void GetLastPoint_ReturnsLastPoint()
        {
            using var path = new GraphicsPath();

            path.AddLine(0, 0, 3, 4);

            Assert.Equal(new PointF(3, 4), path.GetLastPoint());
        }

        [Fact]
        public void GetLastPoint_EmptyPath_Throws()
        {
            using var path = new GraphicsPath();

            Assert.Throws<ArgumentException>(() => path.GetLastPoint());
        }

        [Fact]
        public void GetBounds_Ellipse_IsItsBoundingRectangle()
        {
            using var path = new GraphicsPath();

            path.AddEllipse(2, 3, 16, 10);

            var bounds = path.GetBounds();
            Assert.Equal(2, bounds.X, 3);
            Assert.Equal(3, bounds.Y, 3);
            Assert.Equal(16, bounds.Width, 3);
            Assert.Equal(10, bounds.Height, 3);
        }

        [Fact]
        public void GetBounds_Bezier_FollowsTheCurveRatherThanItsControlPoints()
        {
            using var path = new GraphicsPath();

            path.AddBezier(0, 0, 0, 10, 10, 10, 10, 0);

            Assert.InRange(path.GetBounds().Height, 7.4f, 7.5f);
        }

        [Fact]
        public void IsVisible_DependsOnFillMode()
        {
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, 10, 10));
            path.AddRectangle(new Rectangle(3, 3, 4, 4));

            Assert.True(path.IsVisible(1, 1));
            Assert.False(path.IsVisible(5, 5));
            Assert.False(path.IsVisible(11, 5));

            path.FillMode = FillMode.Winding;

            Assert.True(path.IsVisible(5f, 5f));
            Assert.True(path.IsVisible(new Point(1, 1)));
            Assert.False(path.IsVisible(new PointF(11, 5)));
        }

        [Fact]
        public void IsVisible_OpenFigure_CountsAsClosed()
        {
            using var path = new GraphicsPath();

            path.AddLines(new[] { new Point(0, 0), new Point(10, 0), new Point(0, 10) });

            Assert.True(path.IsVisible(2, 2));
            Assert.False(path.IsVisible(8, 8));
        }

        [Fact]
        public void Reset_RemovesPointsAndRestoresFillMode()
        {
            using var path = new GraphicsPath(FillMode.Winding);
            path.AddLine(0, 0, 1, 1);

            path.Reset();
            path.AddLine(2, 2, 3, 3);

            Assert.Equal(FillMode.Alternate, path.FillMode);
            Assert.Equal(new[] { Start, Line }, path.PathTypes);
        }

        [Fact]
        public void Clone_IsIndependentCopy()
        {
            using var path = new GraphicsPath(FillMode.Winding);
            path.AddLine(0, 0, 1, 1);

            using var clone = (GraphicsPath)path.Clone();
            path.AddLine(2, 2, 3, 3);
            clone.AddLine(5, 5, 6, 6);

            Assert.Equal(FillMode.Winding, clone.FillMode);
            Assert.Equal(new[] { new PointF(0, 0), new PointF(1, 1), new PointF(5, 5), new PointF(6, 6) }, clone.PathPoints);
            Assert.Equal(new[] { new PointF(0, 0), new PointF(1, 1), new PointF(2, 2), new PointF(3, 3) }, path.PathPoints);
        }

        [Fact]
        public void PathPoints_ReturnsCopy()
        {
            using var path = new GraphicsPath();
            path.AddLine(0, 0, 1, 1);

            path.PathPoints[0] = new PointF(9, 9);
            path.PathTypes[0] = 42;

            Assert.Equal(new PointF(0, 0), path.PathPoints[0]);
            Assert.Equal(Start, path.PathTypes[0]);
        }

        [Fact]
        public void Constructor_PointsAndTypes_RoundTrips()
        {
            using var original = new GraphicsPath();
            original.AddLine(0, 0, 1, 1);
            original.AddEllipse(0, 0, 4, 4);

            using var copy = new GraphicsPath(original.PathPoints, original.PathTypes, FillMode.Winding);

            Assert.Equal(original.PathPoints, copy.PathPoints);
            Assert.Equal(original.PathTypes, copy.PathTypes);
            Assert.Equal(FillMode.Winding, copy.FillMode);
        }

        [Fact]
        public void Constructor_PointsAndTypes_OpenFigureContinues()
        {
            using var path = new GraphicsPath(new[] { new Point(0, 0), new Point(1, 0) }, new[] { Start, Line });

            path.AddLine(2, 0, 3, 0);

            Assert.Equal(new[] { Start, Line, Line, Line }, path.PathTypes);
        }

        [Fact]
        public void Constructor_InvalidPointsAndTypes_Throws()
        {
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => new GraphicsPath((PointF[])null!, new byte[0])).ParamName);
            Assert.Equal("pts", Assert.Throws<ArgumentNullException>(() => new GraphicsPath((Point[])null!, new byte[0])).ParamName);
            Assert.Equal("types", Assert.Throws<ArgumentNullException>(() => new GraphicsPath(new PointF[0], null!)).ParamName);
            Assert.Equal("types", Assert.Throws<ArgumentException>(() => new GraphicsPath(new PointF[2], new byte[1])).ParamName);
        }

        private static void AssertPoint(PointF expected, PointF actual)
        {
            Assert.Equal(expected.X, actual.X, 3);
            Assert.Equal(expected.Y, actual.Y, 3);
        }
    }
}
