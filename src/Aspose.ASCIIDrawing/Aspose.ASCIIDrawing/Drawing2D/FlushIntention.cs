namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Accepted for compatibility: drawing happens at once, so there is never anything to flush.
    /// </summary>
    public enum FlushIntention
    {
        /// <summary>
        /// Flush pending drawing and return at once.
        /// </summary>
        Flush = 0,

        /// <summary>
        /// Flush pending drawing and wait until it is done.
        /// </summary>
        Sync = 1,
    }
}
