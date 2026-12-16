namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// How a gradient continues beyond its end points.
    /// </summary>
    public enum WrapMode
    {
        /// <summary>
        /// The gradient repeats.
        /// </summary>
        Tile = 0,

        /// <summary>
        /// The gradient repeats, every other copy mirrored, so it runs back and forth.
        /// </summary>
        TileFlipX = 1,

        /// <summary>
        /// Like <see cref="TileFlipX"/>: a linear gradient has only one direction to mirror.
        /// </summary>
        TileFlipY = 2,

        /// <summary>
        /// Like <see cref="TileFlipX"/>: a linear gradient has only one direction to mirror.
        /// </summary>
        TileFlipXY = 3,

        /// <summary>
        /// Not allowed for linear gradients, as in GDI+.
        /// </summary>
        Clamp = 4,
    }
}
