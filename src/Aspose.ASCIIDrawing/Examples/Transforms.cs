using System.Drawing;
using Aspose.ASCIIDrawing;
using Aspose.ASCIIDrawing.Drawing2D;

namespace Examples
{
    /// <summary>
    /// An analog clock drawn with world transformations. Instead of computing every tick mark's coordinates, the code
    /// draws one mark and rotates the coordinate system between marks, using Save and Restore to undo the rotation.
    /// The same trick fixes the aspect ratio: terminal characters are about twice as tall as they are wide, so the
    /// whole drawing is stretched 2:1 horizontally to make the circle look round.
    /// </summary>
    internal static class Transforms
    {
        public static Bitmap Create()
        {
            const float radius = 11;
            var time = new TimeOnly(10, 8);

            var bitmap = new Bitmap(50, 27);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font("Consolas", 10);
            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            graphics.Clear(Color.White);

            // Origin at the center of the dial, x stretched 2:1. Transformations apply in reverse order of the calls:
            // points are scaled first, then moved.
            graphics.TranslateTransform(bitmap.Width / 2f, radius + 1.5f);
            graphics.ScaleTransform(2, 1);

            graphics.DrawEllipse(Pens.Black, -radius - 1, -radius - 1, 2 * radius + 2, 2 * radius + 2);

            // Twelve hour marks: draw one at 12 o'clock, rotate by 30 degrees, repeat.
            for (int hour = 1; hour <= 12; hour++)
            {
                GraphicsState state = graphics.Save();
                graphics.RotateTransform(hour * 30);
                if (hour % 3 == 0)
                {
                    // Text is never rotated or stretched, only its anchor point is moved by the transformation.
                    graphics.DrawString(hour.ToString(), font, Brushes.Black, 0, -radius + 1.5f, centered);
                }
                else
                {
                    graphics.DrawLine(Pens.Gray, 0, -radius, 0, -radius + 1);
                }

                graphics.Restore(state);
            }

            // The hands: each one is drawn pointing up and rotated into place.
            DrawHand(graphics, (time.Hour % 12 + time.Minute / 60f) * 30, radius * 0.55f, Pens.Black);
            DrawHand(graphics, time.Minute * 6, radius * 0.85f, Pens.DimGray);

            graphics.ResetTransform();
            graphics.DrawString(time.ToString("HH:mm"), font, Brushes.Black, bitmap.Width / 2f, bitmap.Height - 1, centered);

            return bitmap;
        }

        private static void DrawHand(Graphics graphics, float angle, float length, Pen pen)
        {
            GraphicsState state = graphics.Save();
            graphics.RotateTransform(angle);
            graphics.DrawLine(pen, 0, 0, 0, -length);
            graphics.Restore(state);
        }
    }
}
