using Aspose.ASCIIDrawing;

namespace Examples
{
    /// <summary>
    /// Runs the examples: prints each drawing to the console and saves it as a text file in the "output" folder.
    /// Usage: Examples [name...]   Runs the named examples, or all of them when none is named.
    ///        Examples --list      Lists the examples.
    /// </summary>
    internal static class Program
    {
        private static readonly (string Name, string Description, Func<Bitmap> Create)[] All =
        {
            ("QuickStart", "Create a bitmap, draw a frame and centered text, get it as text.", QuickStart.Create),
            ("BasicShapes", "Lines, rectangles, ellipses, polygons, pies and Bezier curves.", BasicShapes.Create),
            ("PensAndBrushes", "Dash styles, pen widths, arrowheads, gray shades, hatches and gradients.", PensAndBrushes.Create),
            ("TextLayout", "Alignment, wrapping, trimming and measuring text.", TextLayout.Create),
            ("BarChart", "A data-driven bar chart with axes, grid lines and labels.", BarChart.Create),
            ("LineChart", "Plotting sampled functions with DrawLines and a legend.", LineChart.Create),
            ("Flowchart", "A diagram of boxes, a decision diamond and arrow connectors.", Flowchart.Create),
            ("Transforms", "An analog clock drawn with rotate, scale and translate transformations.", Transforms.Create),
            ("ClippingAndPaths", "Graphics paths, regions and clipping, text included.", ClippingAndPaths.Create),
            ("ImageComposition", "Loading ASCII art from text, drawing and scaling it, saving and reloading.", ImageComposition.Create),
        };

        private static int Main(string[] args)
        {
            if (args.Contains("--list"))
            {
                foreach (var example in All)
                {
                    Console.WriteLine($"{example.Name,-18} {example.Description}");
                }

                return 0;
            }

            var unknown = args.Where(a => !All.Any(e => e.Name.Equals(a, StringComparison.OrdinalIgnoreCase))).ToList();
            if (unknown.Count > 0)
            {
                Console.Error.WriteLine($"Unknown example(s): {string.Join(", ", unknown)}. Run with --list to see them all.");
                return 1;
            }

            var selected = args.Length == 0
                ? All
                : All.Where(e => args.Contains(e.Name, StringComparer.OrdinalIgnoreCase)).ToArray();

            string outputFolder = Path.Combine(AppContext.BaseDirectory, "output");
            Directory.CreateDirectory(outputFolder);

            foreach (var example in selected)
            {
                using var bitmap = example.Create();
                string file = Path.Combine(outputFolder, example.Name + ".txt");
                bitmap.Save(file);

                Console.WriteLine($"=== {example.Name}: {example.Description}");
                Console.WriteLine(bitmap.ToString());
            }

            Console.WriteLine($"Saved to {outputFolder}");
            return 0;
        }
    }
}
