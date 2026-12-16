namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Decides which areas enclosed by a path are filled.
    /// </summary>
    public enum FillMode
    {
        /// <summary>
        /// A point is inside if a ray from it crosses the outline an odd number of times.
        /// </summary>
        Alternate = 0,

        /// <summary>
        /// A point is inside if the outline winds around it a nonzero number of times.
        /// </summary>
        Winding = 1,
    }
}
