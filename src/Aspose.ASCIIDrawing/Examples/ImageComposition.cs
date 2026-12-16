using System.Drawing;
using System.Text;
using Aspose.ASCIIDrawing;

namespace Examples
{
    /// <summary>
    /// Working with existing ASCII art. Images load from text (a file, a stream or a string), so hand-drawn art can be
    /// used as a sprite: drawn several times, scaled, and combined with generated graphics. Spaces in the art are
    /// transparent, so whatever is behind them shows through.
    /// </summary>
    internal static class ImageComposition
    {
        // Spaces load as transparent pixels, characters of the ramp " .:-=+*#%@" as shades of gray, and any other
        // character as black text.
        private const string TreeArt =
            "   ^   \n" +
            "  /#\\  \n" +
            " /###\\ \n" +
            "/#####\\\n" +
            "  | |  \n";

        public static Bitmap Create()
        {
            using var tree = LoadFromText(TreeArt);

            var scene = new Bitmap(64, 16);
            using (var graphics = Graphics.FromImage(scene))
            {
                using var font = new Font("Consolas", 10);
                graphics.Clear(Color.White);

                // Generated background: a sun and a hill.
                graphics.FillEllipse(Brushes.LightGray, 50, 0, 11, 5);
                graphics.FillEllipse(Brushes.Gainsboro, -10, 9, 50, 14);

                // The loaded art, drawn at its own size in a row...
                for (int i = 0; i < 4; i++)
                {
                    graphics.DrawImage(tree, 2 + i * 8, 15 - tree.Height - i % 2);
                }

                // ...and once stretched to twice its size. Stretching repeats pixels, text included.
                graphics.DrawImage(tree, new Rectangle(40, 5, tree.Width * 2, tree.Height * 2));

                graphics.DrawLine(Pens.Black, 0, 15, scene.Width - 1, 15);
                graphics.DrawString("Forest", font, Brushes.Black, 2, 0);
            }

            // Saving writes the same text ToString() returns, and loading it back gives an identical image.
            using var stream = new MemoryStream();
            scene.Save(stream);
            stream.Position = 0;
            using var reloaded = Image.FromStream(stream);
            if (reloaded.ToString() != scene.ToString())
            {
                throw new InvalidOperationException("The saved image did not load back unchanged.");
            }

            return scene;
        }

        private static Bitmap LoadFromText(string text)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            return new Bitmap(stream);
        }
    }
}
