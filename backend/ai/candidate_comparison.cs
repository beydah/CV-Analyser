#region HEADER
// File: candidate_comparison.cs
// Project: CV_Analyser
// Description: Multi-candidate batch evaluation and side-by-side comparison matrix builder
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CV_Analyser.Backend.Core;
#endregion

namespace CV_Analyser.Backend.AI
{
    #region MODELS
    /// <summary>
    /// Reports progress during asynchronous multi-candidate batch evaluation.
    /// </summary>
    public sealed class BatchEvaluationProgress
    {
        public int CompletedCount { get; set; }
        public int TotalCount { get; set; }
        public string CurrentCandidate { get; set; }
    }

    /// <summary>
    /// Represents one candidate's verified evidence cell for a single rubric criterion.
    /// </summary>
    public sealed class CandidateMatrixCell
    {
        public string CandidateName { get; set; }
        public string Status { get; set; }
        public bool QuoteVerified { get; set; }
        public string Quote { get; set; }
        public string Rationale { get; set; }
    }

    /// <summary>
    /// Represents a rubric criterion row aligned across all evaluated candidates.
    /// </summary>
    public sealed class CriterionMatrixRow
    {
        public string CriterionName { get; set; }
        public int Weight { get; set; }
        public bool IsMandatory { get; set; }
        public bool HasDifference { get; set; }
        public List<CandidateMatrixCell> Cells { get; set; }

        public CriterionMatrixRow()
        {
            Cells = new List<CandidateMatrixCell>();
        }
    }

    /// <summary>
    /// Side-by-side comparison matrix produced from evaluated candidate reports.
    /// </summary>
    public sealed class CandidateComparisonMatrix
    {
        public string RoleSummary { get; set; }
        public DateTime GeneratedAtUtc { get; set; }
        public JobRubric SharedRubric { get; set; }
        public List<CandidateEvaluationReport> Candidates { get; set; }
        public List<CriterionMatrixRow> Rows { get; set; }

        public CandidateComparisonMatrix()
        {
            SharedRubric = new JobRubric();
            Candidates = new List<CandidateEvaluationReport>();
            Rows = new List<CriterionMatrixRow>();
        }
    }
    #endregion

    #region COMPARISON ENGINE
    /// <summary>
    /// Evaluates candidate PDFs in batch using a shared rubric policy and builds side-by-side comparison matrices.
    /// </summary>
    public static class C_Candidate_Comparison
    {
        #region PUBLIC METHODS
        /// <summary>
        /// Builds a score-sorted side-by-side comparison matrix from candidate evaluation reports,
        /// aligning evidence cells by criterion name and flagging criteria where candidates differ.
        /// </summary>
        public static CandidateComparisonMatrix BuildMatrix(IEnumerable<CandidateEvaluationReport> reports)
        {
            if (reports == null)
            {
                throw new ArgumentNullException("reports");
            }

            List<CandidateEvaluationReport> sortedCandidates = reports
                .Where(r => r != null)
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.CandidateName ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();

            JobRubric sharedRubric = ResolveSharedRubric(sortedCandidates);

            var matrix = new CandidateComparisonMatrix
            {
                RoleSummary = sharedRubric.RoleSummary ?? string.Empty,
                GeneratedAtUtc = DateTime.UtcNow,
                SharedRubric = sharedRubric,
                Candidates = sortedCandidates
            };

            foreach (RubricCriterion criterion in sharedRubric.Criteria)
            {
                var row = new CriterionMatrixRow
                {
                    CriterionName = criterion.Name,
                    Weight = criterion.Weight,
                    IsMandatory = criterion.IsMandatory,
                    HasDifference = false
                };

                foreach (CandidateEvaluationReport candidate in sortedCandidates)
                {
                    EvidenceItem match = FindEvidenceForCriterion(candidate, criterion.Name);
                    if (match != null)
                    {
                        row.Cells.Add(new CandidateMatrixCell
                        {
                            CandidateName = candidate.CandidateName ?? string.Empty,
                            Status = NormalizeCellStatus(match.Status),
                            QuoteVerified = match.QuoteVerified,
                            Quote = match.Quote ?? string.Empty,
                            Rationale = match.Rationale ?? string.Empty
                        });
                    }
                    else if (candidate.IsImageOnlyPdfSkipped)
                    {
                        row.Cells.Add(new CandidateMatrixCell
                        {
                            CandidateName = candidate.CandidateName ?? string.Empty,
                            Status = "Skipped",
                            QuoteVerified = false,
                            Quote = string.Empty,
                            Rationale = "Image-only PDF skipped (OCR fallback disabled)."
                        });
                    }
                    else
                    {
                        row.Cells.Add(new CandidateMatrixCell
                        {
                            CandidateName = candidate.CandidateName ?? string.Empty,
                            Status = "Missing",
                            QuoteVerified = false,
                            Quote = string.Empty,
                            Rationale = "No evidence recorded for this criterion."
                        });
                    }
                }

                row.HasDifference = ComputeHasDifference(row.Cells);
                matrix.Rows.Add(row);
            }

            return matrix;
        }

        /// <summary>
        /// Evaluates a batch of PDF resumes inside a validated folder against a shared job description and keywords.
        /// Image-only PDFs produce a non-throwing Score=0, Decision="Reject", IsImageOnlyPdfSkipped=true report when OCR fallback is disabled.
        /// </summary>
        public static async Task<CandidateComparisonMatrix> EvaluateBatchAsync(
            C_Recruiter_Agent agent,
            string folderPath,
            IEnumerable<string> pdfFileNames,
            string jobDescription,
            IEnumerable<string> keywords,
            bool allowOcrFallback = false,
            IProgress<BatchEvaluationProgress> progress = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (agent == null)
            {
                throw new ArgumentNullException("agent");
            }
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                throw new ArgumentException("Folder path cannot be empty.", "folderPath");
            }
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("Resume folder was not found: " + folderPath);
            }

            List<string> fileList = NormalizeFileNames(pdfFileNames);
            List<string> normalizedKeywords = NormalizeKeywords(keywords);
            var reports = new List<CandidateEvaluationReport>();
            int totalCount = fileList.Count;

            for (int i = 0; i < totalCount; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string fileName = fileList[i];
                string candidateName = GetCandidateDisplayName(fileName);

                ReportProgress(progress, i, totalCount, candidateName);

                string safePdfPath = C_Path_Guard.ResolveSafePdfFile(folderPath, fileName);

                bool usedOcr = false;
                string extractedText = null;
                bool imageOnlySkipped = false;
                string skipReason = null;

                try
                {
                    extractedText = await agent.ExtractResumeTextWithPolicyAsync(
                        safePdfPath,
                        allowOcrFallback,
                        delegate(bool ocrUsedFlag) { usedOcr = ocrUsedFlag; },
                        cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (InvalidOperationException ex)
                {
                    if (!allowOcrFallback)
                    {
                        imageOnlySkipped = true;
                        skipReason = ex.Message;
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (NotSupportedException ex)
                {
                    if (!allowOcrFallback)
                    {
                        imageOnlySkipped = true;
                        skipReason = ex.Message;
                    }
                    else
                    {
                        throw;
                    }
                }

                if (!imageOnlySkipped && string.IsNullOrWhiteSpace(extractedText))
                {
                    imageOnlySkipped = true;
                    skipReason = allowOcrFallback
                        ? "No readable text could be extracted from the PDF even after OCR fallback."
                        : "Image-only PDF skipped because OCR fallback is disabled.";
                }

                CandidateEvaluationReport report;
                if (imageOnlySkipped)
                {
                    report = BuildSkippedImageOnlyReport(agent, candidateName, usedOcr, skipReason);
                }
                else
                {
                    report = await agent.EvaluateCandidateAsync(
                        candidateName,
                        extractedText,
                        jobDescription,
                        normalizedKeywords,
                        cancellationToken).ConfigureAwait(false);

                    report.UsedOcrFallback = usedOcr;
                    report.IsImageOnlyPdfSkipped = false;
                }

                reports.Add(report);
                ReportProgress(progress, i + 1, totalCount, candidateName);
            }

            CandidateComparisonMatrix matrix = BuildMatrix(reports);

            // Propagate the shared rubric summary to skipped reports so single-report exports retain context
            if (matrix.SharedRubric != null && matrix.SharedRubric.Criteria.Count > 0)
            {
                foreach (CandidateEvaluationReport report in matrix.Candidates)
                {
                    if (report.IsImageOnlyPdfSkipped && (report.Rubric == null || report.Rubric.Criteria.Count == 0))
                    {
                        report.Rubric = CloneRubric(matrix.SharedRubric);
                    }
                }
            }

            return matrix;
        }
        #endregion

        #region HELPERS
        private static void ReportProgress(
            IProgress<BatchEvaluationProgress> progress,
            int completedCount,
            int totalCount,
            string currentCandidate)
        {
            if (progress == null)
            {
                return;
            }

            progress.Report(new BatchEvaluationProgress
            {
                CompletedCount = completedCount,
                TotalCount = totalCount,
                CurrentCandidate = currentCandidate ?? string.Empty
            });
        }

        private static CandidateEvaluationReport BuildSkippedImageOnlyReport(
            C_Recruiter_Agent agent,
            string candidateName,
            bool usedOcr,
            string skipReason)
        {
            string reason = string.IsNullOrWhiteSpace(skipReason)
                ? "Image-only PDF skipped because OCR fallback is disabled."
                : skipReason.Trim();

            var report = new CandidateEvaluationReport
            {
                CandidateName = candidateName,
                ModelUsed = agent.ActiveModel,
                EvaluationMode = "Skipped (Image-only PDF)",
                UsedOfflineFallback = !agent.IsOnlineMode,
                UsedOcrFallback = usedOcr,
                IsImageOnlyPdfSkipped = true,
                EvaluatedAtUtc = DateTime.UtcNow,
                Score = 0,
                Decision = "Reject",
                InjectionDetected = false,
                ExecutiveSummary = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} scored 0/100 (Reject): {1}",
                    candidateName,
                    reason)
            };
            report.RedFlags.Add(reason);
            return report;
        }

        private static JobRubric ResolveSharedRubric(List<CandidateEvaluationReport> candidates)
        {
            JobRubric source = null;

            foreach (CandidateEvaluationReport candidate in candidates)
            {
                if (candidate.Rubric != null && candidate.Rubric.Criteria != null && candidate.Rubric.Criteria.Count > 0)
                {
                    source = candidate.Rubric;
                    break;
                }
            }

            if (source == null)
            {
                foreach (CandidateEvaluationReport candidate in candidates)
                {
                    if (candidate.Rubric != null)
                    {
                        source = candidate.Rubric;
                        break;
                    }
                }
            }

            JobRubric shared = source != null ? CloneRubric(source) : new JobRubric();
            var seenCriteria = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (RubricCriterion criterion in shared.Criteria)
            {
                if (!string.IsNullOrWhiteSpace(criterion.Name))
                {
                    seenCriteria.Add(criterion.Name.Trim());
                }
            }

            bool hasNonSkipped = candidates.Any(c => !c.IsImageOnlyPdfSkipped);

            // Include any additional criteria present in other candidate reports or evidence items
            foreach (CandidateEvaluationReport candidate in candidates)
            {
                if (hasNonSkipped && candidate.IsImageOnlyPdfSkipped)
                {
                    continue;
                }

                if (candidate.Rubric != null && candidate.Rubric.Criteria != null)
                {
                    foreach (RubricCriterion c in candidate.Rubric.Criteria)
                    {
                        if (c != null && !string.IsNullOrWhiteSpace(c.Name) && seenCriteria.Add(c.Name.Trim()))
                        {
                            shared.Criteria.Add(new RubricCriterion
                            {
                                Name = c.Name.Trim(),
                                Weight = c.Weight,
                                IsMandatory = c.IsMandatory,
                                Description = c.Description ?? string.Empty
                            });
                        }
                    }
                }

                if (candidate.Evidence != null)
                {
                    foreach (EvidenceItem item in candidate.Evidence)
                    {
                        if (item != null && !string.IsNullOrWhiteSpace(item.CriterionName) && seenCriteria.Add(item.CriterionName.Trim()))
                        {
                            shared.Criteria.Add(new RubricCriterion
                            {
                                Name = item.CriterionName.Trim(),
                                Weight = item.Weight,
                                IsMandatory = false,
                                Description = string.Empty
                            });
                        }
                    }
                }
            }

            return shared;
        }

        private static JobRubric CloneRubric(JobRubric source)
        {
            var copy = new JobRubric
            {
                RoleSummary = source != null ? (source.RoleSummary ?? string.Empty) : string.Empty
            };

            if (source != null && source.Criteria != null)
            {
                foreach (RubricCriterion c in source.Criteria)
                {
                    if (c == null || string.IsNullOrWhiteSpace(c.Name))
                    {
                        continue;
                    }

                    copy.Criteria.Add(new RubricCriterion
                    {
                        Name = c.Name.Trim(),
                        Weight = c.Weight,
                        IsMandatory = c.IsMandatory,
                        Description = c.Description ?? string.Empty
                    });
                }
            }

            return copy;
        }

        private static EvidenceItem FindEvidenceForCriterion(CandidateEvaluationReport candidate, string criterionName)
        {
            if (candidate == null || candidate.Evidence == null || string.IsNullOrWhiteSpace(criterionName))
            {
                return null;
            }

            return candidate.Evidence.FirstOrDefault(e =>
                e != null && string.Equals((e.CriterionName ?? string.Empty).Trim(), criterionName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static bool ComputeHasDifference(List<CandidateMatrixCell> cells)
        {
            if (cells == null || cells.Count <= 1)
            {
                return false;
            }

            string baselineStatus = NormalizeCellStatus(cells[0].Status);
            bool baselineVerified = cells[0].QuoteVerified;

            for (int i = 1; i < cells.Count; i++)
            {
                string currentStatus = NormalizeCellStatus(cells[i].Status);
                if (!string.Equals(baselineStatus, currentStatus, StringComparison.OrdinalIgnoreCase)
                    || baselineVerified != cells[i].QuoteVerified)
                {
                    return true;
                }
            }

            return false;
        }

        private static string NormalizeCellStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return "Missing";
            }

            string trimmed = status.Trim();
            if (string.Equals(trimmed, "Matched", StringComparison.OrdinalIgnoreCase))
            {
                return "Matched";
            }
            if (string.Equals(trimmed, "Partial", StringComparison.OrdinalIgnoreCase))
            {
                return "Partial";
            }
            if (string.Equals(trimmed, "Skipped", StringComparison.OrdinalIgnoreCase))
            {
                return "Skipped";
            }
            if (string.Equals(trimmed, "Missing", StringComparison.OrdinalIgnoreCase))
            {
                return "Missing";
            }

            return trimmed;
        }

        private static string GetCandidateDisplayName(string fileName)
        {
            string baseName = Path.GetFileNameWithoutExtension(fileName);
            if (!string.IsNullOrWhiteSpace(baseName))
            {
                return baseName.Trim();
            }
            return (fileName ?? "Unknown Candidate").Trim();
        }

        private static List<string> NormalizeFileNames(IEnumerable<string> pdfFileNames)
        {
            var result = new List<string>();
            if (pdfFileNames == null)
            {
                return result;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string name in pdfFileNames)
            {
                string trimmed = (name ?? string.Empty).Trim();
                if (trimmed.Length > 0 && seen.Add(trimmed))
                {
                    result.Add(trimmed);
                }
            }

            return result;
        }

        private static List<string> NormalizeKeywords(IEnumerable<string> keywords)
        {
            var result = new List<string>();
            if (keywords == null)
            {
                return result;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string kw in keywords)
            {
                string trimmed = (kw ?? string.Empty).Trim();
                if (trimmed.Length > 0 && seen.Add(trimmed))
                {
                    result.Add(trimmed);
                }
            }

            return result;
        }
        #endregion
    }
    #endregion
}
