using System.ComponentModel;

namespace Aspose.ASCIIDrawing.BlackBoxTests
{
    public class StringFormatTests
    {
        [Fact]
        public void DefaultConstructor_HasDefaults()
        {
            using var format = new StringFormat();

            Assert.Equal(StringAlignment.Near, format.Alignment);
            Assert.Equal(StringAlignment.Near, format.LineAlignment);
            Assert.Equal((StringFormatFlags)0, format.FormatFlags);
            Assert.Equal(StringTrimming.Character, format.Trimming);
        }

        [Fact]
        public void FlagsConstructors_SetFlags()
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
            using var withLanguage = new StringFormat(StringFormatFlags.NoWrap, 1033);

            Assert.Equal(StringFormatFlags.NoWrap | StringFormatFlags.NoClip, format.FormatFlags);
            Assert.Equal(StringFormatFlags.NoWrap, withLanguage.FormatFlags);
        }

        [Fact]
        public void CopyConstructorAndClone_CopyEverythingIndependently()
        {
            using var format = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Far,
                Trimming = StringTrimming.EllipsisWord,
            };

            using var copy = new StringFormat(format);
            using var clone = (StringFormat)format.Clone();
            format.Alignment = StringAlignment.Near;
            format.FormatFlags = 0;

            foreach (var other in new[] { copy, clone })
            {
                Assert.Equal(StringAlignment.Center, other.Alignment);
                Assert.Equal(StringAlignment.Far, other.LineAlignment);
                Assert.Equal(StringTrimming.EllipsisWord, other.Trimming);
                Assert.Equal(StringFormatFlags.NoWrap, other.FormatFlags);
            }
        }

        [Fact]
        public void GenericDefault_IsANewDefaultFormatEachTime()
        {
            var format = StringFormat.GenericDefault;
            format.Alignment = StringAlignment.Far;

            Assert.Equal(StringAlignment.Near, StringFormat.GenericDefault.Alignment);
            Assert.Equal(StringTrimming.Character, StringFormat.GenericDefault.Trimming);
        }

        [Fact]
        public void GenericTypographic_DoesNotClipOrTrim()
        {
            var format = StringFormat.GenericTypographic;

            Assert.Equal(StringFormatFlags.FitBlackBox | StringFormatFlags.LineLimit | StringFormatFlags.NoClip, format.FormatFlags);
            Assert.Equal(StringTrimming.None, format.Trimming);
            Assert.NotSame(format, StringFormat.GenericTypographic);
        }

        [Fact]
        public void InvalidValues_Throw()
        {
            using var format = new StringFormat();

            Assert.Throws<InvalidEnumArgumentException>(() => format.Alignment = (StringAlignment)3);
            Assert.Throws<InvalidEnumArgumentException>(() => format.LineAlignment = (StringAlignment)(-1));
            Assert.Throws<InvalidEnumArgumentException>(() => format.Trimming = (StringTrimming)6);
            Assert.Equal("format", Assert.Throws<ArgumentNullException>(() => new StringFormat(null!)).ParamName);
        }
    }
}
