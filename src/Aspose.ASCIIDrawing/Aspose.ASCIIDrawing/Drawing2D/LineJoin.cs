namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// How the corners between lines are filled, for pens wider than one pixel.
    /// </summary>
    public enum LineJoin
    {
        /// <summary>
        /// A sharp corner, beveled when its tip would reach farther than <see cref="Pen.MiterLimit"/> half widths.
        /// </summary>
        Miter = 0,

        /// <summary>
        /// A corner cut off straight across.
        /// </summary>
        Bevel = 1,

        /// <summary>
        /// A rounded corner.
        /// </summary>
        Round = 2,

        /// <summary>
        /// A sharp corner, cut off at <see cref="Pen.MiterLimit"/> half widths when its tip would reach farther.
        /// </summary>
        MiterClipped = 3,
    }
}
