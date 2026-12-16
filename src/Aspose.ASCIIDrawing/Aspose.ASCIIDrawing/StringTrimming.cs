namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// How a line is shortened when it is wider than the layout rectangle, or when it is the last line shown and more text
    /// did not fit. Ellipses are three periods.
    /// </summary>
    public enum StringTrimming
    {
        /// <summary>
        /// Lines are not shortened; the layout rectangle cuts them off.
        /// </summary>
        None = 0,

        /// <summary>
        /// Lines end at the last character that fits.
        /// </summary>
        Character = 1,

        /// <summary>
        /// Lines end at the last word that fits, or the last character if not even one word fits.
        /// </summary>
        Word = 2,

        /// <summary>
        /// Lines end with an ellipsis after the last character that fits.
        /// </summary>
        EllipsisCharacter = 3,

        /// <summary>
        /// Lines end with an ellipsis after the last word that fits.
        /// </summary>
        EllipsisWord = 4,

        /// <summary>
        /// The middle of the line is replaced with an ellipsis, keeping as much as possible of the part after the last
        /// slash or backslash.
        /// </summary>
        EllipsisPath = 5,
    }
}
