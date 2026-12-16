namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    /// <summary>
    /// Helpers that observe images only through the public API.
    /// </summary>
    internal static class TestImage
    {
        /// <summary>
        /// Creates a transparent bitmap and draws on it.
        /// </summary>
        public static Bitmap Draw(int width, int height, Action<Graphics> draw)
        {
            var bitmap = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                draw(graphics);
            }

            return bitmap;
        }

        /// <summary>
        /// Renders the bitmap as rows of '#' for painted (non-transparent) pixels and '.' for untouched ones.
        /// </summary>
        public static string Mask(Bitmap bitmap)
        {
            var rows = new string[bitmap.Height];
            for (int y = 0; y < bitmap.Height; y++)
            {
                var row = new char[bitmap.Width];
                for (int x = 0; x < bitmap.Width; x++)
                {
                    row[x] = bitmap.GetPixel(x, y).A != 0 ? '#' : '.';
                }

                rows[y] = new string(row);
            }

            return string.Join("\n", rows);
        }

        public static void AssertMask(Bitmap bitmap, params string[] expectedRows)
        {
            Assert.Equal(string.Join("\n", expectedRows), Mask(bitmap));
        }

        public static void AssertNothingPainted(Bitmap bitmap)
        {
            Assert.DoesNotContain('#', Mask(bitmap));
        }

        public static string SaveToString(Image image)
        {
            string path = Path.Combine(Path.GetTempPath(), $"Aspose.ASCIIDrawing.{Guid.NewGuid():N}.txt");
            try
            {
                image.Save(path);
                return File.ReadAllText(path);
            }
            finally
            {
                File.Delete(path);
            }
        }

        public static string[] SaveToLines(Image image)
        {
            string text = SaveToString(image);
            Assert.EndsWith(Environment.NewLine, text);
            return text[..^Environment.NewLine.Length].Split(Environment.NewLine);
        }
    }
}
