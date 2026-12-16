namespace Aspose.ASCIIDrawing
{
    /// <summary>
    /// Breaks text into lines of one-character cells for a box of a given number of columns and rows, either of which may
    /// be unlimited. Line feeds start a new line and other control characters are dropped. Lines wrap at spaces, or inside
    /// a word that is wider than the box; the spaces at a break are dropped.
    /// </summary>
    internal sealed class TextLayout
    {
        private const string Ellipsis = "...";

        private TextLayout(List<Line> lines, int charactersFitted, StringFormat format)
        {
            Lines = lines;
            CharactersFitted = charactersFitted;
            bool measureTrailingSpaces = format.HasFlag(StringFormatFlags.MeasureTrailingSpaces);
            foreach (var line in lines)
            {
                line.Length = measureTrailingSpaces ? line.Cells.Count : line.Cells.FindLastIndex(c => c.Char != ' ') + 1;
            }

            Width = lines.Count == 0 ? 0 : lines.Max(l => l.Length);
        }

        public List<Line> Lines { get; }

        /// <summary>
        /// How many characters of the text, from its start, the shown lines hold.
        /// </summary>
        public int CharactersFitted { get; }

        /// <summary>
        /// The length of the longest line, in characters.
        /// </summary>
        public int Width { get; }

        public static TextLayout Create(string text, int? columns, int? rows, StringFormat format)
        {
            var lines = new List<Line>();
            foreach (var paragraph in Paragraphs(text))
            {
                if (columns is int width && !format.HasFlag(StringFormatFlags.NoWrap))
                {
                    lines.AddRange(Wrap(paragraph, width));
                }
                else
                {
                    lines.Add(paragraph);
                }
            }

            bool clip = !format.HasFlag(StringFormatFlags.NoClip);
            bool truncated = clip && rows is int height && lines.Count > height;
            if (truncated)
            {
                lines.RemoveRange(rows!.Value, lines.Count - rows.Value);
            }

            bool trimmed = false;
            for (int i = 0; i < lines.Count; i++)
            {
                bool more = truncated && i == lines.Count - 1;
                var cells = Trim(lines[i].Cells, columns, format.Trimming, more);
                if (cells != lines[i].Cells)
                {
                    lines[i] = new Line(cells, lines[i].Start);
                    trimmed = true;
                }
            }

            int fitted = text.Length;
            if (truncated || trimmed)
            {
                var last = lines[^1];
                int lastSource = last.Cells.Count == 0 ? -1 : last.Cells.Max(c => c.Source);
                fitted = lastSource < 0 ? last.Start : lastSource + 1;
            }

            return new TextLayout(lines, fitted, format);
        }

        private static List<Line> Paragraphs(string text)
        {
            var paragraphs = new List<Line> { new(new List<Cell>(), 0) };
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\n')
                {
                    paragraphs.Add(new Line(new List<Cell>(), i + 1));
                }
                else if (!char.IsControl(text[i]))
                {
                    paragraphs[^1].Cells.Add(new Cell(text[i], i));
                }
            }

            return paragraphs;
        }

        private static IEnumerable<Line> Wrap(Line paragraph, int columns)
        {
            var cells = paragraph.Cells;
            int start = 0;
            int lineStart = paragraph.Start;
            while (true)
            {
                if (cells.Count - start <= columns)
                {
                    yield return new Line(cells.GetRange(start, cells.Count - start), lineStart);
                    yield break;
                }

                // Break at the last run of spaces that starts within the line and follows a word.
                int end = start + columns;
                int next = end;
                for (int i = start + columns; i > start; i--)
                {
                    if (cells[i].Char == ' ' && cells[i - 1].Char != ' ')
                    {
                        end = i;
                        next = i;
                        while (next < cells.Count && cells[next].Char == ' ')
                        {
                            next++;
                        }

                        break;
                    }
                }

                yield return new Line(cells.GetRange(start, end - start), lineStart);
                if (next >= cells.Count)
                {
                    yield break;
                }

                start = next;
                lineStart = cells[next].Source;
            }
        }

        // Returns the cells unchanged when the line needs no trimming. `more` marks the last line shown when more text did not fit.
        private static List<Cell> Trim(List<Cell> cells, int? columns, StringTrimming trimming, bool more)
        {
            bool tooWide = columns is int limit && cells.Count > limit;
            if (!tooWide && !more)
            {
                return cells;
            }

            int room = columns ?? int.MaxValue;
            switch (trimming)
            {
                case StringTrimming.Character:
                    return tooWide ? cells.GetRange(0, room) : cells;

                case StringTrimming.Word:
                    return tooWide ? CutAtWord(cells, room) : cells;

                case StringTrimming.EllipsisCharacter:
                case StringTrimming.EllipsisWord:
                case StringTrimming.EllipsisPath:
                    if (!tooWide && cells.Count <= room - Ellipsis.Length)
                    {
                        return Append(cells, Ellipsis);
                    }

                    int keep = Math.Max(room - Ellipsis.Length, 0);
                    List<Cell> result;
                    if (trimming == StringTrimming.EllipsisPath)
                    {
                        int separator = cells.FindLastIndex(c => c.Char is '\\' or '/');
                        int tail = Math.Min(separator < 0 ? cells.Count : cells.Count - separator, keep);
                        result = Append(cells.GetRange(0, keep - tail), Ellipsis);
                        result.AddRange(cells.GetRange(cells.Count - tail, tail));
                    }
                    else
                    {
                        var body = trimming == StringTrimming.EllipsisWord ? CutAtWord(cells, keep) : cells.GetRange(0, keep);
                        result = Append(body, Ellipsis);
                    }

                    return result.Count > room ? result.GetRange(0, room) : result;

                default:
                    return cells;
            }
        }

        // The cells up to the last break between words within `length` characters, or the first `length` if there is none.
        private static List<Cell> CutAtWord(List<Cell> cells, int length)
        {
            for (int i = Math.Min(length, cells.Count - 1); i > 0; i--)
            {
                if (cells[i].Char == ' ' && cells[i - 1].Char != ' ')
                {
                    return cells.GetRange(0, i);
                }
            }

            return cells.GetRange(0, Math.Min(length, cells.Count));
        }

        private static List<Cell> Append(List<Cell> cells, string text)
        {
            var result = new List<Cell>(cells);
            result.AddRange(text.Select(c => new Cell(c, -1)));
            return result;
        }

        /// <summary>
        /// A character and its index in the text, or -1 for characters added by trimming.
        /// </summary>
        public readonly record struct Cell(char Char, int Source);

        public sealed class Line
        {
            public Line(List<Cell> cells, int start)
            {
                Cells = cells;
                Start = start;
            }

            public List<Cell> Cells { get; }

            /// <summary>
            /// The index in the text where the line starts.
            /// </summary>
            public int Start { get; }

            /// <summary>
            /// The length used for measuring and aligning: without trailing spaces unless
            /// <see cref="StringFormatFlags.MeasureTrailingSpaces"/> is set.
            /// </summary>
            public int Length { get; set; }
        }
    }
}
