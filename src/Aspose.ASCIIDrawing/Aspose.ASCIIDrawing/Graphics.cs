using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using Aspose.ASCIIDrawing.Drawing2D;
using Aspose.ASCIIDrawing.Text;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Draws lines, shapes, images and text on an <see cref="Image"/>. Coordinates are in pixels, with pixel centers at integer
    /// coordinates, and pass through the world transformation set with <see cref="Transform"/>.
    /// </summary>
    public sealed class Graphics : IDisposable
    {
        // The default miter limit of GDI+ pens: corners whose miter would reach farther than this many half widths are beveled.
        private const double MiterLimit = 10;

        // Used when no format is given; never handed out, so it stays unchanged.
        private static readonly StringFormat DefaultFormat = new();

        private readonly Image _image;

        // States pushed by Save, oldest first.
        private readonly List<(GraphicsState State, Matrix3x2 Transform, RegionNode Clip, Settings Settings)> _savedStates = new();

        private Settings _settings = Settings.Default;

        // Maps the coordinates passed to the drawing methods (world space) to pixels (device space).
        private Matrix3x2 _transform = Matrix3x2.Identity;

        // The clip region in device space, so later changes to the world transformation do not move it.
        private RegionNode _clip = RegionNode.Infinite;

        // Which pixels the clip lets through, row by row; null while it lets every pixel through. Computed when first needed.
        private bool[]? _clipMask;
        private bool _clipMaskIsCurrent = true;

        private Graphics(Image image)
        {
            _image = image;
        }

        /// <summary>
        /// Creates a graphics that draws on the image.
        /// </summary>
        public static Graphics FromImage(Image image)
        {
            ArgumentNullException.ThrowIfNull(image);
            return new Graphics(image);
        }

        /// <summary>
        /// The world transformation, applied to the coordinates of everything drawn. Pen widths grow with its scale; under
        /// a scale that differs between the axes, they grow by the geometric mean of the two. Getting returns a copy, and
        /// setting copies the matrix, so changing the matrix afterwards has no effect.
        /// </summary>
        public Matrix Transform
        {
            get => new Matrix(_transform);
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _transform = value.MatrixElements;
            }
        }

        /// <summary>
        /// The world transformation as a <see cref="Matrix3x2"/>, whose M31 and M32 are the offsets.
        /// </summary>
        public Matrix3x2 TransformElements
        {
            get => _transform;
            set => _transform = value;
        }

        /// <summary>
        /// Resets the world transformation to the identity.
        /// </summary>
        public void ResetTransform()
        {
            _transform = Matrix3x2.Identity;
        }

        /// <summary>
        /// Prepends a translation by the offsets to the world transformation.
        /// </summary>
        public void TranslateTransform(float dx, float dy)
        {
            TranslateTransform(dx, dy, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Adds a translation by the offsets to the world transformation, in the given order.
        /// </summary>
        public void TranslateTransform(float dx, float dy, MatrixOrder order)
        {
            UpdateTransform(m => m.Translate(dx, dy, order));
        }

        /// <summary>
        /// Prepends a scaling by the factors to the world transformation.
        /// </summary>
        public void ScaleTransform(float sx, float sy)
        {
            ScaleTransform(sx, sy, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Adds a scaling by the factors to the world transformation, in the given order.
        /// </summary>
        public void ScaleTransform(float sx, float sy, MatrixOrder order)
        {
            UpdateTransform(m => m.Scale(sx, sy, order));
        }

        /// <summary>
        /// Prepends a rotation like <see cref="RotateTransform(float, MatrixOrder)"/>.
        /// </summary>
        public void RotateTransform(float angle)
        {
            RotateTransform(angle, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Rotates the world transformation by the angle in degrees, clockwise on the image.
        /// </summary>
        public void RotateTransform(float angle, MatrixOrder order)
        {
            UpdateTransform(m => m.Rotate(angle, order));
        }

        /// <summary>
        /// Prepends the matrix to the world transformation: it is applied to coordinates first.
        /// </summary>
        public void MultiplyTransform(Matrix matrix)
        {
            MultiplyTransform(matrix, MatrixOrder.Prepend);
        }

        /// <summary>
        /// Combines the world transformation with the matrix, in the given order.
        /// </summary>
        public void MultiplyTransform(Matrix matrix, MatrixOrder order)
        {
            ArgumentNullException.ThrowIfNull(matrix);
            UpdateTransform(m => m.Multiply(matrix, order));
        }

        /// <summary>
        /// The clip region in world coordinates; drawing only paints pixels whose sample point, half a pixel down and to
        /// the right of the center, lies inside it. That is the rule of <see cref="FillPath(Brush, GraphicsPath)"/>, so for
        /// integer coordinates a rectangular clip keeps the pixels <see cref="FillRectangle(Brush, float, float, float, float)"/>
        /// would paint, and for fractional ones it can differ from it by a pixel. Infinite by default. The clip is kept in
        /// device space when it is set, so changing the world transformation afterwards does not move it. Getting returns a copy.
        /// </summary>
        public Region Clip
        {
            get => new Region(ToWorld(_clip));
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                SetClip(value, CombineMode.Replace);
            }
        }

        /// <summary>
        /// A rectangle containing the clip region, in world coordinates, as given by <see cref="Region.GetBounds(Graphics)"/>.
        /// </summary>
        public RectangleF ClipBounds => Region.GetBounds(ToWorld(_clip));

        /// <summary>
        /// A rectangle containing the part of the clip region that lies on the image, in world coordinates.
        /// </summary>
        public RectangleF VisibleClipBounds => Region.GetBounds(ToWorld(VisibleClip()));

        /// <summary>
        /// Whether the clip region covers no pixel, on the image or off it.
        /// </summary>
        public bool IsClipEmpty => _clip.CoversNoPixel();

        /// <summary>
        /// Whether the clip region covers no pixel of the image, so nothing can be drawn.
        /// </summary>
        public bool IsVisibleClipEmpty => VisibleClip().CoversNoPixel();

        /// <summary>
        /// Replaces the clip region with the rectangle, like <see cref="SetClip(RectangleF, CombineMode)"/>.
        /// </summary>
        public void SetClip(Rectangle rect)
        {
            SetClip((RectangleF)rect, CombineMode.Replace);
        }

        /// <summary>
        /// Replaces the clip region with the rectangle, like <see cref="SetClip(RectangleF, CombineMode)"/>.
        /// </summary>
        public void SetClip(RectangleF rect)
        {
            SetClip(rect, CombineMode.Replace);
        }

        /// <summary>
        /// Replaces the clip region with the path's area, like <see cref="SetClip(GraphicsPath, CombineMode)"/>.
        /// </summary>
        public void SetClip(GraphicsPath path)
        {
            SetClip(path, CombineMode.Replace);
        }

        /// <summary>
        /// Copies the clip region of another graphics, as pixels.
        /// </summary>
        public void SetClip(Graphics g)
        {
            SetClip(g, CombineMode.Replace);
        }

        /// <summary>
        /// Combines the clip region with the rectangle, like <see cref="SetClip(RectangleF, CombineMode)"/>.
        /// </summary>
        public void SetClip(Rectangle rect, CombineMode combineMode)
        {
            SetClip((RectangleF)rect, combineMode);
        }

        /// <summary>
        /// Combines the clip region with the rectangle, given in world coordinates. A rectangle without a positive width and
        /// height covers nothing.
        /// </summary>
        public void SetClip(RectangleF rect, CombineMode combineMode)
        {
            Region.ValidateCombineMode(combineMode, nameof(combineMode));
            CombineClip(combineMode, RegionNode.FromRectangle(rect, _transform));
        }

        /// <summary>
        /// Combines the clip region with the area the path encloses under its fill mode, given in world coordinates.
        /// </summary>
        public void SetClip(GraphicsPath path, CombineMode combineMode)
        {
            ArgumentNullException.ThrowIfNull(path);
            Region.ValidateCombineMode(combineMode, nameof(combineMode));
            CombineClip(combineMode, RegionNode.FromPath(path, _transform));
        }

        /// <summary>
        /// Combines the clip region with the region, given in world coordinates.
        /// </summary>
        public void SetClip(Region region, CombineMode combineMode)
        {
            ArgumentNullException.ThrowIfNull(region);
            Region.ValidateCombineMode(combineMode, nameof(combineMode));
            CombineClip(combineMode, region.Node.Transform(_transform));
        }

        /// <summary>
        /// Combines the clip region with the clip region of another graphics, as pixels.
        /// </summary>
        public void SetClip(Graphics g, CombineMode combineMode)
        {
            ArgumentNullException.ThrowIfNull(g);
            Region.ValidateCombineMode(combineMode, nameof(combineMode));
            CombineClip(combineMode, g._clip);
        }

        /// <summary>
        /// Reduces the clip region to the part inside the rectangle, given in world coordinates.
        /// </summary>
        public void IntersectClip(Rectangle rect)
        {
            SetClip((RectangleF)rect, CombineMode.Intersect);
        }

        /// <summary>
        /// Reduces the clip region to the part inside the rectangle, given in world coordinates.
        /// </summary>
        public void IntersectClip(RectangleF rect)
        {
            SetClip(rect, CombineMode.Intersect);
        }

        /// <summary>
        /// Reduces the clip region to the part inside the region, given in world coordinates.
        /// </summary>
        public void IntersectClip(Region region)
        {
            SetClip(region, CombineMode.Intersect);
        }

        /// <summary>
        /// Removes the rectangle, given in world coordinates, from the clip region.
        /// </summary>
        public void ExcludeClip(Rectangle rect)
        {
            SetClip((RectangleF)rect, CombineMode.Exclude);
        }

        /// <summary>
        /// Removes the region, given in world coordinates, from the clip region.
        /// </summary>
        public void ExcludeClip(Region region)
        {
            SetClip(region, CombineMode.Exclude);
        }

        /// <summary>
        /// Makes the clip region infinite, so drawing is no longer limited.
        /// </summary>
        public void ResetClip()
        {
            SetDeviceClip(RegionNode.Infinite);
        }

        /// <summary>
        /// Moves the clip region like <see cref="TranslateClip(float, float)"/>.
        /// </summary>
        public void TranslateClip(int dx, int dy)
        {
            TranslateClip((float)dx, dy);
        }

        /// <summary>
        /// Moves the clip region by the offset, given in world units.
        /// </summary>
        public void TranslateClip(float dx, float dy)
        {
            var offset = Vector2.TransformNormal(new Vector2(dx, dy), _transform);
            SetDeviceClip(_clip.Transform(Matrix3x2.CreateTranslation(offset)));
        }

        /// <summary>
        /// Tells whether the point lies on the image and inside the clip region, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(Point point)
        {
            return IsVisible((float)point.X, point.Y);
        }

        /// <summary>
        /// Tells whether the point lies on the image and inside the clip region, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(PointF point)
        {
            return IsVisible(point.X, point.Y);
        }

        /// <summary>
        /// Tells whether the point lies on the image and inside the clip region, like <see cref="IsVisible(float, float)"/>.
        /// </summary>
        public bool IsVisible(int x, int y)
        {
            return IsVisible((float)x, y);
        }

        /// <summary>
        /// Tells whether the point, in world coordinates, lies on the image and inside the clip region.
        /// </summary>
        public bool IsVisible(float x, float y)
        {
            var (deviceX, deviceY) = ToDevice(x, y);
            return deviceX >= 0 && deviceX < _image.Width && deviceY >= 0 && deviceY < _image.Height && _clip.Contains(deviceX, deviceY);
        }

        /// <summary>
        /// Tells whether any pixel of the rectangle can be drawn, like <see cref="IsVisible(RectangleF)"/>.
        /// </summary>
        public bool IsVisible(Rectangle rect)
        {
            return IsVisible((RectangleF)rect);
        }

        /// <summary>
        /// Tells whether any pixel of the rectangle can be drawn, like <see cref="IsVisible(RectangleF)"/>.
        /// </summary>
        public bool IsVisible(int x, int y, int width, int height)
        {
            return IsVisible(new RectangleF(x, y, width, height));
        }

        /// <summary>
        /// Tells whether any pixel of the rectangle can be drawn, like <see cref="IsVisible(RectangleF)"/>.
        /// </summary>
        public bool IsVisible(float x, float y, float width, float height)
        {
            return IsVisible(new RectangleF(x, y, width, height));
        }

        /// <summary>
        /// Tells whether <see cref="FillRectangle(Brush, RectangleF)"/> would paint any pixel of the rectangle, given the
        /// image and the clip region.
        /// </summary>
        public bool IsVisible(RectangleF rect)
        {
            var pixels = new HashSet<(int X, int Y)>();
            RasterizeRectangleAreas(pixels, new[] { rect });
            var mask = GetClipMask();
            return pixels.Any(p => mask == null || mask[p.Y * _image.Width + p.X]);
        }

        /// <summary>
        /// The pixel where the 8 by 8 patterns of <see cref="HatchBrush"/> start; the world transformation does not move them.
        /// </summary>
        public Point RenderingOrigin
        {
            get => _settings.RenderingOrigin;
            set => _settings = _settings with { RenderingOrigin = value };
        }

        /// <summary>
        /// How drawn colors combine with the image: blended over it (the default) or replacing it.
        /// </summary>
        public CompositingMode CompositingMode
        {
            get => _settings.CompositingMode;
            set => _settings = _settings with { CompositingMode = ValidateEnum(value) };
        }

        /// <summary>
        /// Accepted for compatibility; it does not affect drawing. Reads back as GDI+ reports it: <see cref="SmoothingMode.Default"/>
        /// and <see cref="SmoothingMode.HighSpeed"/> as <see cref="SmoothingMode.None"/>, <see cref="SmoothingMode.HighQuality"/>
        /// as <see cref="SmoothingMode.AntiAlias"/>. <see cref="SmoothingMode.Invalid"/> cannot be set.
        /// </summary>
        public SmoothingMode SmoothingMode
        {
            get => _settings.SmoothingMode;
            set
            {
                ValidateQuality(value, SmoothingMode.Invalid);
                _settings = _settings with
                {
                    SmoothingMode = value switch
                    {
                        SmoothingMode.Default or SmoothingMode.HighSpeed => SmoothingMode.None,
                        SmoothingMode.HighQuality => SmoothingMode.AntiAlias,
                        _ => value,
                    },
                };
            }
        }

        /// <summary>
        /// Accepted for compatibility; images are always scaled by taking the nearest pixel. Reads back as GDI+ reports it:
        /// <see cref="InterpolationMode.Default"/> and <see cref="InterpolationMode.Low"/> as <see cref="InterpolationMode.Bilinear"/>,
        /// <see cref="InterpolationMode.High"/> as <see cref="InterpolationMode.HighQualityBicubic"/>. <see cref="InterpolationMode.Invalid"/>
        /// cannot be set.
        /// </summary>
        public InterpolationMode InterpolationMode
        {
            get => _settings.InterpolationMode;
            set
            {
                ValidateQuality(value, InterpolationMode.Invalid);
                _settings = _settings with
                {
                    InterpolationMode = value switch
                    {
                        InterpolationMode.Default or InterpolationMode.Low => InterpolationMode.Bilinear,
                        InterpolationMode.High => InterpolationMode.HighQualityBicubic,
                        _ => value,
                    },
                };
            }
        }

        /// <summary>
        /// Accepted for compatibility; it does not affect drawing. <see cref="PixelOffsetMode.Invalid"/> cannot be set.
        /// </summary>
        public PixelOffsetMode PixelOffsetMode
        {
            get => _settings.PixelOffsetMode;
            set
            {
                ValidateQuality(value, PixelOffsetMode.Invalid);
                _settings = _settings with { PixelOffsetMode = value };
            }
        }

        /// <summary>
        /// Accepted for compatibility; it does not affect drawing. <see cref="CompositingQuality.Invalid"/> cannot be set.
        /// </summary>
        public CompositingQuality CompositingQuality
        {
            get => _settings.CompositingQuality;
            set
            {
                ValidateQuality(value, CompositingQuality.Invalid);
                _settings = _settings with { CompositingQuality = value };
            }
        }

        /// <summary>
        /// Accepted for compatibility; it does not affect drawing.
        /// </summary>
        public TextRenderingHint TextRenderingHint
        {
            get => _settings.TextRenderingHint;
            set => _settings = _settings with { TextRenderingHint = ValidateEnum(value) };
        }

        /// <summary>
        /// Accepted for compatibility; it does not affect drawing. It must be from 0 to 12, and is 4 by default.
        /// </summary>
        public int TextContrast
        {
            get => _settings.TextContrast;
            set
            {
                if (value < 0 || value > 12)
                {
                    throw new ArgumentException("Text contrast must be from 0 to 12.", nameof(value));
                }

                _settings = _settings with { TextContrast = value };
            }
        }

        /// <summary>
        /// Accepted for compatibility; coordinates are always in pixels, whatever the unit. <see cref="GraphicsUnit.World"/>
        /// cannot be set, as in GDI+.
        /// </summary>
        public GraphicsUnit PageUnit
        {
            get => _settings.PageUnit;
            set
            {
                ValidateEnum(value);
                if (value == GraphicsUnit.World)
                {
                    throw new ArgumentException("The page unit cannot be World.", nameof(value));
                }

                _settings = _settings with { PageUnit = value };
            }
        }

        /// <summary>
        /// Accepted for compatibility; coordinates are always in pixels, whatever the scale. It must be positive and at most 1E9.
        /// </summary>
        public float PageScale
        {
            get => _settings.PageScale;
            set
            {
                if (!(value > 0 && value <= 1e9f))
                {
                    throw new ArgumentException("The page scale must be greater than 0 and at most 1E9.", nameof(value));
                }

                _settings = _settings with { PageScale = value };
            }
        }

        /// <summary>
        /// 96, the resolution GDI+ assumes for images without one.
        /// </summary>
        public float DpiX => Image.DefaultResolution;

        /// <summary>
        /// 96, the resolution GDI+ assumes for images without one.
        /// </summary>
        public float DpiY => Image.DefaultResolution;

        /// <summary>
        /// Does nothing: drawing happens at once.
        /// </summary>
        public void Flush()
        {
        }

        /// <summary>
        /// Does nothing: drawing happens at once.
        /// </summary>
        public void Flush(FlushIntention intention)
        {
        }

        /// <summary>
        /// Saves the current state (the world transformation, the clip region, the rendering origin, the compositing mode
        /// and the quality, text and page settings), to be brought back by <see cref="Restore(GraphicsState)"/>.
        /// </summary>
        public GraphicsState Save()
        {
            var state = new GraphicsState();
            _savedStates.Add((state, _transform, _clip, _settings));
            return state;
        }

        /// <summary>
        /// Brings back the state saved as <paramref name="gstate"/> and discards it along with every state saved after it.
        /// States that were already discarded are ignored.
        /// </summary>
        public void Restore(GraphicsState gstate)
        {
            ArgumentNullException.ThrowIfNull(gstate);

            int index = _savedStates.FindIndex(s => s.State == gstate);
            if (index < 0)
            {
                return;
            }

            _transform = _savedStates[index].Transform;
            SetDeviceClip(_savedStates[index].Clip);
            _settings = _savedStates[index].Settings;
            _savedStates.RemoveRange(index, _savedStates.Count - index);
        }

        /// <summary>
        /// Sets every pixel inside the clip region to the color, without blending, and erases any text drawn on them.
        /// </summary>
        public void Clear(Color color)
        {
            var mask = GetClipMask();
            for (int y = 0; y < _image.Height; y++)
            {
                for (int x = 0; x < _image.Width; x++)
                {
                    if (mask == null || mask[y * _image.Width + x])
                    {
                        _image.SetPixelCore(x, y, color);
                    }
                }
            }
        }

        /// <summary>
        /// Draws a line between two points, like <see cref="DrawLine(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawLine(Pen pen, int x1, int y1, int x2, int y2)
        {
            DrawLine(pen, (float)x1, y1, x2, y2);
        }

        /// <summary>
        /// Draws a line between two points, like <see cref="DrawLine(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawLine(Pen pen, Point pt1, Point pt2)
        {
            DrawLine(pen, (float)pt1.X, pt1.Y, pt2.X, pt2.Y);
        }

        /// <summary>
        /// Draws a line between two points, like <see cref="DrawLine(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawLine(Pen pen, PointF pt1, PointF pt2)
        {
            DrawLine(pen, pt1.X, pt1.Y, pt2.X, pt2.Y);
        }

        /// <summary>
        /// Draws a line between two points. Pixel centers lie at integer coordinates and both end points are drawn.
        /// </summary>
        public void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
        {
            ArgumentNullException.ThrowIfNull(pen);

            var pixels = new HashSet<(int X, int Y)>();
            var style = GetStrokeStyle(pen);
            if (style.IsPlain)
            {
                RasterizeDeviceLine(pixels, style.Width, x1, y1, x2, y2);
            }
            else
            {
                StrokeFigure(pixels, style, new List<(double X, double Y)> { ToDevice(x1, y1), ToDevice(x2, y2) }, false);
            }

            Paint(pixels, pen.Color);
        }

        /// <summary>
        /// Draws connected line segments, like <see cref="DrawLines(Pen, PointF[])"/>.
        /// </summary>
        public void DrawLines(Pen pen, Point[] points)
        {
            ArgumentNullException.ThrowIfNull(points);
            DrawLines(pen, Array.ConvertAll(points, p => (PointF)p));
        }

        /// <summary>
        /// Draws a series of connected line segments as one open line, like an open figure of
        /// <see cref="DrawPath(Pen, GraphicsPath)"/>: thick pens join the corners. Pixels shared by adjacent segments are
        /// painted once, so semi-transparent pens do not darken the joints. Points that are not finite leave nothing drawn.
        /// </summary>
        public void DrawLines(Pen pen, PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(pen);
            ArgumentNullException.ThrowIfNull(points);

            if (points.Length < 2)
            {
                throw new ArgumentException("At least two points are required.", nameof(points));
            }

            var pixels = new HashSet<(int X, int Y)>();
            StrokeFigure(pixels, GetStrokeStyle(pen), points.Select(p => ToDevice(p.X, p.Y)).ToList(), false);
            Paint(pixels, pen.Color);
        }

        /// <summary>
        /// Draws the outline of the rectangle, like <see cref="DrawRectangle(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawRectangle(Pen pen, Rectangle rect)
        {
            DrawRectangle(pen, (float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the outline of the rectangle, like <see cref="DrawRectangle(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawRectangle(Pen pen, RectangleF rect)
        {
            DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the outline of the rectangle, like <see cref="DrawRectangle(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawRectangle(Pen pen, int x, int y, int width, int height)
        {
            DrawRectangle(pen, (float)x, y, width, height);
        }

        /// <summary>
        /// Draws the outline of the rectangle. The outline passes through the pixel centers on the rectangle's edges, so with a
        /// one-pixel pen, integer coordinates and no world transformation it runs from pixel (x, y) to pixel (x + width, y + height),
        /// both corners included.
        /// </summary>
        public void DrawRectangle(Pen pen, float x, float y, float width, float height)
        {
            DrawRectangles(pen, new[] { new RectangleF(x, y, width, height) });
        }

        /// <summary>
        /// Draws the outlines of a series of rectangles, like <see cref="DrawRectangles(Pen, RectangleF[])"/>.
        /// </summary>
        public void DrawRectangles(Pen pen, Rectangle[] rects)
        {
            ArgumentNullException.ThrowIfNull(rects);
            DrawRectangles(pen, Array.ConvertAll(rects, r => (RectangleF)r));
        }

        /// <summary>
        /// Draws the outlines of a series of rectangles. Pixels shared by several outlines are painted once.
        /// </summary>
        public void DrawRectangles(Pen pen, RectangleF[] rects)
        {
            ArgumentNullException.ThrowIfNull(pen);
            ArgumentNullException.ThrowIfNull(rects);

            var pixels = new HashSet<(int X, int Y)>();
            var style = GetStrokeStyle(pen);
            float width = style.Width;
            double halfWidth = Math.Max(width, 1) / 2.0;
            foreach (var rect in rects)
            {
                if (!IsDrawable(rect.X, rect.Y, rect.Width, rect.Height))
                {
                    continue;
                }

                if (IsRectilinear() && style.IsPlain)
                {
                    var (x, y, w, h) = ToDevice(rect);
                    RasterizeRectangleOutline(pixels, halfWidth, x, y, w, h);
                }
                else
                {
                    var figure = ToDeviceFigure(rect);
                    StrokeFigure(pixels, style, figure.Points, figure.IsClosed);
                }
            }

            Paint(pixels, pen.Color);
        }

        /// <summary>
        /// Fills the interior of the rectangle, like <see cref="FillRectangle(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillRectangle(Brush brush, Rectangle rect)
        {
            FillRectangle(brush, (float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Fills the interior of the rectangle, like <see cref="FillRectangle(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillRectangle(Brush brush, RectangleF rect)
        {
            FillRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Fills the interior of the rectangle, like <see cref="FillRectangle(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillRectangle(Brush brush, int x, int y, int width, int height)
        {
            FillRectangle(brush, (float)x, y, width, height);
        }

        /// <summary>
        /// Fills the interior of the rectangle, choosing pixels like <see cref="FillPath(Brush, GraphicsPath)"/>: for integer
        /// coordinates and no world transformation, the width by height pixels with (x, y) at the top left.
        /// </summary>
        public void FillRectangle(Brush brush, float x, float y, float width, float height)
        {
            FillRectangles(brush, new[] { new RectangleF(x, y, width, height) });
        }

        /// <summary>
        /// Fills the interiors of a series of rectangles, like <see cref="FillRectangles(Brush, RectangleF[])"/>.
        /// </summary>
        public void FillRectangles(Brush brush, Rectangle[] rects)
        {
            ArgumentNullException.ThrowIfNull(rects);
            FillRectangles(brush, Array.ConvertAll(rects, r => (RectangleF)r));
        }

        /// <summary>
        /// Fills the interiors of a series of rectangles, each like <see cref="FillRectangle(Brush, float, float, float, float)"/>.
        /// Pixels covered by several rectangles are painted once.
        /// </summary>
        public void FillRectangles(Brush brush, RectangleF[] rects)
        {
            ArgumentNullException.ThrowIfNull(brush);
            ArgumentNullException.ThrowIfNull(rects);

            var pixels = new HashSet<(int X, int Y)>();
            RasterizeRectangleAreas(pixels, rects);
            Paint(pixels, brush);
        }

        private void RasterizeRectangleAreas(HashSet<(int X, int Y)> pixels, RectangleF[] rects)
        {
            var figures = new List<GraphicsPath.Figure>();
            foreach (var rect in rects)
            {
                if (!IsDrawable(rect.X, rect.Y, rect.Width, rect.Height))
                {
                    continue;
                }

                if (IsRectilinear())
                {
                    var (x, y, w, h) = ToDevice(rect);
                    if (IsDrawable(x, y, w, h))
                    {
                        AddArea(pixels, x, x + w, y, y + h);
                    }
                }
                else
                {
                    figures.Add(ToDeviceFigure(rect));
                }
            }

            // The rectangles all wind the same way, so under the winding rule overlaps stay filled.
            RasterizePathArea(pixels, figures, FillMode.Winding);
        }

        /// <summary>
        /// Draws the outline of the ellipse, like <see cref="DrawEllipse(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawEllipse(Pen pen, Rectangle rect)
        {
            DrawEllipse(pen, (float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the outline of the ellipse, like <see cref="DrawEllipse(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawEllipse(Pen pen, RectangleF rect)
        {
            DrawEllipse(pen, rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the outline of the ellipse, like <see cref="DrawEllipse(Pen, float, float, float, float)"/>.
        /// </summary>
        public void DrawEllipse(Pen pen, int x, int y, int width, int height)
        {
            DrawEllipse(pen, (float)x, y, width, height);
        }

        /// <summary>
        /// Draws the outline of the ellipse that fits the bounding rectangle. Like <see cref="DrawRectangle(Pen, float, float, float, float)"/>,
        /// the outline passes through the pixel centers on the rectangle's edges. The outline is symmetric about the ellipse's center.
        /// </summary>
        public void DrawEllipse(Pen pen, float x, float y, float width, float height)
        {
            ArgumentNullException.ThrowIfNull(pen);

            if (!IsDrawable(x, y, width, height))
            {
                return;
            }

            var pixels = new HashSet<(int X, int Y)>();
            var style = GetStrokeStyle(pen);
            float penWidth = style.Width;
            if (!IsRectilinear() || !style.IsPlain)
            {
                // Rotated or sheared, the ellipse is no longer aligned with the pixel grid, and dashes need its length, so it
                // is drawn as a curve.
                using var path = new GraphicsPath();
                path.AddEllipse(x, y, width, height);
                foreach (var figure in path.Flatten(_transform))
                {
                    StrokeFigure(pixels, style, figure.Points, figure.IsClosed);
                }
            }
            else
            {
                var (dx, dy, dw, dh) = ToDevice(new RectangleF(x, y, width, height));
                if (!IsDrawable(dx, dy, dw, dh))
                {
                    return;
                }

                if (penWidth > 1)
                {
                    RasterizeThickEllipseOutline(pixels, penWidth / 2.0, dx, dy, dw, dh);
                }
                else
                {
                    RasterizeThinEllipseOutline(pixels, dx, dy, dw, dh);
                }
            }

            Paint(pixels, pen.Color);
        }

        /// <summary>
        /// Fills the interior of the ellipse, like <see cref="FillEllipse(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillEllipse(Brush brush, Rectangle rect)
        {
            FillEllipse(brush, (float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Fills the interior of the ellipse, like <see cref="FillEllipse(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillEllipse(Brush brush, RectangleF rect)
        {
            FillEllipse(brush, rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Fills the interior of the ellipse, like <see cref="FillEllipse(Brush, float, float, float, float)"/>.
        /// </summary>
        public void FillEllipse(Brush brush, int x, int y, int width, int height)
        {
            FillEllipse(brush, (float)x, y, width, height);
        }

        /// <summary>
        /// Fills the interior of the ellipse that fits the bounding rectangle. For integer bounds the fill stays within the
        /// pixels <see cref="FillRectangle(Brush, float, float, float, float)"/> would cover and is symmetric about the ellipse's center.
        /// </summary>
        public void FillEllipse(Brush brush, float x, float y, float width, float height)
        {
            ArgumentNullException.ThrowIfNull(brush);

            var pixels = new HashSet<(int X, int Y)>();
            if (!IsDrawable(x, y, width, height))
            {
                return;
            }

            if (!IsRectilinear())
            {
                using var path = new GraphicsPath();
                path.AddEllipse(x, y, width, height);
                RasterizePathArea(pixels, path.Flatten(_transform), FillMode.Alternate);
            }
            else
            {
                var (dx, dy, dw, dh) = ToDevice(new RectangleF(x, y, width, height));
                if (IsDrawable(dx, dy, dw, dh))
                {
                    RasterizeEllipseArea(pixels, dx, dy, dw, dh);
                }
            }

            Paint(pixels, brush);
        }

        /// <summary>
        /// Draws an arc, like <see cref="DrawArc(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawArc(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
        {
            DrawArc(pen, (float)rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws an arc, like <see cref="DrawArc(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawArc(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
        {
            DrawArc(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws an arc, like <see cref="DrawArc(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawArc(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
        {
            DrawArc(pen, (float)x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws an arc of the ellipse that fits the bounding rectangle. Angles are in degrees, measured clockwise from the
        /// x-axis, as in <see cref="GraphicsPath.AddArc(float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawArc(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            ArgumentNullException.ThrowIfNull(pen);

            if (IsDrawable(x, y, width, height))
            {
                using var path = new GraphicsPath();
                path.AddArc(x, y, width, height, startAngle, sweepAngle);
                DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Draws the outline of a pie, like <see cref="DrawPie(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawPie(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
        {
            DrawPie(pen, (float)rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws the outline of a pie, like <see cref="DrawPie(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawPie(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
        {
            DrawPie(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws the outline of a pie, like <see cref="DrawPie(Pen, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawPie(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
        {
            DrawPie(pen, (float)x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Draws the outline of a pie: an arc described like in <see cref="DrawArc(Pen, float, float, float, float, float, float)"/>
        /// and the two lines joining its ends to the ellipse's center.
        /// </summary>
        public void DrawPie(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            ArgumentNullException.ThrowIfNull(pen);

            if (IsDrawable(x, y, width, height))
            {
                using var path = new GraphicsPath();
                path.AddPie(x, y, width, height, startAngle, sweepAngle);
                DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Fills a pie, like <see cref="FillPie(Brush, float, float, float, float, float, float)"/>.
        /// </summary>
        public void FillPie(Brush brush, Rectangle rect, float startAngle, float sweepAngle)
        {
            FillPie(brush, (float)rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Fills a pie, like <see cref="FillPie(Brush, float, float, float, float, float, float)"/>.
        /// </summary>
        public void FillPie(Brush brush, RectangleF rect, float startAngle, float sweepAngle)
        {
            FillPie(brush, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Fills a pie, like <see cref="FillPie(Brush, float, float, float, float, float, float)"/>.
        /// </summary>
        public void FillPie(Brush brush, int x, int y, int width, int height, int startAngle, int sweepAngle)
        {
            FillPie(brush, (float)x, y, width, height, startAngle, sweepAngle);
        }

        /// <summary>
        /// Fills the pie described like in <see cref="DrawPie(Pen, float, float, float, float, float, float)"/>, choosing
        /// pixels like <see cref="FillPath(Brush, GraphicsPath)"/>.
        /// </summary>
        public void FillPie(Brush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            ArgumentNullException.ThrowIfNull(brush);

            if (IsDrawable(x, y, width, height))
            {
                using var path = new GraphicsPath();
                path.AddPie(x, y, width, height, startAngle, sweepAngle);
                FillPath(brush, path);
            }
        }

        /// <summary>
        /// Draws the outline of the polygon, like <see cref="DrawPolygon(Pen, PointF[])"/>.
        /// </summary>
        public void DrawPolygon(Pen pen, Point[] points)
        {
            ArgumentNullException.ThrowIfNull(points);
            DrawPolygon(pen, Array.ConvertAll(points, p => (PointF)p));
        }

        /// <summary>
        /// Draws the outline of the polygon through the points, with a line from the last point back to the first. Thick pens
        /// have mitered corners, like in <see cref="DrawPath(Pen, GraphicsPath)"/>.
        /// </summary>
        public void DrawPolygon(Pen pen, PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(pen);

            using var path = CreatePolygon(points, FillMode.Alternate);
            DrawPath(pen, path);
        }

        /// <summary>
        /// Fills the polygon under <see cref="FillMode.Alternate"/>, like <see cref="FillPolygon(Brush, PointF[], FillMode)"/>.
        /// </summary>
        public void FillPolygon(Brush brush, Point[] points)
        {
            FillPolygon(brush, points, FillMode.Alternate);
        }

        /// <summary>
        /// Fills the polygon under <see cref="FillMode.Alternate"/>, like <see cref="FillPolygon(Brush, PointF[], FillMode)"/>.
        /// </summary>
        public void FillPolygon(Brush brush, PointF[] points)
        {
            FillPolygon(brush, points, FillMode.Alternate);
        }

        /// <summary>
        /// Fills the polygon under the fill mode, like <see cref="FillPolygon(Brush, PointF[], FillMode)"/>.
        /// </summary>
        public void FillPolygon(Brush brush, Point[] points, FillMode fillMode)
        {
            ArgumentNullException.ThrowIfNull(points);
            FillPolygon(brush, Array.ConvertAll(points, p => (PointF)p), fillMode);
        }

        /// <summary>
        /// Fills the polygon through the points under the fill mode, choosing pixels like <see cref="FillPath(Brush, GraphicsPath)"/>.
        /// </summary>
        public void FillPolygon(Brush brush, PointF[] points, FillMode fillMode)
        {
            ArgumentNullException.ThrowIfNull(brush);

            using var path = CreatePolygon(points, fillMode);
            FillPath(brush, path);
        }

        /// <summary>
        /// Draws a cubic Bézier curve, like <see cref="DrawBezier(Pen, float, float, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawBezier(Pen pen, Point pt1, Point pt2, Point pt3, Point pt4)
        {
            DrawBeziers(pen, new PointF[] { pt1, pt2, pt3, pt4 });
        }

        /// <summary>
        /// Draws a cubic Bézier curve, like <see cref="DrawBezier(Pen, float, float, float, float, float, float, float, float)"/>.
        /// </summary>
        public void DrawBezier(Pen pen, PointF pt1, PointF pt2, PointF pt3, PointF pt4)
        {
            DrawBeziers(pen, new[] { pt1, pt2, pt3, pt4 });
        }

        /// <summary>
        /// Draws a cubic Bézier curve from the first point to the fourth, with the second and third as control points.
        /// </summary>
        public void DrawBezier(Pen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
        {
            DrawBeziers(pen, new[] { new PointF(x1, y1), new PointF(x2, y2), new PointF(x3, y3), new PointF(x4, y4) });
        }

        /// <summary>
        /// Draws connected cubic Bézier curves, like <see cref="DrawBeziers(Pen, PointF[])"/>.
        /// </summary>
        public void DrawBeziers(Pen pen, Point[] points)
        {
            ArgumentNullException.ThrowIfNull(points);
            DrawBeziers(pen, Array.ConvertAll(points, p => (PointF)p));
        }

        /// <summary>
        /// Draws connected cubic Bézier curves: a start point followed by two control points and an end point per curve,
        /// each end point starting the next curve.
        /// </summary>
        public void DrawBeziers(Pen pen, PointF[] points)
        {
            ArgumentNullException.ThrowIfNull(pen);

            using var path = new GraphicsPath();
            path.AddBeziers(points);
            DrawPath(pen, path);
        }

        /// <summary>
        /// Draws the outlines of every figure of the path, with a line back to the start for closed figures. Lines pass through
        /// pixel centers like <see cref="DrawLine(Pen, float, float, float, float)"/> and follow the pen's dashes, caps and
        /// joins; open figures get the pen's start and end caps, closed ones none. Pixels shared by several lines are painted
        /// once. Figures with non-finite points are skipped.
        /// </summary>
        public void DrawPath(Pen pen, GraphicsPath path)
        {
            ArgumentNullException.ThrowIfNull(pen);
            ArgumentNullException.ThrowIfNull(path);

            var pixels = new HashSet<(int X, int Y)>();
            var style = GetStrokeStyle(pen);
            foreach (var figure in path.Flatten(_transform))
            {
                StrokeFigure(pixels, style, figure.Points, figure.IsClosed);
            }

            Paint(pixels, pen.Color);
        }

        /// <summary>
        /// Fills the area the path encloses under its <see cref="GraphicsPath.FillMode"/>, treating open figures as closed.
        /// A pixel is filled when the point half a pixel down and to the right of its center is inside, so for integer
        /// coordinates a rectangle fills the same pixels as <see cref="FillRectangle(Brush, float, float, float, float)"/>.
        /// Figures with non-finite points are skipped.
        /// </summary>
        public void FillPath(Brush brush, GraphicsPath path)
        {
            ArgumentNullException.ThrowIfNull(brush);
            ArgumentNullException.ThrowIfNull(path);

            var pixels = new HashSet<(int X, int Y)>();
            RasterizePathArea(pixels, path.Flatten(_transform), path.FillMode);
            Paint(pixels, brush);
        }

        /// <summary>
        /// Draws the image at its own size, like <see cref="DrawImage(Image, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, Point point)
        {
            DrawImage(image, (float)point.X, point.Y);
        }

        /// <summary>
        /// Draws the image at its own size, like <see cref="DrawImage(Image, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, PointF point)
        {
            DrawImage(image, point.X, point.Y);
        }

        /// <summary>
        /// Draws the image at its own size, like <see cref="DrawImage(Image, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, int x, int y)
        {
            DrawImage(image, (float)x, y);
        }

        /// <summary>
        /// Draws the image at its own size with its top-left pixel at (x, y), like
        /// <see cref="DrawImage(Image, float, float, float, float)"/> with the image's width and height.
        /// </summary>
        public void DrawImage(Image image, float x, float y)
        {
            ArgumentNullException.ThrowIfNull(image);
            DrawImage(image, x, y, image.Width, image.Height);
        }

        /// <summary>
        /// Draws the image stretched to the rectangle, like <see cref="DrawImage(Image, float, float, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, Rectangle rect)
        {
            DrawImage(image, (float)rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the image stretched to the rectangle, like <see cref="DrawImage(Image, float, float, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, RectangleF rect)
        {
            DrawImage(image, rect.X, rect.Y, rect.Width, rect.Height);
        }

        /// <summary>
        /// Draws the image stretched to the rectangle, like <see cref="DrawImage(Image, float, float, float, float)"/>.
        /// </summary>
        public void DrawImage(Image image, int x, int y, int width, int height)
        {
            DrawImage(image, (float)x, y, width, height);
        }

        /// <summary>
        /// Draws the image stretched to the rectangle. For integer coordinates it covers the pixels
        /// <see cref="FillRectangle(Brush, float, float, float, float)"/> would; see <see cref="DrawImage(Image, PointF[], RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, float x, float y, float width, float height)
        {
            ArgumentNullException.ThrowIfNull(image);
            DrawImageCore(image, Corners(new RectangleF(x, y, width, height)), new RectangleF(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);
        }

        /// <summary>
        /// Draws the image onto a parallelogram, like <see cref="DrawImage(Image, PointF[])"/>.
        /// </summary>
        public void DrawImage(Image image, Point[] destPoints)
        {
            ArgumentNullException.ThrowIfNull(destPoints);
            DrawImage(image, Array.ConvertAll(destPoints, p => (PointF)p));
        }

        /// <summary>
        /// Draws the image onto the parallelogram whose upper-left, upper-right and lower-left corners are the three points.
        /// </summary>
        public void DrawImage(Image image, PointF[] destPoints)
        {
            ArgumentNullException.ThrowIfNull(image);
            DrawImage(image, destPoints, new RectangleF(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);
        }

        /// <summary>
        /// Draws part of the image at its own size, like <see cref="DrawImage(Image, float, float, RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, int x, int y, Rectangle srcRect, GraphicsUnit srcUnit)
        {
            DrawImage(image, (float)x, y, srcRect, srcUnit);
        }

        /// <summary>
        /// Draws part of the image at its own size with its top-left pixel at (x, y).
        /// </summary>
        public void DrawImage(Image image, float x, float y, RectangleF srcRect, GraphicsUnit srcUnit)
        {
            DrawImage(image, new RectangleF(x, y, srcRect.Width, srcRect.Height), srcRect, srcUnit);
        }

        /// <summary>
        /// Draws part of the image stretched to the destination rectangle, like
        /// <see cref="DrawImage(Image, RectangleF, RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit)
        {
            DrawImage(image, (RectangleF)destRect, srcRect, srcUnit);
        }

        /// <summary>
        /// Draws part of the image stretched to the destination rectangle.
        /// </summary>
        public void DrawImage(Image image, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit)
        {
            ArgumentNullException.ThrowIfNull(image);
            DrawImageCore(image, Corners(destRect), srcRect, srcUnit);
        }

        /// <summary>
        /// Draws part of the image stretched to the destination rectangle, like
        /// <see cref="DrawImage(Image, RectangleF, RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit)
        {
            DrawImage(image, (RectangleF)destRect, new RectangleF(srcX, srcY, srcWidth, srcHeight), srcUnit);
        }

        /// <summary>
        /// Draws part of the image stretched to the destination rectangle, like
        /// <see cref="DrawImage(Image, RectangleF, RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit)
        {
            DrawImage(image, (RectangleF)destRect, new RectangleF(srcX, srcY, srcWidth, srcHeight), srcUnit);
        }

        /// <summary>
        /// Draws part of the image onto a parallelogram, like <see cref="DrawImage(Image, PointF[], RectangleF, GraphicsUnit)"/>.
        /// </summary>
        public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit)
        {
            ArgumentNullException.ThrowIfNull(destPoints);
            DrawImage(image, Array.ConvertAll(destPoints, p => (PointF)p), srcRect, srcUnit);
        }

        /// <summary>
        /// Draws part of the image onto the parallelogram whose upper-left, upper-right and lower-left corners are the
        /// three points, after the world transformation. Each pixel whose sample point, half a pixel down and to the right
        /// of its center, lies inside takes the color of the source pixel at the matching point; there is no smoothing.
        /// Source pixels are blended over the image like any other drawing, carry their text with them, and leave the image
        /// unchanged where they are transparent; parts of the source rectangle outside the image are transparent.
        /// Negative source or destination sizes flip the image. The clip region applies.
        /// </summary>
        public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentNullException.ThrowIfNull(destPoints);

            if (destPoints.Length != 3)
            {
                throw new ArgumentException("Exactly three points are required: the upper-left, upper-right and lower-left corners.", nameof(destPoints));
            }

            DrawImageCore(image, destPoints, srcRect, srcUnit);
        }

        /// <summary>
        /// Draws the image at its own size, like <see cref="DrawImage(Image, float, float)"/>.
        /// </summary>
        public void DrawImageUnscaled(Image image, Point point)
        {
            DrawImage(image, point.X, point.Y);
        }

        /// <summary>
        /// Draws the image at its own size, like <see cref="DrawImage(Image, float, float)"/>.
        /// </summary>
        public void DrawImageUnscaled(Image image, int x, int y)
        {
            DrawImage(image, x, y);
        }

        /// <summary>
        /// Draws the image at its own size at the rectangle's location; the rectangle's size is ignored.
        /// </summary>
        public void DrawImageUnscaled(Image image, Rectangle rect)
        {
            DrawImage(image, rect.X, rect.Y);
        }

        /// <summary>
        /// Draws the image at its own size at (x, y); the width and height are ignored.
        /// </summary>
        public void DrawImageUnscaled(Image image, int x, int y, int width, int height)
        {
            DrawImage(image, x, y);
        }

        /// <summary>
        /// Draws the image at its own size at the rectangle's location, cut off at the rectangle's right and bottom edges.
        /// </summary>
        public void DrawImageUnscaledAndClipped(Image image, Rectangle rect)
        {
            ArgumentNullException.ThrowIfNull(image);

            int width = Math.Min(rect.Width, image.Width);
            int height = Math.Min(rect.Height, image.Height);
            DrawImage(image, new Rectangle(rect.X, rect.Y, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
        }

        /// <summary>
        /// Draws text from the point, like <see cref="DrawString(string?, Font, Brush, float, float)"/>.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, PointF point)
        {
            DrawString(s, font, brush, point.X, point.Y, null);
        }

        /// <summary>
        /// Draws text one character per pixel, starting at the pixel nearest to (x, y). A line feed starts a new
        /// row below the first character; other control characters are skipped. The font does not affect the output.
        /// The world transformation moves the starting point, but the text always runs left to right, one pixel per character.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, float x, float y)
        {
            DrawString(s, font, brush, x, y, null);
        }

        /// <summary>
        /// Draws text aligned to the point, like <see cref="DrawString(string?, Font, Brush, float, float, StringFormat?)"/>.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, PointF point, StringFormat? format)
        {
            DrawString(s, font, brush, point.X, point.Y, format);
        }

        /// <summary>
        /// Draws text one character per pixel, aligned to the point: with <see cref="StringAlignment.Near"/> the first
        /// character or line is at the pixel nearest to it, with <see cref="StringAlignment.Far"/> the last, and with
        /// <see cref="StringAlignment.Center"/> the text is centered on it, each line on its own. Lines do not wrap.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, float x, float y, StringFormat? format)
        {
            ArgumentNullException.ThrowIfNull(font);
            ArgumentNullException.ThrowIfNull(brush);

            var (deviceX, deviceY) = ToDevice(x, y);
            DrawText(s, brush, deviceX, deviceY, 0, 0, format);
        }

        /// <summary>
        /// Draws text in the layout rectangle with the default format, like
        /// <see cref="DrawString(string?, Font, Brush, RectangleF, StringFormat?)"/>.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, RectangleF layoutRectangle)
        {
            DrawString(s, font, brush, layoutRectangle, null);
        }

        /// <summary>
        /// Draws text in the layout rectangle, one character per pixel. The text occupies the pixels
        /// <see cref="FillRectangle(Brush, RectangleF)"/> would fill for the rectangle: lines wrap to its width, are aligned
        /// in it by the format and are cut off at its edges, unless the format says otherwise. A width or height of zero
        /// leaves that direction unlimited, aligned to the rectangle's left or top edge as if to a point. Under a world
        /// transformation the text fills the smallest pixel-aligned rectangle containing the transformed layout rectangle.
        /// </summary>
        public void DrawString(string? s, Font font, Brush brush, RectangleF layoutRectangle, StringFormat? format)
        {
            ArgumentNullException.ThrowIfNull(font);
            ArgumentNullException.ThrowIfNull(brush);

            double left, top, width, height;
            if (IsRectilinear())
            {
                (left, top, width, height) = ToDevice(layoutRectangle);
            }
            else
            {
                var points = ToDeviceFigure(layoutRectangle).Points;
                left = points.Min(p => p.X);
                top = points.Min(p => p.Y);
                width = points.Max(p => p.X) - left;
                height = points.Max(p => p.Y) - top;
            }

            DrawText(s, brush, left, top, width, height, format);
        }

        /// <summary>
        /// Measures the text without limits on width or height, like
        /// <see cref="MeasureString(string?, Font, SizeF, StringFormat?, out int, out int)"/>.
        /// </summary>
        public SizeF MeasureString(string? text, Font font)
        {
            return MeasureString(text, font, SizeF.Empty, null);
        }

        /// <summary>
        /// Measures the text wrapped to the width in characters, like
        /// <see cref="MeasureString(string?, Font, SizeF, StringFormat?, out int, out int)"/>.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, int width)
        {
            return MeasureString(text, font, new SizeF(width, 0), null);
        }

        /// <summary>
        /// Measures the text laid out in an area of the size, like
        /// <see cref="MeasureString(string?, Font, SizeF, StringFormat?, out int, out int)"/>.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, SizeF layoutArea)
        {
            return MeasureString(text, font, layoutArea, null);
        }

        /// <summary>
        /// Measures the text wrapped to the width in characters, like
        /// <see cref="MeasureString(string?, Font, SizeF, StringFormat?, out int, out int)"/>.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, int width, StringFormat? format)
        {
            return MeasureString(text, font, new SizeF(width, 0), format);
        }

        /// <summary>
        /// Measures text drawn from a point, which never wraps; the origin does not affect the size.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, PointF origin, StringFormat? format)
        {
            return MeasureString(text, font, SizeF.Empty, format);
        }

        /// <summary>
        /// Measures the text laid out in an area of the size, like
        /// <see cref="MeasureString(string?, Font, SizeF, StringFormat?, out int, out int)"/>.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, SizeF layoutArea, StringFormat? format)
        {
            return MeasureString(text, font, layoutArea, format, out _, out _);
        }

        /// <summary>
        /// Measures the text as <see cref="DrawString(string?, Font, Brush, RectangleF, StringFormat?)"/> would lay it out
        /// in a rectangle of the given size: the width of the longest line in characters and the number of lines. Trailing
        /// spaces are not counted unless the format asks for it. A width or height of zero is unlimited. Sizes are in
        /// characters, whatever the world transformation, since text is always one pixel per character.
        /// </summary>
        public SizeF MeasureString(string? text, Font font, SizeF layoutArea, StringFormat? format, out int charactersFitted, out int linesFilled)
        {
            ArgumentNullException.ThrowIfNull(font);

            if (string.IsNullOrEmpty(text))
            {
                charactersFitted = 0;
                linesFilled = 0;
                return SizeF.Empty;
            }

            int? columns = Capacity(0, layoutArea.Width);
            int? rows = Capacity(0, layoutArea.Height);
            if (columns == 0 || rows == 0)
            {
                charactersFitted = 0;
                linesFilled = 0;
                return SizeF.Empty;
            }

            var layout = TextLayout.Create(text, columns, rows, format ?? DefaultFormat);
            charactersFitted = layout.CharactersFitted;
            linesFilled = layout.Lines.Count;
            return new SizeF(layout.Width, layout.Lines.Count);
        }

        /// <summary>
        /// Does nothing: a graphics holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }

        // The upper-left, upper-right and lower-left corners of the rectangle, as DrawImage takes them.
        private static PointF[] Corners(RectangleF rect)
        {
            return new[] { new PointF(rect.Left, rect.Top), new PointF(rect.Right, rect.Top), new PointF(rect.Left, rect.Bottom) };
        }

        private void DrawImageCore(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit)
        {
            if (!Enum.IsDefined(srcUnit))
            {
                throw new InvalidEnumArgumentException(nameof(srcUnit), (int)srcUnit, typeof(GraphicsUnit));
            }

            if (srcUnit is not (GraphicsUnit.Pixel or GraphicsUnit.World or GraphicsUnit.Display))
            {
                throw new NotSupportedException($"Images have no physical resolution, so source rectangles in {srcUnit} units are not supported.");
            }

            double srcX = srcRect.X;
            double srcY = srcRect.Y;
            double srcWidth = srcRect.Width;
            double srcHeight = srcRect.Height;
            var origin = ToDevice(destPoints[0].X, destPoints[0].Y);
            var right = ToDevice(destPoints[1].X, destPoints[1].Y);
            var down = ToDevice(destPoints[2].X, destPoints[2].Y);

            // A source point (u, v) lands on origin + (u - srcX) * a + (v - srcY) * b on the image.
            double ax = (right.X - origin.X) / srcWidth;
            double ay = (right.Y - origin.Y) / srcWidth;
            double bx = (down.X - origin.X) / srcHeight;
            double by = (down.Y - origin.Y) / srcHeight;
            double determinant = ax * by - bx * ay;
            if (!double.IsFinite(determinant) || determinant == 0 || !double.IsFinite(srcX) || !double.IsFinite(srcY))
            {
                return;
            }

            var figure = new GraphicsPath.Figure { IsClosed = true };
            figure.Points.Add(origin);
            figure.Points.Add(right);
            figure.Points.Add((right.X + down.X - origin.X, right.Y + down.Y - origin.Y));
            figure.Points.Add(down);
            var pixels = new HashSet<(int X, int Y)>();
            RasterizePathArea(pixels, new List<GraphicsPath.Figure> { figure }, FillMode.Alternate);

            // Drawing an image onto itself must read the pixels as they were before.
            var source = ReferenceEquals(image, _image) ? new Bitmap(image) : image;

            // Rounding can put a sample a hair outside the source rectangle; it is kept to the source pixels the rectangle covers.
            double minColumn = Math.Floor(Math.Min(srcX, srcX + srcWidth));
            double maxColumn = Math.Ceiling(Math.Max(srcX, srcX + srcWidth)) - 1;
            double minRow = Math.Floor(Math.Min(srcY, srcY + srcHeight));
            double maxRow = Math.Ceiling(Math.Max(srcY, srcY + srcHeight)) - 1;

            var mask = GetClipMask();
            foreach (var (x, y) in pixels)
            {
                if (mask != null && !mask[y * _image.Width + x])
                {
                    continue;
                }

                double dx = x + 0.5 - origin.X;
                double dy = y + 0.5 - origin.Y;
                double column = Math.Clamp(Math.Floor(srcX + (dx * by - dy * bx) / determinant), minColumn, maxColumn);
                double row = Math.Clamp(Math.Floor(srcY + (ax * dy - ay * dx) / determinant), minRow, maxRow);
                if (column < 0 || column >= source.Width || row < 0 || row >= source.Height)
                {
                    continue;
                }

                Color color = source.GetPixelCore((int)column, (int)row);
                if (LeavesUnchanged(color))
                {
                    continue;
                }

                _image.SetPixelCore(x, y, Compose(color, _image.GetPixelCore(x, y)));
                char c = source.GetCharCore((int)column, (int)row);
                if (c != '\0')
                {
                    _image.SetCharCore(x, y, c);
                }
            }
        }

        // Lays out and draws text in a device-space box; a width or height of zero or less leaves that direction unlimited,
        // aligned to the box's left or top edge as to a point.
        private void DrawText(string? s, Brush brush, double left, double top, double width, double height, StringFormat? format)
        {
            format ??= DefaultFormat;
            if (string.IsNullOrEmpty(s) || !double.IsFinite(left) || !double.IsFinite(top))
            {
                return;
            }

            int? columns = Capacity(left, width);
            int? rows = Capacity(top, height);
            bool clip = !format.HasFlag(StringFormatFlags.NoClip);
            if (columns == 0 || rows == 0)
            {
                // The box holds no pixel. Clipped, nothing shows; unclipped, the text is laid out as if from a point.
                if (clip)
                {
                    return;
                }

                columns = columns == 0 ? null : columns;
                rows = rows == 0 ? null : rows;
            }

            var layout = TextLayout.Create(s, columns, rows, format);
            var alignment = format.Alignment;
            if (format.HasFlag(StringFormatFlags.DirectionRightToLeft) && alignment != StringAlignment.Center)
            {
                alignment = alignment == StringAlignment.Near ? StringAlignment.Far : StringAlignment.Near;
            }

            double firstColumn = Math.Ceiling(left);
            double firstRow = Math.Ceiling(top);
            double row = rows is int rowCount
                ? firstRow + AlignmentOffset(format.LineAlignment, rowCount, layout.Lines.Count)
                : AlignToPoint(top, format.LineAlignment, layout.Lines.Count);

            var mask = GetClipMask();
            var context = CreateBrushContext();
            foreach (var line in layout.Lines)
            {
                bool rowShown = row >= 0 && row < _image.Height && !(clip && rows is int r && (row < firstRow || row >= firstRow + r));
                double column = columns is int columnCount
                    ? firstColumn + AlignmentOffset(alignment, columnCount, line.Length)
                    : AlignToPoint(left, alignment, line.Length);

                foreach (var cell in line.Cells)
                {
                    if (rowShown && column >= 0 && column < _image.Width
                        && !(clip && columns is int c && (column < firstColumn || column >= firstColumn + c))
                        && (mask == null || mask[(int)row * _image.Width + (int)column]))
                    {
                        int px = (int)column;
                        int py = (int)row;

                        // Where the brush is transparent the character is not written, as for any transparent drawing.
                        Color color = brush.GetColor(px, py, context);
                        if (!LeavesUnchanged(color))
                        {
                            _image.SetPixelCore(px, py, Compose(color, _image.GetPixelCore(px, py)));
                            if (color.A != 0)
                            {
                                _image.SetCharCore(px, py, cell.Char);
                            }
                        }
                    }

                    column++;
                }

                row++;
            }
        }

        // The number of pixel centers in [origin, origin + size): the cells a layout box of that size holds. Null when the
        // size leaves the direction unlimited.
        private static int? Capacity(double origin, double size)
        {
            if (!(size > 0) || !double.IsFinite(size))
            {
                return null;
            }

            return (int)Math.Min(Math.Ceiling(origin + size) - Math.Ceiling(origin), int.MaxValue);
        }

        // Where `length` cells start in a box of `extent` cells. Leftover space goes after centered text when it is odd.
        private static double AlignmentOffset(StringAlignment alignment, int extent, int length)
        {
            return alignment switch
            {
                StringAlignment.Center => Math.Floor((extent - (double)length) / 2),
                StringAlignment.Far => extent - (double)length,
                _ => 0,
            };
        }

        // The pixel where `length` cells start so that their first, middle or last cell is at the anchor.
        private static double AlignToPoint(double anchor, StringAlignment alignment, int length)
        {
            double start = alignment switch
            {
                StringAlignment.Center => anchor - (length - 1) / 2.0,
                StringAlignment.Far => anchor - (length - 1),
                _ => anchor,
            };

            return Math.Floor(start + 0.5);
        }

        private static T ValidateEnum<T>(T value)
            where T : struct, Enum
        {
            if (!Enum.IsDefined(value))
            {
                throw new InvalidEnumArgumentException(nameof(value), Convert.ToInt32(value), typeof(T));
            }

            return value;
        }

        // Quality settings have an Invalid member that GDI+ refuses with an ArgumentException.
        private static void ValidateQuality<T>(T value, T invalid)
            where T : struct, Enum
        {
            ValidateEnum(value);
            if (value.Equals(invalid))
            {
                throw new ArgumentException($"{typeof(T).Name}.Invalid cannot be set.", nameof(value));
            }
        }

        // Combines a drawn color with the pixel it covers, by the compositing mode.
        private Color Compose(Color source, Color destination)
        {
            return _settings.CompositingMode == CompositingMode.SourceCopy ? source : Blend(source, destination);
        }

        // Whether drawing the color changes nothing: a transparent color blended over the image.
        private bool LeavesUnchanged(Color color)
        {
            return color.A == 0 && _settings.CompositingMode == CompositingMode.SourceOver;
        }

        /// <summary>
        /// The settings that Save and Restore keep besides the transformation and the clip.
        /// </summary>
        private readonly record struct Settings(
            Point RenderingOrigin,
            CompositingMode CompositingMode,
            SmoothingMode SmoothingMode,
            InterpolationMode InterpolationMode,
            PixelOffsetMode PixelOffsetMode,
            CompositingQuality CompositingQuality,
            TextRenderingHint TextRenderingHint,
            int TextContrast,
            GraphicsUnit PageUnit,
            float PageScale)
        {
            // The defaults GDI+ gives a graphics drawing on an image.
            public static readonly Settings Default = new(
                Point.Empty,
                CompositingMode.SourceOver,
                SmoothingMode.None,
                InterpolationMode.Bilinear,
                PixelOffsetMode.Default,
                CompositingQuality.Default,
                TextRenderingHint.SystemDefault,
                4,
                GraphicsUnit.Display,
                1);
        }

        private void UpdateTransform(Action<Matrix> update)
        {
            var matrix = new Matrix(_transform);
            update(matrix);
            _transform = matrix.MatrixElements;
        }

        private (double X, double Y) ToDevice(double x, double y)
        {
            return (x * _transform.M11 + y * _transform.M21 + _transform.M31, x * _transform.M12 + y * _transform.M22 + _transform.M32);
        }

        // Whether the transformation maps axis-aligned rectangles to axis-aligned rectangles: it may scale, flip, translate
        // and rotate by right angles, but not rotate by other angles or shear.
        private bool IsRectilinear()
        {
            return (_transform.M12 == 0 && _transform.M21 == 0) || (_transform.M11 == 0 && _transform.M22 == 0);
        }

        // The image of the rectangle under a rectilinear transformation, as x, y, width and height.
        private (double X, double Y, double Width, double Height) ToDevice(RectangleF rect)
        {
            if (_transform.IsIdentity)
            {
                return (rect.X, rect.Y, rect.Width, rect.Height);
            }

            var (x1, y1) = ToDevice(rect.X, rect.Y);
            var (x2, y2) = ToDevice(rect.X + (double)rect.Width, rect.Y + (double)rect.Height);
            return (Math.Min(x1, x2), Math.Min(y1, y2), Math.Abs(x2 - x1), Math.Abs(y2 - y1));
        }

        // The image of the rectangle under any transformation, as a closed figure running clockwise in world space. Corners
        // are transformed like path points, so the rectangle draws exactly like GraphicsPath.AddRectangle would.
        private GraphicsPath.Figure ToDeviceFigure(RectangleF rect)
        {
            var figure = new GraphicsPath.Figure { IsClosed = true };
            foreach (var corner in new[] { new PointF(rect.Left, rect.Top), new PointF(rect.Right, rect.Top), new PointF(rect.Right, rect.Bottom), new PointF(rect.Left, rect.Bottom) })
            {
                var point = Matrix.TransformPoint(_transform, corner);
                figure.Points.Add((point.X, point.Y));
            }

            return figure;
        }

        // Pen widths are in world units, so they are scaled with the transformation, by the geometric mean of its scales.
        private float DeviceWidth(Pen pen)
        {
            return _transform.IsIdentity ? pen.Width : (float)(pen.Width * Math.Sqrt(Math.Abs(_transform.GetDeterminant())));
        }

        private void RasterizeDeviceLine(HashSet<(int X, int Y)> pixels, float width, double x1, double y1, double x2, double y2)
        {
            var (deviceX1, deviceY1) = ToDevice(x1, y1);
            var (deviceX2, deviceY2) = ToDevice(x2, y2);
            RasterizeLine(pixels, width, deviceX1, deviceY1, deviceX2, deviceY2);
        }

        private static GraphicsPath CreatePolygon(PointF[] points, FillMode fillMode)
        {
            ArgumentNullException.ThrowIfNull(points);

            if (!Enum.IsDefined(fillMode))
            {
                throw new InvalidEnumArgumentException(nameof(fillMode), (int)fillMode, typeof(FillMode));
            }

            if (points.Length < 2)
            {
                throw new ArgumentException("At least two points are required.", nameof(points));
            }

            var path = new GraphicsPath(fillMode);
            path.AddLines(points);
            path.CloseFigure();
            return path;
        }

        private void RasterizeLine(HashSet<(int X, int Y)> pixels, float width, double x1, double y1, double x2, double y2)
        {
            if (!double.IsFinite(x1) || !double.IsFinite(y1) || !double.IsFinite(x2) || !double.IsFinite(y2))
            {
                return;
            }

            if (width > 1)
            {
                RasterizeThickLine(pixels, width / 2.0, x1, y1, x2, y2);
            }
            else
            {
                RasterizeThinLine(pixels, x1, y1, x2, y2);
            }
        }

        // DDA: one pixel per step along the major axis, which yields a line exactly one pixel thick. `keep`, given how far
        // along the line a pixel lies (0 to 1), decides whether it is drawn.
        private void RasterizeThinLine(HashSet<(int X, int Y)> pixels, double x1, double y1, double x2, double y2, Func<double, bool>? keep = null)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double steps = Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)));
            if (steps == 0)
            {
                return;
            }

            // Only walk the steps that can land inside the image, so far-off end points stay cheap.
            if (!ClipLine(x1, y1, dx, dy, -1, -1, _image.Width, _image.Height, out double t0, out double t1))
            {
                return;
            }

            double first = Math.Floor(t0 * steps);
            int count = (int)(Math.Ceiling(t1 * steps) - first);
            for (int i = 0; i <= count; i++)
            {
                double t = (first + i) / steps;
                if (keep == null || keep(t))
                {
                    AddPixel(pixels, Round(x1 + dx * t), Round(y1 + dy * t));
                }
            }
        }

        // Fills the rectangle covered by the pen (flat caps): pixel centers within half the width of the segment. `keep`,
        // given a pixel's distance along and across the line, decides whether it is drawn.
        private void RasterizeThickLine(HashSet<(int X, int Y)> pixels, double halfWidth, double x1, double y1, double x2, double y2, Func<double, double, bool>? keep = null)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double length = Math.Sqrt(dx * dx + dy * dy);
            if (length == 0)
            {
                return;
            }

            double ux = dx / length;
            double uy = dy / length;
            double extentX = Math.Abs(uy) * halfWidth;
            double extentY = Math.Abs(ux) * halfWidth;

            int minX = (int)Math.Max(Math.Ceiling(Math.Min(x1, x2) - extentX), 0);
            int maxX = (int)Math.Min(Math.Floor(Math.Max(x1, x2) + extentX), _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(Math.Min(y1, y2) - extentY), 0);
            int maxY = (int)Math.Min(Math.Floor(Math.Max(y1, y2) + extentY), _image.Height - 1);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    double along = (x - x1) * ux + (y - y1) * uy;
                    double across = (x - x1) * uy - (y - y1) * ux;

                    // Half-open across the line, so a pen of width N covers N pixels rather than N + 1.
                    if (along >= 0 && along <= length && across >= -halfWidth && across < halfWidth && (keep == null || keep(along, across)))
                    {
                        pixels.Add((x, y));
                    }
                }
            }
        }

        private void RasterizeFigureOutline(HashSet<(int X, int Y)> pixels, float width, List<(double X, double Y)> points, bool closed)
        {
            var vertices = PrepareVertices(points, ref closed);
            if (vertices == null)
            {
                return;
            }

            int count = vertices.Count;
            int segments = closed ? count : count - 1;
            for (int i = 0; i < segments; i++)
            {
                var (x1, y1) = vertices[i];
                var (x2, y2) = vertices[(i + 1) % count];
                RasterizeLine(pixels, width, x1, y1, x2, y2);
            }

            if (width <= 1)
            {
                return;
            }

            for (int i = closed ? 0 : 1; i < (closed ? count : count - 1); i++)
            {
                RasterizeJoin(pixels, width / 2.0, LineJoin.Miter, MiterLimit, vertices[(i + count - 1) % count], vertices[i], vertices[(i + 1) % count]);
            }
        }

        // The figure's corners without repeats, or null when it has non-finite points or fewer than two distinct ones.
        // `closed` is cleared for a figure of two points, which would only retrace its one segment.
        private static List<(double X, double Y)>? PrepareVertices(List<(double X, double Y)> points, ref bool closed)
        {
            if (points.Exists(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y)))
            {
                return null;
            }

            // Repeated points would make zero-length segments, which have no direction to join.
            var vertices = new List<(double X, double Y)>();
            foreach (var point in points)
            {
                if (vertices.Count == 0 || vertices[^1] != point)
                {
                    vertices.Add(point);
                }
            }

            if (closed && vertices.Count > 1 && vertices[0] == vertices[^1])
            {
                vertices.RemoveAt(vertices.Count - 1);
            }

            closed &= vertices.Count > 2;
            return vertices.Count < 2 ? null : vertices;
        }

        // Draws a figure with a pen's dashes, caps and joins. Plain pens keep the original drawing exactly.
        private void StrokeFigure(HashSet<(int X, int Y)> pixels, StrokeStyle style, List<(double X, double Y)> points, bool closed)
        {
            if (style.IsPlain)
            {
                RasterizeFigureOutline(pixels, style.Width, points, closed);
                return;
            }

            var vertices = PrepareVertices(points, ref closed);
            if (vertices == null)
            {
                return;
            }

            int count = vertices.Count;
            int segments = closed ? count : count - 1;
            bool thick = style.Width > 1;
            double halfWidth = Math.Max(style.Width, 1) / 2.0;
            var distances = new double[segments + 1];
            for (int i = 0; i < segments; i++)
            {
                var (x1, y1) = vertices[i];
                var (x2, y2) = vertices[(i + 1) % count];
                double length = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                double start = distances[i];
                distances[i + 1] = start + length;
                if (thick)
                {
                    RasterizeThickLine(pixels, halfWidth, x1, y1, x2, y2, style.Dashes == null ? null : (along, across) => style.DashCovers(start + along, across, halfWidth));
                }
                else
                {
                    RasterizeThinLine(pixels, x1, y1, x2, y2, style.Dashes == null ? null : t => style.InDash(start + t * length));
                }
            }

            if (thick)
            {
                for (int i = closed ? 0 : 1; i < (closed ? count : count - 1); i++)
                {
                    if (style.InDash(distances[i]))
                    {
                        RasterizeJoin(pixels, halfWidth, style.LineJoin, style.MiterLimit, vertices[(i + count - 1) % count], vertices[i], vertices[(i + 1) % count]);
                    }
                }
            }

            if (!closed)
            {
                if (style.InDash(0))
                {
                    RasterizeCap(pixels, style.StartCap, halfWidth, thick, vertices[0], Direction(vertices[1], vertices[0]));
                }

                // The end point itself is the last thing drawn, so it counts as in a dash when the dash reaches up to it.
                if (style.InDash(distances[^1]) || style.DashAt(distances[^1]).Gap == 0)
                {
                    RasterizeCap(pixels, style.EndCap, halfWidth, thick, vertices[^1], Direction(vertices[^2], vertices[^1]));
                }
            }
        }

        // Draws the cap at the end of a line; `outward` points away from the line. Caps that only extend the line by half
        // its width are left out on one-pixel lines, where they would add nothing; anchors are drawn on every line.
        private void RasterizeCap(HashSet<(int X, int Y)> pixels, LineCap cap, double halfWidth, bool thick, (double X, double Y) point, (double X, double Y) outward)
        {
            bool anchor = (cap & LineCap.AnchorMask) != 0;
            if (!anchor && !thick)
            {
                return;
            }

            // Anchors are twice the pen's width across; the arrow is as long again behind its tip.
            double radius = 2 * halfWidth;
            double reach = anchor ? 2 * radius : halfWidth;
            int minX = (int)Math.Max(Math.Ceiling(point.X - reach), 0);
            int maxX = (int)Math.Min(Math.Floor(point.X + reach), _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(point.Y - reach), 0);
            int maxY = (int)Math.Min(Math.Floor(point.Y + reach), _image.Height - 1);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    double dx = x - point.X;
                    double dy = y - point.Y;
                    double along = dx * outward.X + dy * outward.Y;
                    double across = dx * outward.Y - dy * outward.X;
                    bool inside = cap switch
                    {
                        LineCap.Square => along > 0 && along <= halfWidth && across >= -halfWidth && across < halfWidth,
                        LineCap.Round => along > 0 && dx * dx + dy * dy < halfWidth * halfWidth,
                        LineCap.Triangle => along > 0 && Math.Abs(across) < halfWidth - along,
                        LineCap.SquareAnchor => Math.Abs(along) <= radius && Math.Abs(across) <= radius,
                        LineCap.RoundAnchor => dx * dx + dy * dy <= radius * radius,
                        LineCap.DiamondAnchor => Math.Abs(along) + Math.Abs(across) <= radius,
                        LineCap.ArrowAnchor => along <= 0 && along >= -2 * radius && Math.Abs(across) <= -along / 2,
                        _ => false,
                    };

                    if (inside)
                    {
                        pixels.Add((x, y));
                    }
                }
            }
        }

        private StrokeStyle GetStrokeStyle(Pen pen)
        {
            float width = DeviceWidth(pen);
            var pattern = pen.Pattern;
            double unit = Math.Max(width, 1);
            double[]? dashes = null;
            if (pattern.Length > 0)
            {
                // An odd number of lengths alternates dashes and gaps across repeats, as if written out twice.
                var lengths = pattern.Length % 2 == 0 ? pattern : pattern.Concat(pattern).ToArray();
                dashes = Array.ConvertAll(lengths, d => d * unit);
            }

            return new StrokeStyle(width, dashes, pen.DashOffset * unit, pen.DashCap, pen.StartCap, pen.EndCap, pen.LineJoin, pen.MiterLimit);
        }

        // Fills the outside of a corner, which flat-capped segments leave open, by the join style. A miter reaches its tip,
        // or is beveled (Miter) or cut off (MiterClipped) where the tip would lie farther than miterLimit half widths. Pixels
        // are tested against both segments' strips with the same half-open rule as RasterizeThickLine, so the corner never
        // sticks out of the line's edges.
        private void RasterizeJoin(HashSet<(int X, int Y)> pixels, double halfWidth, LineJoin join, double miterLimit, (double X, double Y) previous, (double X, double Y) vertex, (double X, double Y) next)
        {
            if (join == LineJoin.Round)
            {
                RasterizeDisk(pixels, vertex, halfWidth);
                return;
            }

            var (inX, inY) = Direction(previous, vertex);
            var (outX, outY) = Direction(vertex, next);

            // The tip lies ahead of the incoming segment and behind the outgoing one.
            double tipX = inX - outX;
            double tipY = inY - outY;
            double tipLength = Math.Sqrt(tipX * tipX + tipY * tipY);
            if (tipLength == 0)
            {
                return;
            }

            tipX /= tipLength;
            tipY /= tipLength;

            // The cosine of half the turn: the tip is halfWidth / cosHalfTurn from the vertex, the bevel halfWidth * cosHalfTurn.
            double cosHalfTurn = Math.Sqrt(Math.Max(1 - tipLength * tipLength / 4, 0));
            bool overLimit = cosHalfTurn * miterLimit < 1;
            bool bevel = join == LineJoin.Bevel || (join == LineJoin.Miter && overLimit);
            bool clipped = join == LineJoin.MiterClipped && overLimit;

            // A clipped miter lies within miterLimit half widths along the tip and one half width across it.
            double reach = bevel ? halfWidth : clipped ? Math.Min(halfWidth / cosHalfTurn, (miterLimit + 1) * halfWidth) : halfWidth / cosHalfTurn;

            int minX = (int)Math.Max(Math.Ceiling(vertex.X - reach), 0);
            int maxX = (int)Math.Min(Math.Floor(vertex.X + reach), _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(vertex.Y - reach), 0);
            int maxY = (int)Math.Min(Math.Floor(vertex.Y + reach), _image.Height - 1);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    double dx = x - vertex.X;
                    double dy = y - vertex.Y;
                    double acrossIn = dx * inY - dy * inX;
                    double acrossOut = dx * outY - dy * outX;
                    if (dx * inX + dy * inY > 0 && dx * outX + dy * outY < 0
                        && acrossIn >= -halfWidth && acrossIn < halfWidth
                        && acrossOut >= -halfWidth && acrossOut < halfWidth
                        && (!bevel || dx * tipX + dy * tipY <= halfWidth * cosHalfTurn)
                        && (!clipped || dx * tipX + dy * tipY <= halfWidth * miterLimit))
                    {
                        pixels.Add((x, y));
                    }
                }
            }
        }

        // Pixel centers closer to the point than the radius.
        private void RasterizeDisk(HashSet<(int X, int Y)> pixels, (double X, double Y) center, double radius)
        {
            int minX = (int)Math.Max(Math.Ceiling(center.X - radius), 0);
            int maxX = (int)Math.Min(Math.Floor(center.X + radius), _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(center.Y - radius), 0);
            int maxY = (int)Math.Min(Math.Floor(center.Y + radius), _image.Height - 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    double dx = x - center.X;
                    double dy = y - center.Y;
                    if (dx * dx + dy * dy < radius * radius)
                    {
                        pixels.Add((x, y));
                    }
                }
            }
        }

        /// <summary>
        /// A pen as it draws on the image: its width in pixels and its dash lengths scaled to it.
        /// </summary>
        private readonly record struct StrokeStyle(
            float Width, double[]? Dashes, double DashOffset, DashCap DashCap, LineCap StartCap, LineCap EndCap, LineJoin LineJoin, double MiterLimit)
        {
            // Solid, flat-capped and mitered at the default limit: drawn exactly as before pens had styles.
            public bool IsPlain => Dashes == null && StartCap == LineCap.Flat && EndCap == LineCap.Flat
                && LineJoin == LineJoin.Miter && MiterLimit == Pen.DefaultMiterLimit;

            // Whether the point at this distance along the line lies in a dash, and if not, how far it is from the nearest
            // one. Dashes take the even-numbered lengths of the pattern, gaps the odd-numbered ones; each is half-open, so a
            // gap starts right where a dash ends.
            public (bool InDash, double Gap) DashAt(double distance)
            {
                if (Dashes == null)
                {
                    return (true, 0);
                }

                double period = Dashes.Sum();
                double position = distance + DashOffset;
                position -= Math.Floor(position / period) * period;
                double start = 0;
                for (int i = 0; i < Dashes.Length; i++)
                {
                    double end = start + Dashes[i];
                    if (position < end)
                    {
                        return i % 2 == 0 ? (true, 0) : (false, Math.Min(position - start, end - position));
                    }

                    start = end;
                }

                // Rounding can leave the position a hair short of the period; that is the start of the first dash.
                return (true, 0);
            }

            public bool InDash(double distance)
            {
                return DashAt(distance).InDash;
            }

            // Whether a pixel of a wide line, at a distance along the line and across it, is drawn: inside a dash, or inside
            // the round or triangular cap a dash end reaches into the gap with.
            public bool DashCovers(double distance, double across, double halfWidth)
            {
                var (inDash, gap) = DashAt(distance);
                return inDash || DashCap switch
                {
                    DashCap.Round => gap * gap + across * across < halfWidth * halfWidth,
                    DashCap.Triangle => gap < halfWidth - Math.Abs(across),
                    _ => false,
                };
            }
        }

        private static (double X, double Y) Direction((double X, double Y) from, (double X, double Y) to)
        {
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double length = Math.Sqrt(dx * dx + dy * dy);
            return (dx / length, dy / length);
        }

        // Scanline fill sampling each pixel half a pixel down and to the right of its center.
        private void RasterizePathArea(HashSet<(int X, int Y)> pixels, List<GraphicsPath.Figure> figures, FillMode fillMode)
        {
            var area = new PolygonArea(figures.Select(f => f.Points), fillMode);
            if (area.IsEmpty)
            {
                return;
            }

            int minY = (int)Math.Max(Math.Ceiling(area.Top - 0.5), 0);
            int maxY = (int)Math.Min(Math.Ceiling(area.Bottom - 0.5) - 1, _image.Height - 1);
            var spans = new List<(double Start, double End)>();
            for (int y = minY; y <= maxY; y++)
            {
                spans.Clear();
                area.AddSpans(y + 0.5, spans);
                foreach (var (start, end) in spans)
                {
                    var (minX, maxX) = SpanPixels(start, end);
                    for (int x = minX; x <= maxX; x++)
                    {
                        pixels.Add((x, y));
                    }
                }
            }
        }

        // The image columns whose sample point (x + 0.5) lies in [start, end).
        private (int Min, int Max) SpanPixels(double start, double end)
        {
            return ((int)Math.Max(Math.Ceiling(start - 0.5), 0), (int)Math.Min(Math.Ceiling(end - 0.5) - 1, _image.Width - 1));
        }

        private void RasterizeRectangleOutline(HashSet<(int X, int Y)> pixels, double halfWidth, double x, double y, double width, double height)
        {
            if (!IsDrawable(x, y, width, height))
            {
                return;
            }

            double right = x + width;
            double bottom = y + height;
            if (width <= 2 * halfWidth || height <= 2 * halfWidth)
            {
                AddArea(pixels, x - halfWidth, right + halfWidth, y - halfWidth, bottom + halfWidth);
                return;
            }

            AddArea(pixels, x - halfWidth, right + halfWidth, y - halfWidth, y + halfWidth);
            AddArea(pixels, x - halfWidth, right + halfWidth, bottom - halfWidth, bottom + halfWidth);
            AddArea(pixels, x - halfWidth, x + halfWidth, y + halfWidth, bottom - halfWidth);
            AddArea(pixels, right - halfWidth, right + halfWidth, y + halfWidth, bottom - halfWidth);
        }

        // Samples the outline once per column and once per row: each pass alone leaves gaps where the curve is steep
        // (or flat) for it, and where it doesn't, the two passes pick the same pixels, so the union stays one pixel thick.
        private void RasterizeThinEllipseOutline(HashSet<(int X, int Y)> pixels, double x, double y, double width, double height)
        {
            double rx = width / 2;
            double ry = height / 2;
            double cx = x + rx;
            double cy = y + ry;

            // Every column and row the curve passes through, including the ones holding only its extreme points.
            int minX = (int)Math.Max(Math.Floor(cx - rx + 0.5), 0);
            int maxX = (int)Math.Min(Math.Ceiling(cx + rx - 0.5), _image.Width - 1);
            int minY = (int)Math.Max(Math.Floor(cy - ry + 0.5), 0);
            int maxY = (int)Math.Min(Math.Ceiling(cy + ry - 0.5), _image.Height - 1);

            for (int px = minX; px <= maxX; px++)
            {
                double offset = HalfChord(px - cx, rx, ry);
                AddPixel(pixels, px, RoundTowardCenter(cy - offset, -1));
                AddPixel(pixels, px, RoundTowardCenter(cy + offset, 1));
            }

            for (int py = minY; py <= maxY; py++)
            {
                double offset = HalfChord(py - cy, ry, rx);
                AddPixel(pixels, RoundTowardCenter(cx - offset, -1), py);
                AddPixel(pixels, RoundTowardCenter(cx + offset, 1), py);
            }
        }

        // Fills the ring between the ellipse grown and shrunk by half the pen width. Inclusive of the inner edge and
        // exclusive of the outer one, so a pen of width N covers N pixels across the outline.
        private void RasterizeThickEllipseOutline(HashSet<(int X, int Y)> pixels, double halfWidth, double x, double y, double width, double height)
        {
            double rx = width / 2;
            double ry = height / 2;
            double cx = x + rx;
            double cy = y + ry;
            double outerX = rx + halfWidth;
            double outerY = ry + halfWidth;
            double innerX = rx - halfWidth;
            double innerY = ry - halfWidth;
            bool hasHole = innerX > 0 && innerY > 0;

            int minX = (int)Math.Max(Math.Ceiling(cx - outerX), 0);
            int maxX = (int)Math.Min(Math.Floor(cx + outerX), _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(cy - outerY), 0);
            int maxY = (int)Math.Min(Math.Floor(cy + outerY), _image.Height - 1);

            for (int py = minY; py <= maxY; py++)
            {
                for (int px = minX; px <= maxX; px++)
                {
                    double dx = px - cx;
                    double dy = py - cy;
                    if (EllipseDistance(dx, dy, outerX, outerY) < 1 && (!hasHole || EllipseDistance(dx, dy, innerX, innerY) >= 1))
                    {
                        pixels.Add((px, py));
                    }
                }
            }
        }

        // Samples each pixel half a pixel down and to the right of its center, the same shift that makes FillRectangle cover
        // exactly width x height pixels.
        private void RasterizeEllipseArea(HashSet<(int X, int Y)> pixels, double x, double y, double width, double height)
        {
            double rx = width / 2;
            double ry = height / 2;
            double cx = x + rx - 0.5;
            double cy = y + ry - 0.5;

            int minY = (int)Math.Max(Math.Floor(cy - ry) + 1, 0);
            int maxY = (int)Math.Min(Math.Ceiling(cy + ry) - 1, _image.Height - 1);
            for (int py = minY; py <= maxY; py++)
            {
                double offset = HalfChord(py - cy, ry, rx);
                int minX = (int)Math.Max(Math.Floor(cx - offset) + 1, 0);
                int maxX = (int)Math.Min(Math.Ceiling(cx + offset) - 1, _image.Width - 1);
                for (int px = minX; px <= maxX; px++)
                {
                    pixels.Add((px, py));
                }
            }
        }

        // Half the length of the chord through an ellipse at the given distance from its center, measured along the
        // radius `radius`; `otherRadius` is the radius across it.
        private static double HalfChord(double distance, double radius, double otherRadius)
        {
            double t = radius == 0 ? 0 : distance / radius;
            return otherRadius * Math.Sqrt(Math.Max(1 - t * t, 0));
        }

        private static double EllipseDistance(double dx, double dy, double rx, double ry)
        {
            double tx = dx / rx;
            double ty = dy / ry;
            return tx * tx + ty * ty;
        }

        // Rounds to the nearest pixel center, breaking ties toward the ellipse's center (direction -1 for a point before it,
        // 1 for a point after it), so mirrored points always land on mirrored pixels.
        private static double RoundTowardCenter(double value, int direction)
        {
            return direction < 0 ? Math.Floor(value + 0.5) : Math.Ceiling(value - 0.5);
        }

        private void AddArea(HashSet<(int X, int Y)> pixels, double left, double right, double top, double bottom)
        {
            int minX = (int)Math.Max(Math.Ceiling(left), 0);
            int maxX = (int)Math.Min(Math.Ceiling(right) - 1, _image.Width - 1);
            int minY = (int)Math.Max(Math.Ceiling(top), 0);
            int maxY = (int)Math.Min(Math.Ceiling(bottom) - 1, _image.Height - 1);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    pixels.Add((x, y));
                }
            }
        }

        private static bool IsDrawable(double x, double y, double width, double height)
        {
            return double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(width) && double.IsFinite(height)
                && width >= 0 && height >= 0;
        }

        private void AddPixel(HashSet<(int X, int Y)> pixels, int x, int y)
        {
            if (x >= 0 && x < _image.Width && y >= 0 && y < _image.Height)
            {
                pixels.Add((x, y));
            }
        }

        private void AddPixel(HashSet<(int X, int Y)> pixels, double x, double y)
        {
            if (x >= 0 && x < _image.Width && y >= 0 && y < _image.Height)
            {
                pixels.Add(((int)x, (int)y));
            }
        }

        private void Paint(HashSet<(int X, int Y)> pixels, Color color)
        {
            if (LeavesUnchanged(color))
            {
                return;
            }

            var mask = GetClipMask();
            foreach (var (x, y) in pixels)
            {
                if (mask == null || mask[y * _image.Width + x])
                {
                    _image.SetPixelCore(x, y, Compose(color, _image.GetPixelCore(x, y)));
                }
            }
        }

        // Paints each pixel with the brush's color there. Blending, pixels where it is transparent are skipped so their text
        // survives.
        private void Paint(HashSet<(int X, int Y)> pixels, Brush brush)
        {
            var mask = GetClipMask();
            var context = CreateBrushContext();
            foreach (var (x, y) in pixels)
            {
                if (mask != null && !mask[y * _image.Width + x])
                {
                    continue;
                }

                Color color = brush.GetColor(x, y, context);
                if (!LeavesUnchanged(color))
                {
                    _image.SetPixelCore(x, y, Compose(color, _image.GetPixelCore(x, y)));
                }
            }
        }

        private BrushContext CreateBrushContext()
        {
            var deviceToWorld = Matrix3x2.Invert(_transform, out var inverse) ? inverse : Matrix3x2.Identity;
            return new BrushContext(deviceToWorld, _settings.RenderingOrigin);
        }

        private void CombineClip(CombineMode mode, RegionNode deviceRegion)
        {
            SetDeviceClip(RegionNode.Combine(_clip, mode, deviceRegion));
        }

        private void SetDeviceClip(RegionNode clip)
        {
            _clip = clip;
            _clipMaskIsCurrent = false;
        }

        // Maps a device-space region to world space. A transformation that cannot be inverted leaves it in device space.
        private RegionNode ToWorld(RegionNode region)
        {
            return Matrix3x2.Invert(_transform, out var inverse) ? region.Transform(inverse) : region;
        }

        // The part of the clip region on the image, in device space.
        private RegionNode VisibleClip()
        {
            return RegionNode.Combine(_clip, CombineMode.Intersect, RegionNode.FromRectangle(new RectangleF(0, 0, _image.Width, _image.Height), Matrix3x2.Identity));
        }

        private bool[]? GetClipMask()
        {
            if (!_clipMaskIsCurrent)
            {
                _clipMask = _clip.IsInfinite ? null : RasterizeClipMask();
                _clipMaskIsCurrent = true;
            }

            return _clipMask;
        }

        private bool[] RasterizeClipMask()
        {
            var mask = new bool[_image.Width * _image.Height];
            for (int y = 0; y < _image.Height; y++)
            {
                foreach (var (start, end) in _clip.GetSpans(y + 0.5))
                {
                    var (minX, maxX) = SpanPixels(start, end);
                    for (int x = minX; x <= maxX; x++)
                    {
                        mask[y * _image.Width + x] = true;
                    }
                }
            }

            return mask;
        }

        private static Color Blend(Color source, Color destination)
        {
            if (source.A == 255)
            {
                return source;
            }

            if (source.A == 0)
            {
                return destination;
            }

            double sourceAlpha = source.A / 255.0;
            double destinationAlpha = destination.A / 255.0 * (1 - sourceAlpha);
            double alpha = sourceAlpha + destinationAlpha;
            return Color.FromArgb(
                (int)Math.Round(alpha * 255),
                (int)Math.Round((source.R * sourceAlpha + destination.R * destinationAlpha) / alpha),
                (int)Math.Round((source.G * sourceAlpha + destination.G * destinationAlpha) / alpha),
                (int)Math.Round((source.B * sourceAlpha + destination.B * destinationAlpha) / alpha));
        }

        private static int Round(double value)
        {
            return (int)Math.Floor(value + 0.5);
        }

        private static bool ClipLine(double x, double y, double dx, double dy, double xMin, double yMin, double xMax, double yMax, out double t0, out double t1)
        {
            t0 = 0;
            t1 = 1;
            return ClipEdge(-dx, x - xMin, ref t0, ref t1)
                && ClipEdge(dx, xMax - x, ref t0, ref t1)
                && ClipEdge(-dy, y - yMin, ref t0, ref t1)
                && ClipEdge(dy, yMax - y, ref t0, ref t1);
        }

        private static bool ClipEdge(double p, double q, ref double t0, ref double t1)
        {
            if (p == 0)
            {
                return q >= 0;
            }

            double r = q / p;
            if (p < 0)
            {
                if (r > t1)
                {
                    return false;
                }

                t0 = Math.Max(t0, r);
            }
            else
            {
                if (r < t0)
                {
                    return false;
                }

                t1 = Math.Min(t1, r);
            }

            return true;
        }
    }
}
