namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// The dash pattern of a pen. Lengths are in multiples of the pen's width, or of one pixel for thinner pens.
    /// </summary>
    public enum DashStyle
    {
        /// <summary>
        /// A solid line with no gaps.
        /// </summary>
        Solid = 0,

        /// <summary>
        /// Dashes of 3, gaps of 1.
        /// </summary>
        Dash = 1,

        /// <summary>
        /// Dots of 1, gaps of 1.
        /// </summary>
        Dot = 2,

        /// <summary>
        /// A dash of 3 and a dot of 1, separated by gaps of 1.
        /// </summary>
        DashDot = 3,

        /// <summary>
        /// A dash of 3 and two dots of 1, separated by gaps of 1.
        /// </summary>
        DashDotDot = 4,

        /// <summary>
        /// The pattern set with <see cref="Pen.DashPattern"/>.
        /// </summary>
        Custom = 5,
    }
}
