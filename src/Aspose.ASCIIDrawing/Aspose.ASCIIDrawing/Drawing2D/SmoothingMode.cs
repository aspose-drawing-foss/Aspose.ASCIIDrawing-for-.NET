namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Accepted for compatibility: one character per pixel leaves nothing to smooth, so the mode does not affect drawing.
    /// </summary>
    public enum SmoothingMode
    {
        /// <summary>
        /// An invalid mode.
        /// </summary>
        Invalid = -1,

        /// <summary>
        /// The default mode.
        /// </summary>
        Default = 0,

        /// <summary>
        /// Favors speed over quality.
        /// </summary>
        HighSpeed = 1,

        /// <summary>
        /// Favors quality over speed.
        /// </summary>
        HighQuality = 2,

        /// <summary>
        /// No smoothing.
        /// </summary>
        None = 3,

        /// <summary>
        /// Antialiased edges.
        /// </summary>
        AntiAlias = 4,
    }
}
