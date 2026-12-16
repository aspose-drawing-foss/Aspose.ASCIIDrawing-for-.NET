namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// The unit of a measurement. Images have no physical resolution, so only units that count pixels are supported where
    /// a unit is taken: <see cref="World"/>, <see cref="Display"/> and <see cref="Pixel"/>, which all mean one pixel.
    /// </summary>
    public enum GraphicsUnit
    {
        /// <summary>
        /// The world coordinate system; one pixel.
        /// </summary>
        World = 0,

        /// <summary>
        /// The display's unit; one pixel.
        /// </summary>
        Display = 1,

        /// <summary>
        /// One pixel.
        /// </summary>
        Pixel = 2,

        /// <summary>
        /// A printer's point, 1/72 inch. Not supported.
        /// </summary>
        Point = 3,

        /// <summary>
        /// An inch. Not supported.
        /// </summary>
        Inch = 4,

        /// <summary>
        /// 1/300 inch. Not supported.
        /// </summary>
        Document = 5,

        /// <summary>
        /// A millimeter. Not supported.
        /// </summary>
        Millimeter = 6,
    }
}
