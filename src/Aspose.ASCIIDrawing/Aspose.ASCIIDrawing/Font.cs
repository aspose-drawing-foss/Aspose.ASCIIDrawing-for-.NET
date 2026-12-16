namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Text is drawn one character per pixel, so the font does not affect the output.
    /// </summary>
    public sealed class Font : IDisposable
    {
        /// <summary>
        /// Creates a font. The size must be finite and greater than zero.
        /// </summary>
        public Font(string familyName, float emSize)
        {
            ArgumentNullException.ThrowIfNull(familyName);

            if (!float.IsFinite(emSize) || emSize <= 0)
            {
                throw new ArgumentException("Font size must be a finite number greater than zero.", nameof(emSize));
            }

            Name = familyName;
            Size = emSize;
        }

        /// <summary>
        /// The family name the font was created with.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The em size the font was created with.
        /// </summary>
        public float Size { get; }

        /// <summary>
        /// Does nothing: a font holds no resources. Kept for compatibility.
        /// </summary>
        public void Dispose()
        {
        }
    }
}
