namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Layout options for text. Flags that only matter for fonts and glyphs are accepted for compatibility and have no effect.
    /// </summary>
    [Flags]
    public enum StringFormatFlags
    {
        /// <summary>
        /// Swaps near and far horizontal alignment, so text without other alignment lines up on the right.
        /// </summary>
        DirectionRightToLeft = 0x0001,

        /// <summary>
        /// Has no effect: text always runs left to right.
        /// </summary>
        DirectionVertical = 0x0002,

        /// <summary>
        /// Has no effect.
        /// </summary>
        FitBlackBox = 0x0004,

        /// <summary>
        /// Has no effect: control characters other than line feeds are never shown.
        /// </summary>
        DisplayFormatControl = 0x0020,

        /// <summary>
        /// Has no effect.
        /// </summary>
        NoFontFallback = 0x0400,

        /// <summary>
        /// Counts spaces at the end of lines when measuring and aligning them.
        /// </summary>
        MeasureTrailingSpaces = 0x0800,

        /// <summary>
        /// Lines break only at line feeds, never to fit the width of the layout rectangle.
        /// </summary>
        NoWrap = 0x1000,

        /// <summary>
        /// Has no effect: lines are a whole character tall, so they are always shown whole or not at all.
        /// </summary>
        LineLimit = 0x2000,

        /// <summary>
        /// Text that does not fit the layout rectangle is drawn outside it instead of being cut off.
        /// </summary>
        NoClip = 0x4000,
    }
}
