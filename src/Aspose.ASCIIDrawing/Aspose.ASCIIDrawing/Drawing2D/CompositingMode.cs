namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// How drawn colors combine with the pixels already on the image.
    /// </summary>
    public enum CompositingMode
    {
        /// <summary>
        /// Colors are blended over the image by their alpha; transparent drawing leaves pixels, and their text, unchanged.
        /// </summary>
        SourceOver = 0,

        /// <summary>
        /// Colors replace the pixels they cover, alpha included, so transparent drawing erases. Text is written only where
        /// the color is not transparent.
        /// </summary>
        SourceCopy = 1,
    }
}
