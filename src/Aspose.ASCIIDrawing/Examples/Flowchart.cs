using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// A small flowchart, the kind of diagram you might paste into a README or a code comment. Boxes are rectangles,
    /// an ellipse and a diamond polygon with centered labels; connectors are lines with arrowheads.
    /// </summary>
    internal static class Flowchart
    {
        public static Bitmap Create()
        {
            var bitmap = new Bitmap(68, 30);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var arrow = new Pen(Color.Black) { EndCap = LineCap.ArrowAnchor };
            graphics.Clear(Color.White);

            // Writes a label centered inside a box's outline.
            void Label(string text, Rectangle box) =>
                graphics.DrawString(text, font, Brushes.Black, new RectangleF(box.X + 1, box.Y + 1, box.Width - 1, box.Height - 1), centered);

            int cx = 22;

            // Start: an ellipse.
            var start = new Rectangle(cx - 8, 0, 16, 4);
            graphics.DrawEllipse(Pens.Black, start);
            Label("Start", start);

            // A process step: a rectangle.
            var read = new Rectangle(cx - 11, 9, 22, 2);
            graphics.DrawRectangle(Pens.Black, read);
            Label("Read request", read);

            // A decision: a diamond, drawn as a polygon.
            var decision = new Rectangle(cx - 12, 16, 24, 6);
            graphics.DrawPolygon(Pens.Black, new[]
            {
                new Point(cx, decision.Top), new Point(decision.Right, decision.Top + 3),
                new Point(cx, decision.Bottom), new Point(decision.Left, decision.Top + 3),
            });
            Label("Valid?", decision);

            // The two outcomes; the error box has a dashed outline to set it apart.
            var respond = new Rectangle(cx - 11, 27, 22, 2);
            graphics.DrawRectangle(Pens.Black, respond);
            Label("Send response", respond);

            var reject = new Rectangle(46, 16, 20, 6);
            using (var dashed = new Pen(Color.Black) { DashStyle = DashStyle.Dash })
            {
                graphics.DrawRectangle(dashed, reject);
            }

            Label("Log error,\nreturn 400", reject);

            // Connectors. The arrowhead's tip is at the line's end point, so each line ends one pixel before the next box.
            graphics.DrawLine(arrow, cx, start.Bottom + 1, cx, read.Top - 1);
            graphics.DrawLine(arrow, cx, read.Bottom + 1, cx, decision.Top - 1);
            graphics.DrawLine(arrow, cx, decision.Bottom + 1, cx, respond.Top - 1);
            graphics.DrawLine(arrow, decision.Right + 1, decision.Top + 3, reject.Left - 1, decision.Top + 3);

            graphics.DrawString("yes", font, Brushes.Black, cx + 3, decision.Bottom + 1);
            graphics.DrawString("no", font, Brushes.Black, decision.Right + 4, decision.Top + 1);

            return bitmap;
        }
    }
}
