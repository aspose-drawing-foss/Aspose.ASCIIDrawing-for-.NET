namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Accepted for compatibility: pixel centers always lie at integer coordinates, so the mode does not affect drawing.
    /// </summary>
    public enum PixelOffsetMode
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
        /// No offset.
        /// </summary>
        None = 3,

        /// <summary>
        /// An offset of half a pixel.
        /// </summary>
        Half = 4,
    }
}
