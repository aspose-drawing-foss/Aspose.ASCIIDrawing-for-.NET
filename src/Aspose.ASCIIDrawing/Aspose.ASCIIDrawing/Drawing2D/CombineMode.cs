namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// How a region or clip is combined with another one.
    /// </summary>
    public enum CombineMode
    {
        /// <summary>
        /// The other region replaces this one.
        /// </summary>
        Replace = 0,

        /// <summary>
        /// The area in both regions.
        /// </summary>
        Intersect = 1,

        /// <summary>
        /// The area in either region.
        /// </summary>
        Union = 2,

        /// <summary>
        /// The area in exactly one of the regions.
        /// </summary>
        Xor = 3,

        /// <summary>
        /// The area in this region but not in the other.
        /// </summary>
        Exclude = 4,

        /// <summary>
        /// The area in the other region but not in this one.
        /// </summary>
        Complement = 5,
    }
}
