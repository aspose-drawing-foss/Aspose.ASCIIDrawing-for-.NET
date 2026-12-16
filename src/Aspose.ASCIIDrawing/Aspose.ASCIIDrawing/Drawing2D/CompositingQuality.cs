namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Accepted for compatibility: colors are always blended the same way, so the quality does not affect drawing.
    /// </summary>
    public enum CompositingQuality
    {
        /// <summary>
        /// An invalid quality.
        /// </summary>
        Invalid = -1,

        /// <summary>
        /// The default quality.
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
        /// Gamma-corrected blending.
        /// </summary>
        GammaCorrected = 3,

        /// <summary>
        /// Blending that assumes linear values.
        /// </summary>
        AssumeLinear = 4,
    }
}
