using System;
using System.Collections.Generic;
using System.Linq;
using iTextSharp.text.pdf.parser;

namespace CV_Analyser.Backend.Resume
{
    internal sealed class C_Pdf_Layout : ITextExtractionStrategy
    {
        private sealed class TextSpan
        {
            public TextRenderInfo Text { get; private set; }
            public float Left { get; private set; }
            public float Right { get; private set; }
            public float Baseline { get; private set; }

            public TextSpan(TextRenderInfo text)
            {
                Text = text;
                var line = text.GetBaseline();
                Left = Math.Min(line.GetStartPoint()[0], line.GetEndPoint()[0]);
                Right = Math.Max(line.GetStartPoint()[0], line.GetEndPoint()[0]);
                Baseline = line.GetStartPoint()[1];
            }
        }

        private readonly List<TextSpan> spans = new List<TextSpan>();

        public void BeginTextBlock() { }
        public void EndTextBlock() { }
        public void RenderImage(ImageRenderInfo image) { }

        public void RenderText(TextRenderInfo text)
        {
            if (!string.IsNullOrWhiteSpace(text.GetText())) spans.Add(new TextSpan(text));
        }

        public string GetResultantText() { return string.Empty; }

        public IEnumerable<string> ReadBlocks(float pageWidth)
        {
            float? divider = FindColumnDivider(pageWidth);
            if (!divider.HasValue)
            {
                yield return ReadText(spans);
                yield break;
            }

            float split = divider.Value;
            var left = new List<TextSpan>();
            var right = new List<TextSpan>();
            foreach (var row in spans.OrderByDescending(span => span.Baseline)
                .GroupBy(span => Math.Round(span.Baseline / 2)))
            {
                if (row.Any(span => span.Left < split && span.Right > split))
                {
                    if (left.Count > 0) yield return ReadText(left);
                    if (right.Count > 0) yield return ReadText(right);
                    left.Clear();
                    right.Clear();
                    yield return ReadText(row);
                    continue;
                }

                foreach (TextSpan span in row)
                    (span.Left < split ? left : right).Add(span);
            }
            if (left.Count > 0) yield return ReadText(left);
            if (right.Count > 0) yield return ReadText(right);
        }

        private float? FindColumnDivider(float pageWidth)
        {
            // A gutter must recur across multiple baselines, so a single date or heading cannot define a column.
            float minGutter = Math.Max(18, pageWidth * 0.04f);
            var gaps = spans.GroupBy(span => Math.Round(span.Baseline / 4))
                .SelectMany(row => ReadGaps(row, minGutter))
                .ToList();
            var candidate = gaps.Select(gap => (gap.Item1 + gap.Item2) / 2)
                .Where(x => x >= pageWidth * 0.2f && x <= pageWidth * 0.8f)
                .Select(x => new { Position = x, Count = gaps.Count(gap => gap.Item1 < x && x < gap.Item2) })
                .OrderByDescending(item => item.Count)
                .FirstOrDefault();
            return candidate != null && candidate.Count >= 2 ? (float?)candidate.Position : null;
        }

        private static IEnumerable<Tuple<float, float>> ReadGaps(IEnumerable<TextSpan> row, float minGutter)
        {
            float rightEdge = float.NegativeInfinity;
            foreach (TextSpan span in row.OrderBy(span => span.Left))
            {
                if (!float.IsNegativeInfinity(rightEdge) && span.Left - rightEdge >= minGutter)
                    yield return Tuple.Create(rightEdge, span.Left);
                rightEdge = Math.Max(rightEdge, span.Right);
            }
        }

        private static string ReadText(IEnumerable<TextSpan> spans)
        {
            var reader = new LocationTextExtractionStrategy();
            foreach (TextSpan span in spans) reader.RenderText(span.Text);
            return reader.GetResultantText();
        }
    }
}
