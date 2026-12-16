namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Accepted for compatibility: images are always scaled by taking the nearest pixel, so the mode does not affect drawing.
    /// </summary>
    public enum InterpolationMode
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
        /// Low-quality interpolation.
        /// </summary>
        Low = 1,

        /// <summary>
        /// High-quality interpolation.
        /// </summary>
        High = 2,

        /// <summary>
        /// Bilinear interpolation.
        /// </summary>
        Bilinear = 3,

        /// <summary>
        /// Bicubic interpolation.
        /// </summary>
        Bicubic = 4,

        /// <summary>
        /// Nearest-neighbor interpolation, which is what this library always does.
        /// </summary>
        NearestNeighbor = 5,

        /// <summary>
        /// High-quality bilinear interpolation.
        /// </summary>
        HighQualityBilinear = 6,

        /// <summary>
        /// High-quality bicubic interpolation.
        /// </summary>
        HighQualityBicubic = 7,
    }
}
