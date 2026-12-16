using System.Drawing;
using System.Numerics;

namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Fills the interiors of shapes and the text drawn by <see cref="Graphics"/>.
    /// </summary>
    public abstract class Brush : ICloneable, IDisposable
    {
        private protected Brush()
        {
        }

        /// <summary>
        /// Creates a copy of the brush.
        /// </summary>
        public abstract object Clone();

        /// <summary>
        /// Does nothing: a brush holds no resources. Kept for compatibility.
        /// </summary>
        public virtual void Dispose()
        {
        }

        /// <summary>
        /// The color the brush gives the pixel (x, y) of the image.
        /// </summary>
        internal abstract Color GetColor(int x, int y, in BrushContext context);
    }

    /// <summary>
    /// What a brush needs to know about the drawing to color a pixel.
    /// </summary>
    internal readonly struct BrushContext
    {
        public BrushContext(Matrix3x2 deviceToWorld, Point renderingOrigin)
        {
            DeviceToWorld = deviceToWorld;
            RenderingOrigin = renderingOrigin;
        }

        /// <summary>
        /// Maps pixels back to the coordinates passed to the drawing methods.
        /// </summary>
        public Matrix3x2 DeviceToWorld { get; }

        /// <summary>
        /// The pixel where hatch patterns start.
        /// </summary>
        public Point RenderingOrigin { get; }

        /// <summary>
        /// The world coordinates of the middle of the pixel's area, half a pixel down and to the right of its center.
        /// </summary>
        public (double X, double Y) ToWorld(int x, int y)
        {
            var m = DeviceToWorld;
            double sampleX = x + 0.5;
            double sampleY = y + 0.5;
            return (sampleX * m.M11 + sampleY * m.M21 + m.M31, sampleX * m.M12 + sampleY * m.M22 + m.M32);
        }
    }
}
