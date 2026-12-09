using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CV_Analyser.Backend.AI;
using CV_Analyser.Backend.Core;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Exceptions;
using UglyToad.PdfPig.Fonts;

namespace CV_Analyser.Backend.Resume
{
    public sealed class C_Analysis_Batch
    {
        public readonly List<string> MissingCriteria = new List<string>();
        public readonly List<string> UnreadableFiles = new List<string>();
        public readonly List<string> FilesWithoutText = new List<string>();
        public readonly List<string> OcrExtractedFiles = new List<string>();
        public bool HasCriteria { get; set; }
        public bool OcrFallbackWasEnabled { get; set; }
    }

    public static class C_Resume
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
            using (PdfDocument document = PdfDocument.Open(path))
            {
                foreach (Page page in document.GetPages())
                {
                    foreach (string block in C_Pdf_Layout.ExtractPageBlocks(page))
                    {
                        yield return block;
                    }
                }
            }
        }

        private static bool IsUnreadablePdfException(Exception error)
        {
            return error is IOException
                || error is UnauthorizedAccessException
                || error is ArgumentException
                || error is InvalidOperationException
                || error is NotSupportedException
                || error is FormatException
                || error is PdfDocumentFormatException
                || error is PdfDocumentEncryptedException
                || error is CorruptCompressedDataException
                || error is InvalidFontFormatException;
        }

        private static string UnwrapSanitizedBoundaryTags(string sanitized)
        {
            if (string.IsNullOrEmpty(sanitized))
            {
                return string.Empty;
            }

            string[] lines = sanitized.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length >= 2
                && lines[0].StartsWith("<untrusted_resume_", StringComparison.Ordinal)
                && lines[lines.Length - 1].StartsWith("</untrusted_resume_", StringComparison.Ordinal))
            {
                return string.Join("\n", lines.Skip(1).Take(lines.Length - 2));
            }

            return sanitized;
        }

        public static C_Analysis_Batch F_Get_Result(string folderPath, List<string> resumeNames,
            IEnumerable<string> criteria)
        {
            bool allowOcrFallback = C_App_Settings.Load().EnableImagePdfOcrFallback;
            return F_Get_Result(folderPath, resumeNames, criteria, allowOcrFallback, null);
        }

        public static C_Analysis_Batch F_Get_Result(string folderPath, List<string> resumeNames,
            IEnumerable<string> criteria, bool allowOcrFallback,
            C_Gemini_Client geminiClient = null)
        {
            var unique = UniqueCriteria(criteria);
            var batch = new C_Analysis_Batch
            {
                HasCriteria = unique.Count > 0,
                OcrFallbackWasEnabled = allowOcrFallback
            };
            if (!batch.HasCriteria) return batch;

            var records = new List<C_Resume_Model>();
            var found = new HashSet<string>(StringComparer.Ordinal);
            C_Gemini_Client ownedClient = null;
            try
            {
                C_Gemini_Client activeClient = geminiClient;
                if (allowOcrFallback && activeClient == null)
                {
                    ownedClient = new C_Gemini_Client();
                    activeClient = ownedClient;
                }

                int maxOcrBytes = allowOcrFallback ? C_App_Settings.Load().MaxOcrPdfBytes : 0;

                foreach (string name in (resumeNames ?? new List<string>()).Where(name =>
                    name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                {
                    string fullPath = Path.Combine(folderPath, name);
                    bool hasText;
                    List<string> matches;
                    try
                    {
                        matches = FindMatches(ExtractPdfBlocks(fullPath), unique.Keys, out hasText);
                    }
                    catch (Exception error)
                    {
                        if (!IsUnreadablePdfException(error))
                            throw;

                        batch.UnreadableFiles.Add(name);
                        continue;
                    }

                    if (!hasText)
                    {
                        if (!allowOcrFallback || activeClient == null || !activeClient.HasApiKey)
                        {
                            batch.FilesWithoutText.Add(name);
                            continue;
                        }

                        try
                        {
                            byte[] pdfBytes = File.ReadAllBytes(fullPath);
                            if (pdfBytes.Length == 0 || pdfBytes.Length > maxOcrBytes)
                            {
                                batch.FilesWithoutText.Add(name);
                                continue;
                            }

                            string ocrText = activeClient.ExtractPdfTextViaOcr(pdfBytes);
                            if (string.IsNullOrWhiteSpace(ocrText))
                            {
                                batch.FilesWithoutText.Add(name);
                                continue;
                            }

                            string sanitized = C_Prompt_Guard.SanitizeResumeText(ocrText);
                            string cleanedBody = UnwrapSanitizedBoundaryTags(sanitized);
                            matches = FindMatches(new[] { cleanedBody }, unique.Keys, out hasText);
                            if (!hasText)
                            {
                                batch.FilesWithoutText.Add(name);
                                continue;
                            }

                            batch.OcrExtractedFiles.Add(name);
                        }
                        catch (Exception ocrError)
                        {
                            CV_Analyser.Backend.Core.C_App.F_Log_Error("C_Resume.F_Get_Result.Ocr", ocrError);
                            batch.FilesWithoutText.Add(name);
                            continue;
                        }
                    }

                    found.UnionWith(matches);
                    records.Add(new C_Resume_Model
                    {
                        Name = name,
                        Score = Percentage(matches.Count, unique.Count),
                        Keywords = string.Join("\n", matches.Select(match => unique[match])),
                    });
                }
            }
            finally
            {
                if (ownedClient != null)
                {
                    ownedClient.Dispose();
                }
            }

            C_Query_Resume.F_Replace_Resumes(records);
            batch.MissingCriteria.AddRange(unique.Keys.Where(key => !found.Contains(key)).Select(key => unique[key]));
            return batch;
        }
    }
}
