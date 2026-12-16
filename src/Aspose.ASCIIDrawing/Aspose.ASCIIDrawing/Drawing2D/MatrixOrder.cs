namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Decides whether a new transformation is applied before or after the existing one.
    /// </summary>
    public enum MatrixOrder
    {
        /// <summary>
        /// The new transformation is applied first, then the existing one.
        /// </summary>
        Prepend = 0,

        /// <summary>
        /// The existing transformation is applied first, then the new one.
        /// </summary>
        Append = 1,
    }
}
