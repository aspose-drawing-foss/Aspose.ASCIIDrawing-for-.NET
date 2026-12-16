# Aspose.ASCIIDrawing

Aspose.ASCIIDrawing is a FOSS .NET library for ASCII drawing. API is compatible with [System.Drawing](https://learn.microsoft.com/en-us/dotnet/api/system.drawing), but operates on text instead of image files.

Each pixel of a bitmap is one character of text. You draw with the same `Graphics`, `Pen`, `Brush` and `GraphicsPath`
calls you already know. When you save, you get a picture made of characters that you can print to a console, write to a
log, or paste into a code comment or a Markdown file.

```
                 Units sold, first half of 2026

  250 @ : : : : : : : : : : : : : : : : : : : : : : : : : : : :
      @
      @                                                210
  200 @ : : : : : : : : : : : : : : : : : : : : : : :@@@@@@ : :
      @                              180             @@@@@@
      @                            ======     165    @@@@@@
      @                     140    ======   ======   @@@@@@
  150 @ : : : : : : : : : ======: :====== : ======: :@@@@@@ : :
      @   120             ======   ======   ======   @@@@@@
      @ ======            ======   ======   ======   @@@@@@
  100 @ ======: : : 95: : ======: :====== : ======: :@@@@@@ : :
      @ ======   ======   ======   ======   ======   @@@@@@
      @ ======   ======   ======   ======   ======   @@@@@@
      @ ======   ======   ======   ======   ======   @@@@@@
   50 @ ======: :====== : ======: :====== : ======: :@@@@@@ : :
      @ ======   ======   ======   ======   ======   @@@@@@
      @ ======   ======   ======   ======   ======   @@@@@@
    0 @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
          Jan      Feb      Mar      Apr      May      Jun
```

## Installation

The library targets .NET 10.

```
dotnet add package Aspose.ASCIIDrawing
```

## Quick start

```csharp
using System.Drawing;          // Color, Point, Rectangle and the other primitives
using Aspose.ASCIIDrawing;     // Bitmap, Graphics, Pens, Brushes, Font, StringFormat, ...

var bitmap = new Bitmap(40, 9);   // 40 columns by 9 rows of text

using (var graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    graphics.DrawRectangle(Pens.Black, 0, 0, bitmap.Width - 1, bitmap.Height - 1);

    using var font = new Font("Consolas", 10);
    using var centered = new StringFormat
    {
        Alignment = StringAlignment.Center,
        LineAlignment = StringAlignment.Center,
    };
    graphics.DrawString("Hello, ASCII drawing!\nOne pixel = one character.", font, Brushes.Black,
        new RectangleF(1, 1, bitmap.Width - 2, bitmap.Height - 2), centered);
}

Console.Write(bitmap.ToString());   // or bitmap.Save("hello.txt")
```

Output:

```
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@                                      @
@                                      @
@        Hello, ASCII drawing!         @
@      One pixel = one character.      @
@                                      @
@                                      @
@                                      @
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
```

To port existing System.Drawing code, replace `System.Drawing` types such as `Bitmap`, `Graphics` and `Pen` with the
ones in `Aspose.ASCIIDrawing`. The primitives `Color`, `Point`, `PointF`, `Size`, `Rectangle` and `RectangleF` still come
from `System.Drawing`.

## How pixels become text

- Every pixel stores a 32-bit ARGB color. When the image is saved, each pixel is written as a character from the ramp
  space, `.:-=+*#%@`, from lightest to darkest, chosen by how dark the pixel would look on white paper. Transparent
  pixels and white are spaces, and black is `@`.
- Text drawn with `DrawString` is stored in the pixels as the characters themselves, one character per pixel.
  Saving writes those characters unchanged.
- `Image.Save` writes UTF-8 text: one line per pixel row, one character per pixel. `ToString()` returns the same text.
- `new Bitmap(path)`, `Image.FromFile` and `Image.FromStream` read that format back. Spaces become transparent pixels,
  ramp characters become grays, and any other character becomes black text. Saving a loaded image writes the same text
  again, so you can load hand-made ASCII art and draw on top of it.

## What is supported

| Area | API |
| --- | --- |
| Images | `Bitmap`, `Image`: create, clone, resize, `GetPixel`/`SetPixel`, load and save as text |
| Shapes | `DrawLine(s)`, `DrawRectangle(s)`, `DrawEllipse`, `DrawArc`, `DrawPie`, `DrawPolygon`, `DrawBezier(s)`, `DrawPath`, and the matching `Fill…` methods |
| Pens | width, dash styles and custom dash patterns, dash offset, line caps and arrow anchors, line joins, miter limit; shared `Pens.*` |
| Brushes | `SolidBrush`, `HatchBrush` (all GDI+ hatch styles), `LinearGradientBrush`; shared `Brushes.*` |
| Text | `DrawString` at a point or in a layout rectangle, `StringFormat` alignment, wrapping, clipping and trimming, `MeasureString` |
| Paths and regions | `GraphicsPath` with figures, fill modes, bounds and hit testing; `Region` with union, intersect, exclude, xor and complement |
| Transformations | `Matrix`; translate, scale, rotate, shear and multiply on `Graphics` |
| State | clipping (`SetClip`, `IntersectClip`, `ExcludeClip`, …), `Save`/`Restore`, `CompositingMode`, `RenderingOrigin` |
| Images on images | `DrawImage` at a point, stretched to a rectangle, from a source rectangle or onto a parallelogram; `DrawImageUnscaled` |

## Differences from System.Drawing

Text output has no fonts, no sub-pixel detail and no physical size, so a few things behave differently:

- **Fonts** are accepted but don't affect the output. Text is always one character per pixel, and it always runs left
  to right, even under a rotated or scaled transformation. The transformation only moves where the text starts.
- **Quality settings** are accepted for compatibility but don't change the drawing. This covers `SmoothingMode`,
  `InterpolationMode`, `PixelOffsetMode`, `CompositingQuality`, `TextRenderingHint` and `TextContrast`. Images are
  always scaled by taking the nearest pixel.
- **Units and resolution:** coordinates are always pixels. `PageUnit`, `PageScale` and image resolution can be set and
  read back but don't affect drawing. Methods that take a `GraphicsUnit` accept only `Pixel`, `Display` and `World`.
- **Pixel formats** are accepted, but every bitmap stores 32-bit ARGB pixels plus text.
- **Hatch patterns** are aligned to the image's pixels starting at `RenderingOrigin`, so the world transformation
  doesn't move or scale them.
- **`Dispose`** does nothing, because no object holds unmanaged resources. It is kept so `using` blocks written for
  System.Drawing still compile.

The XML documentation in the package describes the exact behavior of each member.

## Examples

The [Examples](src/Aspose.ASCIIDrawing/Examples) project contains runnable samples: basic shapes, pens and brushes,
text layout, a bar chart, a line chart, a flowchart, an analog clock drawn with transformations, clipping with paths,
and composing ASCII art loaded from text.

```
dotnet run --project src/Aspose.ASCIIDrawing/Examples                  # run all examples
dotnet run --project src/Aspose.ASCIIDrawing/Examples -- --list        # list them
dotnet run --project src/Aspose.ASCIIDrawing/Examples -- Flowchart     # run one
```

Each example prints its drawing and saves it to an `output` folder next to the executable.

## Building and testing

```
dotnet build src/Aspose.ASCIIDrawing/Aspose.ASCIIDrawing.slnx
cd src/Aspose.ASCIIDrawing
dotnet test --project Aspose.ASCIIDrawing.BlackBoxTests
```

## License

[MIT](LICENSE). Copyright © 2026 Aspose Pty. Ltd.
