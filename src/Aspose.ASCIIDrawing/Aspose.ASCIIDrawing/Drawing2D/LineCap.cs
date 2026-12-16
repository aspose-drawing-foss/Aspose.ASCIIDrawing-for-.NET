namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// The shape drawn at the start or end of an open line. <see cref="Square"/>, <see cref="Round"/> and
    /// <see cref="Triangle"/> extend the line by half its width, so they only show on pens wider than one pixel. Anchors are
    /// drawn on every pen, centered on the end point and twice the pen's width across (twice one pixel for thinner pens);
    /// the arrow's tip is at the end point.
    /// </summary>
    public enum LineCap
    {
        /// <summary>
        /// The line stops at its end point.
        /// </summary>
        Flat = 0,

        /// <summary>
        /// A square end that extends past the end point by half the line's width.
        /// </summary>
        Square = 1,

        /// <summary>
        /// A rounded end that extends past the end point by half the line's width.
        /// </summary>
        Round = 2,

        /// <summary>
        /// A pointed end that extends past the end point by half the line's width.
        /// </summary>
        Triangle = 3,

        /// <summary>
        /// No anchor; drawn like <see cref="Flat"/>.
        /// </summary>
        NoAnchor = 0x10,

        /// <summary>
        /// A square anchor.
        /// </summary>
        SquareAnchor = 0x11,

        /// <summary>
        /// A round anchor.
        /// </summary>
        RoundAnchor = 0x12,

        /// <summary>
        /// A diamond anchor.
        /// </summary>
        DiamondAnchor = 0x13,

        /// <summary>
        /// An arrowhead pointing away from the line.
        /// </summary>
        ArrowAnchor = 0x14,

        /// <summary>
        /// Drawn like <see cref="Flat"/>: custom caps are not supported.
        /// </summary>
        Custom = 0xff,

        /// <summary>
        /// The bits that mark anchors. As a cap it is drawn like <see cref="Flat"/>.
        /// </summary>
        AnchorMask = 0xf0,
    }
}
