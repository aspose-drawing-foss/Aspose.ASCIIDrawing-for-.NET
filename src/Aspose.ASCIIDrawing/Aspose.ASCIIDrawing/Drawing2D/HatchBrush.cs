using System.ComponentModel;
using System.Drawing;

namespace Aspose.ASCIIDrawing.Drawing2D
{
    /// <summary>
    /// Fills with an 8 by 8 pixel pattern in two colors. Patterns are aligned to the image's pixels, starting at
    /// <see cref="Graphics.RenderingOrigin"/>, so the world transformation neither moves nor scales them, and areas filled
    /// next to each other continue the same pattern.
    /// </summary>
    public sealed class HatchBrush : Brush
    {
        private const int Size = 8;

        // An 8 by 8 ordered-dither matrix: filling the cells below n gives n of 64 pixels, spread evenly.
        private static readonly int[] Dither =
        {
            0, 32, 8, 40, 2, 34, 10, 42,
            48, 16, 56, 24, 50, 18, 58, 26,
            12, 44, 4, 36, 14, 46, 6, 38,
            60, 28, 52, 20, 62, 30, 54, 22,
            3, 35, 11, 43, 1, 33, 9, 41,
            51, 19, 59, 27, 49, 17, 57, 25,
            15, 47, 7, 39, 13, 45, 5, 37,
            63, 31, 55, 23, 61, 29, 53, 21,
        };

        private static readonly bool[][] Patterns = CreatePatterns();

        /// <summary>
        /// Creates a hatch brush with an opaque black background, as in GDI+.
        /// </summary>
        public HatchBrush(HatchStyle hatchstyle, Color foreColor)
            : this(hatchstyle, foreColor, Color.FromArgb(255, 0, 0, 0))
        {
        }

        /// <summary>
        /// Creates a hatch brush. Without a background color it is opaque black, as in GDI+.
        /// </summary>
        public HatchBrush(HatchStyle hatchstyle, Color foreColor, Color backColor)
        {
            if (hatchstyle < HatchStyle.Horizontal || hatchstyle > HatchStyle.SolidDiamond)
            {
                throw new InvalidEnumArgumentException(nameof(hatchstyle), (int)hatchstyle, typeof(HatchStyle));
            }

            HatchStyle = hatchstyle;
            ForegroundColor = foreColor;
            BackgroundColor = backColor;
        }

        /// <summary>
        /// The pattern.
        /// </summary>
        public HatchStyle HatchStyle { get; }

        /// <summary>
        /// The color of the pattern's lines and dots.
        /// </summary>
        public Color ForegroundColor { get; }

        /// <summary>
        /// The color of the pixels between the pattern's lines and dots.
        /// </summary>
        public Color BackgroundColor { get; }

        /// <summary>
        /// Creates a brush with the same pattern and colors.
        /// </summary>
        public override object Clone()
        {
            return new HatchBrush(HatchStyle, ForegroundColor, BackgroundColor);
        }

        internal override Color GetColor(int x, int y, in BrushContext context)
        {
            int column = Mod(x - context.RenderingOrigin.X);
            int row = Mod(y - context.RenderingOrigin.Y);
            return Patterns[(int)HatchStyle][row * Size + column] ? ForegroundColor : BackgroundColor;
        }

        private static int Mod(int value)
        {
            return ((value % Size) + Size) % Size;
        }

        private static bool[][] CreatePatterns()
        {
            var patterns = new bool[(int)HatchStyle.SolidDiamond + 1][];
            void Define(HatchStyle style, Func<int, int, bool> isForeground)
            {
                var pattern = new bool[Size * Size];
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        pattern[y * Size + x] = isForeground(x, y);
                    }
                }

                patterns[(int)style] = pattern;
            }

            void Draw(HatchStyle style, params string[] rows)
            {
                Define(style, (x, y) => rows[y][x] == '#');
            }

            // Downward diagonals run like '\' and upward ones like '/'.
            static bool Down(int x, int y, int period) => ((x - y) % period + period) % period == 0;
            static bool Up(int x, int y, int period) => (x + y + 1) % period == 0;

            Define(HatchStyle.Horizontal, (x, y) => y == 0);
            Define(HatchStyle.Vertical, (x, y) => x == 0);
            Define(HatchStyle.ForwardDiagonal, (x, y) => Down(x, y, 8));
            Define(HatchStyle.BackwardDiagonal, (x, y) => Up(x, y, 8));
            Define(HatchStyle.Cross, (x, y) => x == 0 || y == 0);
            Define(HatchStyle.DiagonalCross, (x, y) => Down(x, y, 8) || Up(x, y, 8));

            foreach (var (style, percent) in new[]
            {
                (HatchStyle.Percent05, 5), (HatchStyle.Percent10, 10), (HatchStyle.Percent20, 20), (HatchStyle.Percent25, 25),
                (HatchStyle.Percent30, 30), (HatchStyle.Percent40, 40), (HatchStyle.Percent50, 50), (HatchStyle.Percent60, 60),
                (HatchStyle.Percent70, 70), (HatchStyle.Percent75, 75), (HatchStyle.Percent80, 80), (HatchStyle.Percent90, 90),
            })
            {
                int count = (int)Math.Round(percent * Size * Size / 100.0);
                Define(style, (x, y) => Dither[y * Size + x] < count);
            }

            Define(HatchStyle.LightDownwardDiagonal, (x, y) => Down(x, y, 4));
            Define(HatchStyle.LightUpwardDiagonal, (x, y) => Up(x, y, 4));
            Define(HatchStyle.DarkDownwardDiagonal, (x, y) => Down(x, y, 4) || Down(x - 1, y, 4));
            Define(HatchStyle.DarkUpwardDiagonal, (x, y) => Up(x, y, 4) || Up(x + 1, y, 4));
            Define(HatchStyle.WideDownwardDiagonal, (x, y) => Down(x, y, 8) || Down(x - 1, y, 8) || Down(x - 2, y, 8));
            Define(HatchStyle.WideUpwardDiagonal, (x, y) => Up(x, y, 8) || Up(x + 1, y, 8) || Up(x + 2, y, 8));
            Define(HatchStyle.LightVertical, (x, y) => x % 4 == 0);
            Define(HatchStyle.LightHorizontal, (x, y) => y % 4 == 0);
            Define(HatchStyle.NarrowVertical, (x, y) => x % 2 == 0);
            Define(HatchStyle.NarrowHorizontal, (x, y) => y % 2 == 0);
            Define(HatchStyle.DarkVertical, (x, y) => x % 4 < 2);
            Define(HatchStyle.DarkHorizontal, (x, y) => y % 4 < 2);
            Define(HatchStyle.DashedDownwardDiagonal, (x, y) => Down(x, y, 4) && y % 4 < 2);
            Define(HatchStyle.DashedUpwardDiagonal, (x, y) => Up(x, y, 4) && y % 4 < 2);
            Define(HatchStyle.DashedHorizontal, (x, y) => (y == 0 && x < 4) || (y == 4 && x >= 4));
            Define(HatchStyle.DashedVertical, (x, y) => (x == 0 && y < 4) || (x == 4 && y >= 4));

            Draw(HatchStyle.SmallConfetti,
                "#.......",
                "....#...",
                ".......#",
                "..#.....",
                "......#.",
                ".#......",
                ".....#..",
                "...#....");
            Draw(HatchStyle.LargeConfetti,
                "##......",
                "##......",
                "....##..",
                "....##..",
                "......##",
                "......##",
                "..##....",
                "..##....");

            int[] zigZag = { 0, 1, 2, 3, 3, 2, 1, 0 };
            Define(HatchStyle.ZigZag, (x, y) => y % 4 == zigZag[x]);
            Draw(HatchStyle.Wave,
                "##.....#",
                "..#...#.",
                "...###..",
                "........",
                "##.....#",
                "..#...#.",
                "...###..",
                "........");
            Draw(HatchStyle.DiagonalBrick,
                ".......#",
                "......#.",
                ".....#..",
                "....#...",
                "...##...",
                "..#..#..",
                ".#....#.",
                "#......#");
            Draw(HatchStyle.HorizontalBrick,
                "########",
                "#.......",
                "#.......",
                "#.......",
                "########",
                "....#...",
                "....#...",
                "....#...");

            // Basket weave: 4 by 4 blocks of horizontal and vertical threads in turn.
            Define(HatchStyle.Weave, (x, y) => (x / 4 + y / 4) % 2 == 0 ? y % 2 == 0 : x % 2 == 0);
            Define(HatchStyle.Plaid, (x, y) => (x < 2 && y < 2) || ((x < 2 || y < 2) && (x + y) % 2 == 0));
            Draw(HatchStyle.Divot,
                "........",
                "...#....",
                "....#...",
                "...#....",
                "........",
                ".......#",
                "#.......",
                ".......#");
            Define(HatchStyle.DottedGrid, (x, y) => (x == 0 && y % 2 == 0) || (y == 0 && x % 2 == 0));
            Define(HatchStyle.DottedDiamond, (x, y) => (Down(x, y, 8) || Up(x, y, 8)) && x % 2 == 0);
            Draw(HatchStyle.Shingle,
                "#......#",
                ".#....#.",
                "..####..",
                "........",
                "...##...",
                "..#..#..",
                "##....##",
                "........");
            Define(HatchStyle.Trellis, (x, y) => Down(x, y, 4) || Up(x, y, 4));
            Define(HatchStyle.Sphere, (x, y) => Square(2 * x - 7) + Square(2 * y - 7) <= 50 && Square(2 * x - 5) + Square(2 * y - 5) > 2);
            Define(HatchStyle.SmallGrid, (x, y) => x % 4 == 0 || y % 4 == 0);
            Define(HatchStyle.SmallCheckerBoard, (x, y) => (x / 2 + y / 2) % 2 == 0);
            Define(HatchStyle.LargeCheckerBoard, (x, y) => (x / 4 + y / 4) % 2 == 0);
            Define(HatchStyle.OutlinedDiamond, (x, y) => Math.Abs(2 * x - 7) + Math.Abs(2 * y - 7) == 8);
            Define(HatchStyle.SolidDiamond, (x, y) => Math.Abs(2 * x - 7) + Math.Abs(2 * y - 7) <= 8);
            return patterns;
        }

        private static int Square(int value)
        {
            return value * value;
        }
    }
}
