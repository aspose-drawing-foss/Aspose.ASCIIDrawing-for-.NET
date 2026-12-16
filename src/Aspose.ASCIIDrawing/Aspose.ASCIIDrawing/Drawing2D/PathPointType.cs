namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// The type of a point in a <see cref="GraphicsPath"/>. The low bits hold the point type; the high bits are flags.
    /// </summary>
    public enum PathPointType
    {
        /// <summary>
        /// The first point of a figure.
        /// </summary>
        Start = 0,

        /// <summary>
        /// The end point of a line from the previous point.
        /// </summary>
        Line = 1,

        /// <summary>
        /// A control or end point of a cubic Bézier curve; a curve takes three consecutive points after its start point.
        /// </summary>
        Bezier = 3,

        /// <summary>
        /// Masks out the flags, leaving the point type.
        /// </summary>
        PathTypeMask = 7,

        /// <summary>
        /// Flag kept for GDI+ compatibility; it does not affect drawing.
        /// </summary>
        DashMode = 16,

        /// <summary>
        /// Flag that marks the point as a path marker.
        /// </summary>
        PathMarker = 32,

        /// <summary>
        /// The point is the last one of a closed figure.
        /// </summary>
        CloseSubpath = 128,

        /// <summary>
        /// The same as <see cref="Bezier"/>.
        /// </summary>
        Bezier3 = 3,
    }
}
