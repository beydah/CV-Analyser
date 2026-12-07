using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using iTextSharp.text.pdf;
using PdfTextExtractor = iTextSharp.text.pdf.parser.PdfTextExtractor;

namespace CV_Analyser.Backend.Resume
{
    internal sealed class C_Analysis_Batch
    {
        public readonly List<string> MissingCriteria = new List<string>();
        public readonly List<string> UnreadableFiles = new List<string>();
        public readonly List<string> FilesWithoutText = new List<string>();
        public bool HasCriteria { get; set; }
    }

    internal static class C_Resume
    {
        private static readonly Regex Token = new Regex(
            @"\.?[\p{L}\p{M}\p{N}]+(?:\.[\p{L}\p{M}\p{N}]+)*(?:\+\+|#)?",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex LineBreakHyphen = new Regex(
            @"(?<=\p{L})[-\u00ad\u2010][\t ]*\r?\n[\t ]*(?=\p{L})",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex SoftHyphen = new Regex(
            @"(?<=\p{L})\u00ad(?=\p{L})", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static string Normalize(string value)
        {
            string composed = (value ?? string.Empty).Normalize(NormalizationForm.FormKC)
                .Replace('İ', 'I').Replace('ı', 'i');
            return string.Join(" ", Token.Matches(SoftHyphen.Replace(composed, "")).Cast<Match>()
                .Select(match => match.Value.ToLowerInvariant()));
        }

        private static Dictionary<string, string> UniqueCriteria(IEnumerable<string> criteria)
        {
            var unique = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string criterion in criteria)
            {
                string key = Normalize(criterion);
                if (key.Length > 0 && !unique.ContainsKey(key))
                    unique.Add(key, criterion.Trim());
            }
            return unique;
        }

        private static List<string> FindMatches(IEnumerable<string> textBlocks, IEnumerable<string> criteria,
            out bool hasText)
        {
            var normalized = new HashSet<string>(StringComparer.Ordinal);
            foreach (string block in textBlocks)
            {
                normalized.Add(Normalize(block));
                normalized.Add(Normalize(LineBreakHyphen.Replace(block, "")));
            }
            normalized.Remove(string.Empty);
            hasText = normalized.Count > 0;
            var texts = normalized.Select(text => " " + text + " ").ToArray();
            return criteria.Where(criterion =>
                texts.Any(text => text.IndexOf(" " + criterion + " ", StringComparison.Ordinal) >= 0)).ToList();
        }

        internal static int F_Analyze(string text, IEnumerable<string> criteria, out string[] evidence)
        {
            var unique = UniqueCriteria(criteria);
            bool hasText;
            var matches = FindMatches(new[] { text ?? string.Empty }, unique.Keys, out hasText);
            evidence = matches.Select(match => unique[match]).ToArray();
            return Percentage(matches.Count, unique.Count);
        }

        private static int Percentage(int matches, int total)
        {
            return total == 0 ? 0 : (int)Math.Round(100.0 * matches / total, MidpointRounding.AwayFromZero);
        }

        private static IEnumerable<string> ExtractPdfBlocks(string path)
        {
            using (var reader = new PdfReader(path))
            {
                for (int page = 1; page <= reader.NumberOfPages; page++)
                {
                    var layout = new C_Pdf_Layout();
                    PdfTextExtractor.GetTextFromPage(reader, page, layout);
                    foreach (string block in layout.ReadBlocks(reader.GetPageSize(page).Width))
                        yield return block;
                }
            }
        }

        public static C_Analysis_Batch F_Get_Result(string folderPath, List<string> resumeNames,
            IEnumerable<string> criteria)
        {
            var unique = UniqueCriteria(criteria);
            var batch = new C_Analysis_Batch { HasCriteria = unique.Count > 0 };
            if (!batch.HasCriteria) return batch;

            var records = new List<C_Resume_Model>();
            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (string name in resumeNames.Where(name =>
                name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
            {
                bool hasText;
                List<string> matches;
                try
                {
                    matches = FindMatches(ExtractPdfBlocks(Path.Combine(folderPath, name)), unique.Keys, out hasText);
                }
                catch (Exception error)
                {
                    if (!(error is IOException || error is UnauthorizedAccessException || error is ArgumentException
                        || error is InvalidOperationException || error is iTextSharp.text.DocumentException))
                        throw;

                    batch.UnreadableFiles.Add(name);
                    continue;
                }

                if (!hasText)
                {
                    batch.FilesWithoutText.Add(name);
                    continue;
                }

                found.UnionWith(matches);
                records.Add(new C_Resume_Model
                {
                    Name = name,
                    Score = Percentage(matches.Count, unique.Count),
                    Keywords = string.Join("\n", matches.Select(match => unique[match])),
                });
            }
            C_Query_Resume.F_Replace_Resumes(records);
            batch.MissingCriteria.AddRange(unique.Keys.Where(key => !found.Contains(key)).Select(key => unique[key]));
            return batch;
        }
    }
}
