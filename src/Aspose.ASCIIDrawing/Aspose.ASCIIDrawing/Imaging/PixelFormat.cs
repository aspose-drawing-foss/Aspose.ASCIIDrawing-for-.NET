namespace Aspose.ASCIIDrawing.Imaging
{
    /// <summary>
    /// Accepted for compatibility with the GDI+ values: every bitmap stores 32-bit ARGB pixels plus text, whatever format
    /// it was created with.
    /// </summary>
    public enum PixelFormat
    {
        /// <summary>
        /// Flag: the pixels are indexes into a color palette.
        /// </summary>
        Indexed = 0x00010000,

        /// <summary>
        /// Flag: the pixels hold GDI colors.
        /// </summary>
        Gdi = 0x00020000,

        /// <summary>
        /// Flag: the pixels have an alpha component.
        /// </summary>
        Alpha = 0x00040000,

        /// <summary>
        /// Flag: the pixels have a premultiplied alpha component.
        /// </summary>
        PAlpha = 0x00080000,

        /// <summary>
        /// Flag: extended color depth.
        /// </summary>
        Extended = 0x00100000,

        /// <summary>
        /// Flag: the default 32-bit ARGB format.
        /// </summary>
        Canonical = 0x00200000,

        /// <summary>
        /// No format given.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// No format given; the same as <see cref="Undefined"/>.
        /// </summary>
        DontCare = 0,

        /// <summary>
        /// 1 bit per pixel, indexed.
        /// </summary>
        Format1bppIndexed = 0x00030101,

        /// <summary>
        /// 4 bits per pixel, indexed.
        /// </summary>
        Format4bppIndexed = 0x00030402,

        /// <summary>
        /// 8 bits per pixel, indexed.
        /// </summary>
        Format8bppIndexed = 0x00030803,

        /// <summary>
        /// 16 bits per pixel, 65536 shades of gray.
        /// </summary>
        Format16bppGrayScale = 0x00101004,

        /// <summary>
        /// 16 bits per pixel: 5 bits each for red, green and blue.
        /// </summary>
        Format16bppRgb555 = 0x00021005,

        /// <summary>
        /// 16 bits per pixel: 5 bits for red, 6 for green and 5 for blue.
        /// </summary>
        Format16bppRgb565 = 0x00021006,

        /// <summary>
        /// 16 bits per pixel: 1 bit for alpha and 5 bits each for red, green and blue.
        /// </summary>
        Format16bppArgb1555 = 0x00061007,

        /// <summary>
        /// 24 bits per pixel: 8 bits each for red, green and blue.
        /// </summary>
        Format24bppRgb = 0x00021808,

        /// <summary>
        /// 32 bits per pixel: 8 bits each for red, green and blue; 8 bits unused.
        /// </summary>
        Format32bppRgb = 0x00022009,

        /// <summary>
        /// 32 bits per pixel: 8 bits each for alpha, red, green and blue. This is how every bitmap stores its pixels.
        /// </summary>
        Format32bppArgb = 0x0026200A,

        /// <summary>
        /// 32 bits per pixel: 8 bits each for alpha, red, green and blue, with premultiplied alpha.
        /// </summary>
        Format32bppPArgb = 0x000E200B,

        /// <summary>
        /// 48 bits per pixel: 16 bits each for red, green and blue.
        /// </summary>
        Format48bppRgb = 0x0010300C,

        /// <summary>
        /// 64 bits per pixel: 16 bits each for alpha, red, green and blue.
        /// </summary>
        Format64bppArgb = 0x0034400D,

        /// <summary>
        /// 64 bits per pixel: 16 bits each for alpha, red, green and blue, with premultiplied alpha.
        /// </summary>
        Format64bppPArgb = 0x001C400E,

        /// <summary>
        /// The highest format index, as in GDI+.
        /// </summary>
        Max = 15,
    }
}
