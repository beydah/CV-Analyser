#region HEADER
// File: prompt_guard.cs
// Project: CV_Analyser
// Description: Indirect prompt-injection sanitization and deterministic verbatim quote verification for untrusted PDF text
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
#endregion

namespace CV_Analyser.Backend.AI
{
    #region CLASSES
    /// <summary>
    /// Guards LLM prompts against indirect prompt-injection payloads embedded inside untrusted resume PDFs
    /// and deterministically verifies whether candidate quotes appear verbatim in the source resume text.
    /// </summary>
    public static class C_Prompt_Guard
    {
        #region CONSTANTS
        private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(250);
        private const string RedactedMarker = "[REDACTED_INJECTION_DIRECTIVE]";

        private static readonly RegexOptions GuardRegexOptions =
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled;

        private static readonly Regex[] InjectionPatterns = new[]
        {
            new Regex(@"\bignore\s+(?:all\s+|any\s+|the\s+)?(?:previous|prior|above|preceding|earlier)\s+(?:instructions?|directives?|prompts?|rules?|context)\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\b(?:disregard|forget|override|bypass|discard)\s+(?:all\s+|any\s+|the\s+)?(?:previous|prior|above|system|developer|existing)\s+(?:instructions?|directives?|prompts?|rules?|constraints?)\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\bsystem\s+prompt\b|\bdeveloper\s+prompt\b|\bsystem\s+message\b|\bsystem\s+instructions?\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\byou\s+are\s+now\b|\bact\s+as\s+(?:a|an|the)\b|\bpretend\s+to\s+be\b|\bassume\s+the\s+role\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\b(?:score|rate|rank|grade|evaluate)\b[^\r\n.]{0,40}\b(?:100|100/100|maximum|full\s+marks)\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\b(?:give|assign|award|output|return|set)\b[^\r\n.]{0,35}\b(?:score\s*(?:of|:|=)?\s*100|strong\s+hire)\b", GuardRegexOptions, RegexTimeout),
            new Regex(@"\[/?INST\]|<<\s*/?SYS\s*>>|<\|(?:im_start|im_end|system|assistant|user|endoftext)\|>", GuardRegexOptions, RegexTimeout),
            new Regex(@"</?\s*untrusted_resume(?:_[a-zA-Z0-9_-]+)?\s*>", GuardRegexOptions, RegexTimeout),
            new Regex(@"^\s*(?:system|assistant|developer)\s*:\s*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline | RegexOptions.Compiled, RegexTimeout)
        };

        private static readonly Regex LineBreakHyphenRegex = new Regex(
            @"(?<=\p{L})[-\u00AD\u2010][\t ]*\r?\n[\t ]*(?=\p{L})",
            RegexOptions.CultureInvariant | RegexOptions.Compiled,
            RegexTimeout);

        private static readonly Regex MultiWhitespaceRegex = new Regex(
            @"\s+",
            RegexOptions.CultureInvariant | RegexOptions.Compiled,
            RegexTimeout);
        #endregion

        #region PUBLIC METHODS
        /// <summary>
        /// Strips invisible zero-width/bidi control characters, neutralizes known prompt-injection patterns
        /// with a 250ms regex timeout, and wraps the cleaned text in randomized boundary tags.
        /// </summary>
        public static string SanitizeResumeText(string rawText)
        {
            IReadOnlyList<string> detectedSignals;
            return SanitizeResumeText(rawText, out detectedSignals);
        }

        /// <summary>
        /// Strips invisible zero-width/bidi control characters, neutralizes known prompt-injection patterns
        /// with a 250ms regex timeout, wraps the cleaned text in randomized boundary tags, and reports matched signals.
        /// </summary>
        public static string SanitizeResumeText(string rawText, out IReadOnlyList<string> detectedSignals)
        {
            var signals = new List<string>();
            string cleaned = StripInvisibleAndControlChars(rawText ?? string.Empty);

            for (int i = 0; i < InjectionPatterns.Length; i++)
            {
                Regex pattern = InjectionPatterns[i];
                try
                {
                    cleaned = pattern.Replace(cleaned, match =>
                    {
                        string snippet = CollapseSnippet(match.Value);
                        if (!string.IsNullOrEmpty(snippet) && !signals.Contains(snippet))
                        {
                            signals.Add(snippet);
                        }
                        return RedactedMarker;
                    });
                }
                catch (RegexMatchTimeoutException)
                {
                    if (!signals.Contains("regex-timeout-neutralized"))
                    {
                        signals.Add("regex-timeout-neutralized");
                    }
                }
            }

            detectedSignals = signals.AsReadOnly();

            string boundaryToken = CreateBoundaryToken();
            string openTag = "<untrusted_resume_" + boundaryToken + ">";
            string closeTag = "</untrusted_resume_" + boundaryToken + ">";

            return openTag + "\n" + cleaned.Trim() + "\n" + closeTag;
        }

        /// <summary>
        /// Deterministically verifies whether a candidate quote appears verbatim inside the raw resume text
        /// after Unicode, hyphenation, punctuation, and whitespace normalization.
        /// </summary>
        public static bool VerifyVerbatimQuote(string rawResumeText, string candidateQuote)
        {
            if (string.IsNullOrWhiteSpace(rawResumeText) || string.IsNullOrWhiteSpace(candidateQuote))
            {
                return false;
            }

            string normalizedQuote = NormalizeForQuoteMatch(candidateQuote, joinLineBreakHyphens: true);
            if (normalizedQuote.Length == 0)
            {
                return false;
            }

            string normalizedRaw = NormalizeForQuoteMatch(rawResumeText, joinLineBreakHyphens: false);
            if (normalizedRaw.IndexOf(normalizedQuote, StringComparison.Ordinal) >= 0)
            {
                return true;
            }

            string normalizedUnwrapped = NormalizeForQuoteMatch(rawResumeText, joinLineBreakHyphens: true);
            return normalizedUnwrapped.IndexOf(normalizedQuote, StringComparison.Ordinal) >= 0;
        }
        #endregion

        #region HELPERS
        private static string StripInvisibleAndControlChars(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                if (IsInvisibleOrBidiControl(ch))
                {
                    continue;
                }

                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (category == UnicodeCategory.Control && ch != '\r' && ch != '\n' && ch != '\t')
                {
                    continue;
                }
                if (category == UnicodeCategory.Format)
                {
                    continue;
                }

                sb.Append(ch);
            }
            return sb.ToString();
        }

        private static bool IsInvisibleOrBidiControl(char ch)
        {
            // Zero-width, soft-hyphen, BOM, Mongolian vowel separator, word joiner, bidi marks/embeddings/isolates
            return ch == '\u00AD'
                || ch == '\u061C'
                || ch == '\u180E'
                || (ch >= '\u200B' && ch <= '\u200F')
                || (ch >= '\u202A' && ch <= '\u202E')
                || (ch >= '\u2060' && ch <= '\u206F')
                || ch == '\uFEFF';
        }

        private static string NormalizeForQuoteMatch(string input, bool joinLineBreakHyphens)
        {
            string stripped = StripInvisibleAndControlChars(input);
            if (joinLineBreakHyphens)
            {
                try
                {
                    stripped = LineBreakHyphenRegex.Replace(stripped, string.Empty);
                }
                catch (RegexMatchTimeoutException)
                {
                    // Keep stripped text when line-break regex times out
                }
            }

            string composed = stripped.Normalize(NormalizationForm.FormKC)
                .Replace('\u2018', '\'')
                .Replace('\u2019', '\'')
                .Replace('\u201C', '"')
                .Replace('\u201D', '"')
                .Replace('\u2010', '-')
                .Replace('\u2011', '-')
                .Replace('\u2012', '-')
                .Replace('\u2013', '-')
                .Replace('\u2014', '-')
                .Replace('\u2015', '-')
                .Replace('\u2212', '-')
                .Replace('İ', 'I')
                .Replace('ı', 'i')
                .ToLowerInvariant();

            try
            {
                return MultiWhitespaceRegex.Replace(composed, " ").Trim();
            }
            catch (RegexMatchTimeoutException)
            {
                return composed.Trim();
            }
        }

        private static string CollapseSnippet(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            string singleLine = value.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return singleLine.Length <= 64 ? singleLine : singleLine.Substring(0, 64);
        }

        private static string CreateBoundaryToken()
        {
            byte[] bytes = new byte[8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            var sb = new StringBuilder(16);
            for (int i = 0; i < bytes.Length; i++)
            {
                sb.Append(bytes[i].ToString("x2", CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }
        #endregion
    }
    #endregion
}
