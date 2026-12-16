namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// The 8 by 8 pixel patterns of <see cref="HatchBrush"/>. The values and names match GDI+; the patterns are this
    /// library's own drawings of what the names describe. "Downward" diagonals run from the upper left to the lower right.
    /// </summary>
    public enum HatchStyle
    {
        /// <summary>
        /// Horizontal lines.
        /// </summary>
        Horizontal = 0,

        /// <summary>
        /// Vertical lines.
        /// </summary>
        Vertical = 1,

        /// <summary>
        /// Diagonal lines from the upper left to the lower right.
        /// </summary>
        ForwardDiagonal = 2,

        /// <summary>
        /// Diagonal lines from the upper right to the lower left.
        /// </summary>
        BackwardDiagonal = 3,

        /// <summary>
        /// Crossed horizontal and vertical lines.
        /// </summary>
        Cross = 4,

        /// <summary>
        /// The same as <see cref="Cross"/>.
        /// </summary>
        LargeGrid = 4,

        /// <summary>
        /// Crossed diagonal lines.
        /// </summary>
        DiagonalCross = 5,

        /// <summary>
        /// 5 percent of the pixels in the foreground color, spread evenly; the other Percent styles likewise.
        /// </summary>
        Percent05 = 6,
        /// <summary>
        /// 10 percent of the pixels in the foreground color.
        /// </summary>
        Percent10 = 7,

        /// <summary>
        /// 20 percent of the pixels in the foreground color.
        /// </summary>
        Percent20 = 8,

        /// <summary>
        /// 25 percent of the pixels in the foreground color.
        /// </summary>
        Percent25 = 9,

        /// <summary>
        /// 30 percent of the pixels in the foreground color.
        /// </summary>
        Percent30 = 10,

        /// <summary>
        /// 40 percent of the pixels in the foreground color.
        /// </summary>
        Percent40 = 11,

        /// <summary>
        /// 50 percent of the pixels in the foreground color.
        /// </summary>
        Percent50 = 12,

        /// <summary>
        /// 60 percent of the pixels in the foreground color.
        /// </summary>
        Percent60 = 13,

        /// <summary>
        /// 70 percent of the pixels in the foreground color.
        /// </summary>
        Percent70 = 14,

        /// <summary>
        /// 75 percent of the pixels in the foreground color.
        /// </summary>
        Percent75 = 15,

        /// <summary>
        /// 80 percent of the pixels in the foreground color.
        /// </summary>
        Percent80 = 16,

        /// <summary>
        /// 90 percent of the pixels in the foreground color.
        /// </summary>
        Percent90 = 17,

        /// <summary>
        /// Thin, closely spaced downward diagonal lines.
        /// </summary>
        LightDownwardDiagonal = 18,

        /// <summary>
        /// Thin, closely spaced upward diagonal lines.
        /// </summary>
        LightUpwardDiagonal = 19,

        /// <summary>
        /// Thick, closely spaced downward diagonal lines.
        /// </summary>
        DarkDownwardDiagonal = 20,

        /// <summary>
        /// Thick, closely spaced upward diagonal lines.
        /// </summary>
        DarkUpwardDiagonal = 21,

        /// <summary>
        /// Wide, widely spaced downward diagonal lines.
        /// </summary>
        WideDownwardDiagonal = 22,

        /// <summary>
        /// Wide, widely spaced upward diagonal lines.
        /// </summary>
        WideUpwardDiagonal = 23,

        /// <summary>
        /// Thin, closely spaced vertical lines.
        /// </summary>
        LightVertical = 24,

        /// <summary>
        /// Thin, closely spaced horizontal lines.
        /// </summary>
        LightHorizontal = 25,

        /// <summary>
        /// Vertical lines closer together than <see cref="LightVertical"/>.
        /// </summary>
        NarrowVertical = 26,

        /// <summary>
        /// Horizontal lines closer together than <see cref="LightHorizontal"/>.
        /// </summary>
        NarrowHorizontal = 27,

        /// <summary>
        /// Thick, closely spaced vertical lines.
        /// </summary>
        DarkVertical = 28,

        /// <summary>
        /// Thick, closely spaced horizontal lines.
        /// </summary>
        DarkHorizontal = 29,

        /// <summary>
        /// Dashed downward diagonal lines.
        /// </summary>
        DashedDownwardDiagonal = 30,

        /// <summary>
        /// Dashed upward diagonal lines.
        /// </summary>
        DashedUpwardDiagonal = 31,

        /// <summary>
        /// Dashed horizontal lines.
        /// </summary>
        DashedHorizontal = 32,

        /// <summary>
        /// Dashed vertical lines.
        /// </summary>
        DashedVertical = 33,

        /// <summary>
        /// Small scattered dots, like confetti.
        /// </summary>
        SmallConfetti = 34,

        /// <summary>
        /// Larger scattered dots than <see cref="SmallConfetti"/>.
        /// </summary>
        LargeConfetti = 35,

        /// <summary>
        /// Horizontal zigzag lines.
        /// </summary>
        ZigZag = 36,

        /// <summary>
        /// Horizontal wavy lines.
        /// </summary>
        Wave = 37,

        /// <summary>
        /// Layered bricks running diagonally.
        /// </summary>
        DiagonalBrick = 38,

        /// <summary>
        /// Layered bricks running horizontally.
        /// </summary>
        HorizontalBrick = 39,

        /// <summary>
        /// A woven-material pattern.
        /// </summary>
        Weave = 40,

        /// <summary>
        /// A plaid pattern.
        /// </summary>
        Plaid = 41,

        /// <summary>
        /// Divots, like turf.
        /// </summary>
        Divot = 42,

        /// <summary>
        /// Crossed horizontal and vertical dotted lines.
        /// </summary>
        DottedGrid = 43,

        /// <summary>
        /// Crossed diagonal dotted lines.
        /// </summary>
        DottedDiamond = 44,

        /// <summary>
        /// Overlapping diagonal shingles.
        /// </summary>
        Shingle = 45,

        /// <summary>
        /// A trellis pattern.
        /// </summary>
        Trellis = 46,

        /// <summary>
        /// Spheres laid next to each other.
        /// </summary>
        Sphere = 47,

        /// <summary>
        /// Crossed horizontal and vertical lines, closer together than <see cref="Cross"/>.
        /// </summary>
        SmallGrid = 48,

        /// <summary>
        /// A small checkerboard.
        /// </summary>
        SmallCheckerBoard = 49,

        /// <summary>
        /// A large checkerboard.
        /// </summary>
        LargeCheckerBoard = 50,

        /// <summary>
        /// Crossed diagonal lines forming outlined diamonds.
        /// </summary>
        OutlinedDiamond = 51,

        /// <summary>
        /// A checkerboard placed diagonally, forming solid diamonds.
        /// </summary>
        SolidDiamond = 52,

        /// <summary>
        /// The lowest style, <see cref="Horizontal"/>.
        /// </summary>
        Min = 0,

        /// <summary>
        /// 4, as in GDI+, although higher styles exist.
        /// </summary>
        Max = 4,
    }
}
