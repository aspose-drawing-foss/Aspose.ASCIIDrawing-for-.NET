namespace Aspose.ASCIIDrawing.Text
{
    /// <summary>
    /// Accepted for compatibility: text is always one character per pixel, so the hint does not affect drawing.
    /// </summary>
    public enum TextRenderingHint
    {
        /// <summary>
        /// The system's default rendering.
        /// </summary>
        SystemDefault = 0,

        /// <summary>
        /// One bit per pixel, fitted to the pixel grid.
        /// </summary>
        SingleBitPerPixelGridFit = 1,

        /// <summary>
        /// One bit per pixel.
        /// </summary>
        SingleBitPerPixel = 2,

        /// <summary>
        /// Antialiased, fitted to the pixel grid.
        /// </summary>
        AntiAliasGridFit = 3,

        /// <summary>
        /// Antialiased.
        /// </summary>
        AntiAlias = 4,

        /// <summary>
        /// ClearType, fitted to the pixel grid.
        /// </summary>
        ClearTypeGridFit = 5,
    }
}
