using System;
using System.Collections.Generic;
using System.Linq;
using UglyToad.PdfPig.Content;

namespace CV_Analyser.Backend.Resume
{
    /// <summary>
    /// Extracts reading-order text blocks from PdfPig pages while detecting two-column gutters
    /// and preserving line breaks for downstream hyphenation normalization.
    /// </summary>
    internal sealed class C_Pdf_Layout
    {
        private sealed class WordSpan
        {
            public string Text { get; private set; }
            public float Left { get; private set; }
            public float Right { get; private set; }
            public float Baseline { get; private set; }

            public WordSpan(Word word)
            {
                Text = (word.Text ?? string.Empty).Trim();
                Left = (float)Math.Min(word.BoundingBox.Left, word.BoundingBox.Right);
                Right = (float)Math.Max(word.BoundingBox.Left, word.BoundingBox.Right);
                Baseline = (word.Letters != null && word.Letters.Count > 0)
                    ? (float)word.Letters[0].StartBaseLine.Y
                    : (float)word.BoundingBox.Bottom;
            }
        }

        private readonly List<WordSpan> spans;

        private C_Pdf_Layout(List<WordSpan> pageSpans)
        {
            spans = pageSpans ?? new List<WordSpan>();
        }

        /// <summary>
        /// Extracts ordered text blocks from a PdfPig page, separating left and right columns
        /// when a recurring vertical gutter is detected.
        /// </summary>
        public static IEnumerable<string> ExtractPageBlocks(Page page)
        {
            if (page == null)
            {
                return Enumerable.Empty<string>();
            }

            var pageSpans = new List<WordSpan>();
            foreach (Word word in page.GetWords())
            {
                if (word != null && !string.IsNullOrWhiteSpace(word.Text))
                {
                    pageSpans.Add(new WordSpan(word));
                }
            }

            if (pageSpans.Count == 0)
            {
                return Enumerable.Empty<string>();
            }

            var layout = new C_Pdf_Layout(pageSpans);
            return layout.ReadBlocks((float)page.Width).ToList();
        }

        private IEnumerable<string> ReadBlocks(float pageWidth)
        {
            float? divider = FindColumnDivider(pageWidth);
            if (!divider.HasValue)
            {
                string singleBlock = ReadText(spans);
                if (!string.IsNullOrWhiteSpace(singleBlock))
                {
                    yield return singleBlock;
                }
                yield break;
            }

            float split = divider.Value;
            var left = new List<WordSpan>();
            var right = new List<WordSpan>();

            foreach (var row in spans
                .OrderByDescending(span => span.Baseline)
                .GroupBy(span => Math.Round(span.Baseline / 2.0)))
            {
                if (row.Any(span => span.Left < split && span.Right > split))
                {
                    if (left.Count > 0)
                    {
                        yield return ReadText(left);
                    }
                    if (right.Count > 0)
                    {
                        yield return ReadText(right);
                    }
                    left.Clear();
                    right.Clear();
                    yield return ReadText(row);
                    continue;
                }

                foreach (WordSpan span in row)
                {
                    (span.Left < split ? left : right).Add(span);
                }
            }

            if (left.Count > 0)
            {
                yield return ReadText(left);
            }
            if (right.Count > 0)
            {
                yield return ReadText(right);
            }
        }

        private float? FindColumnDivider(float pageWidth)
        {
            if (pageWidth <= 0f)
            {
                return null;
            }

            // A gutter must recur across multiple baselines, so a single date or heading cannot define a column.
            float minGutter = Math.Max(18f, pageWidth * 0.04f);
            const float baselineTolerance = 7f;
            var rows = spans.GroupBy(span => Math.Round(span.Baseline / 2.0))
                .Select(row => row.ToArray()).ToList();
            List<Tuple<float, float>> gaps = rows
                .SelectMany(row => ReadGaps(spans.Where(span =>
                    Math.Abs(span.Baseline - row[0].Baseline) <= baselineTolerance), minGutter))
                .Distinct()
                .ToList();

            var candidate = gaps
                .Select(gap => (gap.Item1 + gap.Item2) / 2f)
                .Where(x => x >= pageWidth * 0.2f && x <= pageWidth * 0.8f)
                .Distinct()
                .Select(x => new
                {
                    Position = x,
                    Count = CountPairedRows(rows, x, minGutter, baselineTolerance)
                })
                .OrderByDescending(item => item.Count)
                .FirstOrDefault();

            return candidate != null && candidate.Count >= 2 ? (float?)candidate.Position : null;
        }

        private static int CountPairedRows(List<WordSpan[]> rows, float divider,
            float minGutter, float baselineTolerance)
        {
            var leftRows = rows.SelectMany(row => row.Where(span => span.Right <= divider)
                .OrderByDescending(span => span.Right).Take(1)).ToList();
            var rightRows = rows.SelectMany(row => row.Where(span => span.Left >= divider)
                .OrderBy(span => span.Left).Take(1)).ToList();

            var matchedRightRows = new HashSet<WordSpan>();
            foreach (WordSpan left in leftRows)
            {
                WordSpan right = rightRows.Where(span => !matchedRightRows.Contains(span)
                    && Math.Abs(span.Baseline - left.Baseline) <= baselineTolerance
                    && span.Left - left.Right >= minGutter)
                    .OrderBy(span => Math.Abs(span.Baseline - left.Baseline))
                    .FirstOrDefault();
                if (right != null)
                    matchedRightRows.Add(right);
            }

            return matchedRightRows.Count;
        }

        private static IEnumerable<Tuple<float, float>> ReadGaps(IEnumerable<WordSpan> row, float minGutter)
        {
            float rightEdge = float.NegativeInfinity;
            foreach (WordSpan span in row.OrderBy(span => span.Left))
            {
                if (!float.IsNegativeInfinity(rightEdge) && span.Left - rightEdge >= minGutter)
                {
                    yield return Tuple.Create(rightEdge, span.Left);
                }
                rightEdge = Math.Max(rightEdge, span.Right);
            }
        }

        private static string ReadText(IEnumerable<WordSpan> blockSpans)
        {
            var lines = new List<string>();
            foreach (var row in blockSpans
                .OrderByDescending(span => span.Baseline)
                .GroupBy(span => Math.Round(span.Baseline / 2.0)))
            {
                string line = string.Join(" ", row.OrderBy(span => span.Left).Select(span => span.Text));
                if (!string.IsNullOrWhiteSpace(line))
                {
                    lines.Add(line);
                }
            }
            return string.Join("\n", lines);
        }
    }
}
