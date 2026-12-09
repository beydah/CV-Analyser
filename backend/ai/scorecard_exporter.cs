#region HEADER
// File: scorecard_exporter.cs
// Project: CV_Analyser
// Description: Standalone XSS-safe HTML5 and PDFsharp PDF scorecard exporters for single and multi-candidate evaluations
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
#endregion

namespace CV_Analyser.Backend.AI
{
    #region EXPORTER
    /// <summary>
    /// Exports single-candidate and multi-candidate comparison scorecards to standalone HTML5 (A4 print-ready)
    /// and local PDF hiring reports via PDFsharp.
    /// </summary>
    public static class C_Scorecard_Exporter
    {
        #region CONSTANTS
        private static readonly XColor PdfBgWhite = XColor.FromArgb(255, 255, 255);
        private static readonly XColor PdfBgMuted = XColor.FromArgb(249, 250, 251);
        private static readonly XColor PdfHeaderBg = XColor.FromArgb(243, 244, 246);
        private static readonly XColor PdfBorderLine = XColor.FromArgb(229, 231, 235);
        private static readonly XColor PdfTextPrimary = XColor.FromArgb(17, 24, 39);
        private static readonly XColor PdfTextSecondary = XColor.FromArgb(75, 85, 99);
        private static readonly XColor PdfTextMuted = XColor.FromArgb(107, 114, 128);
        private static readonly XColor PdfAccent = XColor.FromArgb(37, 99, 235);
        private static readonly XColor PdfDiffBg = XColor.FromArgb(255, 251, 235);
        private static readonly XColor PdfSuccessBg = XColor.FromArgb(236, 253, 245);
        private static readonly XColor PdfSuccessFg = XColor.FromArgb(6, 95, 70);
        private static readonly XColor PdfWarnBg = XColor.FromArgb(255, 251, 235);
        private static readonly XColor PdfWarnFg = XColor.FromArgb(146, 64, 14);
        private static readonly XColor PdfDangerBg = XColor.FromArgb(254, 242, 242);
        private static readonly XColor PdfDangerFg = XColor.FromArgb(153, 27, 27);
        #endregion

        #region PUBLIC HTML EXPORTS
        /// <summary>
        /// Renders a standalone, XSS-encoded HTML5 side-by-side comparison scorecard with A4 print styling.
        /// </summary>
        public static string ExportComparisonHtml(CandidateComparisonMatrix matrix, bool highlightDifferences = true)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException("matrix");
            }

            List<CandidateEvaluationReport> candidates = matrix.Candidates ?? new List<CandidateEvaluationReport>();
            List<CriterionMatrixRow> rows = matrix.Rows ?? new List<CriterionMatrixRow>();

            var sb = new StringBuilder();
            AppendHtmlDocumentStart(sb, "Candidate Comparison Scorecard");

            sb.AppendLine("<div class=\"container\">");

            // Header card
            sb.AppendLine("  <header class=\"card header-card\">");
            sb.AppendLine("    <div class=\"eyebrow\">RECRUITER COMMITTEE SCORECARD &middot; MULTI-CANDIDATE COMPARISON</div>");
            sb.AppendLine("    <h1>Candidate Comparison Matrix</h1>");
            if (!string.IsNullOrWhiteSpace(matrix.RoleSummary))
            {
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "    <p class=\"subtitle\">{0}</p>{1}",
                    HtmlEncode(matrix.RoleSummary),
                    Environment.NewLine);
            }
            sb.AppendLine("    <div class=\"meta-row\">");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Candidates: {0}</span>{1}",
                candidates.Count,
                Environment.NewLine);
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Criteria: {0}</span>{1}",
                rows.Count,
                Environment.NewLine);
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Generated (UTC): {0}</span>{1}",
                HtmlEncode(FormatUtc(matrix.GeneratedAtUtc)),
                Environment.NewLine);
            if (highlightDifferences)
            {
                int diffCount = rows.Count(r => r != null && r.HasDifference);
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "      <span class=\"pill pill-warn\">Differing Criteria: {0}</span>{1}",
                    diffCount,
                    Environment.NewLine);
            }
            sb.AppendLine("    </div>");
            sb.AppendLine("  </header>");

            // Security / OCR / Image-only audit banner
            AppendComparisonAuditBannerHtml(sb, candidates);

            // Candidate ranking summary cards
            sb.AppendLine("  <section class=\"card\">");
            sb.AppendLine("    <div class=\"eyebrow\">RANKED SUMMARY</div>");
            sb.AppendLine("    <h2>Candidate Leaderboard</h2>");
            if (candidates.Count == 0)
            {
                sb.AppendLine("    <p class=\"muted\">No candidate evaluation reports were provided.</p>");
            }
            else
            {
                sb.AppendLine("    <div class=\"summary-grid\">");
                for (int i = 0; i < candidates.Count; i++)
                {
                    CandidateEvaluationReport c = candidates[i];
                    if (c == null)
                    {
                        continue;
                    }

                    sb.AppendLine("      <div class=\"summary-item\">");
                    sb.AppendLine("        <div class=\"summary-top\">");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "          <span class=\"rank-badge\">#{0}</span>{1}",
                        i + 1,
                        Environment.NewLine);
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "          <span class=\"pill {0}\">{1}</span>{2}",
                        GetDecisionPillClass(c.Decision),
                        HtmlEncode(c.Decision ?? "Reject"),
                        Environment.NewLine);
                    sb.AppendLine("        </div>");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "        <div class=\"candidate-title\">{0}</div>{1}",
                        HtmlEncode(c.CandidateName ?? "Unknown Candidate"),
                        Environment.NewLine);
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "        <div class=\"score-line\"><span class=\"score-value\">{0}</span><span class=\"score-max\"> / 100</span></div>{1}",
                        c.Score,
                        Environment.NewLine);
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "        <div class=\"meta-caption\">{0} &middot; {1}</div>{2}",
                        HtmlEncode(c.EvaluationMode ?? "Unknown Mode"),
                        HtmlEncode(c.ModelUsed ?? string.Empty),
                        Environment.NewLine);

                    sb.AppendLine("        <div class=\"badge-row\">");
                    if (c.InjectionDetected)
                    {
                        sb.AppendLine("          <span class=\"pill pill-danger\">Injection Flagged</span>");
                    }
                    if (c.UsedOcrFallback)
                    {
                        sb.AppendLine("          <span class=\"pill pill-warn\">OCR Fallback Used</span>");
                    }
                    if (c.IsImageOnlyPdfSkipped)
                    {
                        sb.AppendLine("          <span class=\"pill pill-danger\">Image-Only PDF Skipped</span>");
                    }
                    if (!c.InjectionDetected && !c.UsedOcrFallback && !c.IsImageOnlyPdfSkipped)
                    {
                        sb.AppendLine("          <span class=\"pill pill-success\">Clean Text &middot; Audit OK</span>");
                    }
                    sb.AppendLine("        </div>");
                    sb.AppendLine("      </div>");
                }
                sb.AppendLine("    </div>");
            }
            sb.AppendLine("  </section>");

            // Side-by-side comparison matrix
            sb.AppendLine("  <section class=\"card\">");
            sb.AppendLine("    <div class=\"eyebrow\">SIDE-BY-SIDE EVIDENCE MATRIX</div>");
            sb.AppendLine("    <h2>Rubric Comparison</h2>");
            if (rows.Count == 0 || candidates.Count == 0)
            {
                sb.AppendLine("    <p class=\"muted\">No rubric comparison rows available.</p>");
            }
            else
            {
                sb.AppendLine("    <div class=\"table-wrap\">");
                sb.AppendLine("      <table class=\"matrix-table\">");
                sb.AppendLine("        <thead>");
                sb.AppendLine("          <tr>");
                sb.AppendLine("            <th class=\"criterion-col\">Criterion &amp; Weight</th>");
                foreach (CandidateEvaluationReport c in candidates)
                {
                    if (c == null)
                    {
                        continue;
                    }
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "            <th><div class=\"th-name\">{0}</div><div class=\"th-meta\">{1}/100 &middot; {2}</div></th>{3}",
                        HtmlEncode(c.CandidateName ?? "Unknown"),
                        c.Score,
                        HtmlEncode(c.Decision ?? "Reject"),
                        Environment.NewLine);
                }
                sb.AppendLine("          </tr>");
                sb.AppendLine("        </thead>");
                sb.AppendLine("        <tbody>");

                foreach (CriterionMatrixRow row in rows)
                {
                    if (row == null)
                    {
                        continue;
                    }

                    bool isHighlighted = highlightDifferences && row.HasDifference;
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "          <tr class=\"{0}\">{1}",
                        isHighlighted ? "row-diff" : string.Empty,
                        Environment.NewLine);

                    sb.AppendLine("            <td class=\"criterion-cell\">");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "              <div class=\"criterion-name\">{0}</div>{1}",
                        HtmlEncode(row.CriterionName ?? string.Empty),
                        Environment.NewLine);
                    sb.AppendLine("              <div class=\"badge-row\">");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "                <span class=\"pill pill-neutral\">{0}%</span>{1}",
                        row.Weight,
                        Environment.NewLine);
                    if (row.IsMandatory)
                    {
                        sb.AppendLine("                <span class=\"pill pill-accent\">Mandatory</span>");
                    }
                    if (isHighlighted)
                    {
                        sb.AppendLine("                <span class=\"pill pill-warn\">Difference</span>");
                    }
                    sb.AppendLine("              </div>");
                    sb.AppendLine("            </td>");

                    List<CandidateMatrixCell> cells = row.Cells ?? new List<CandidateMatrixCell>();
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        CandidateMatrixCell cell = i < cells.Count ? cells[i] : null;
                        if (cell == null)
                        {
                            sb.AppendLine("            <td><span class=\"pill pill-neutral\">Missing</span></td>");
                            continue;
                        }

                        sb.AppendLine("            <td>");
                        sb.AppendLine("              <div class=\"badge-row\">");
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "                <span class=\"pill {0}\">{1}</span>{2}",
                            GetStatusPillClass(cell.Status),
                            HtmlEncode(cell.Status ?? "Missing"),
                            Environment.NewLine);
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "                <span class=\"pill {0}\">{1}</span>{2}",
                            cell.QuoteVerified ? "pill-success" : "pill-muted",
                            cell.QuoteVerified ? "Verified Quote" : "Unverified",
                            Environment.NewLine);
                        sb.AppendLine("              </div>");

                        if (!string.IsNullOrWhiteSpace(cell.Quote))
                        {
                            sb.AppendFormat(
                                CultureInfo.InvariantCulture,
                                "              <blockquote class=\"quote\">&ldquo;{0}&rdquo;</blockquote>{1}",
                                HtmlEncode(cell.Quote),
                                Environment.NewLine);
                        }
                        if (!string.IsNullOrWhiteSpace(cell.Rationale))
                        {
                            sb.AppendFormat(
                                CultureInfo.InvariantCulture,
                                "              <div class=\"rationale\">{0}</div>{1}",
                                HtmlEncode(cell.Rationale),
                                Environment.NewLine);
                        }
                        sb.AppendLine("            </td>");
                    }

                    sb.AppendLine("          </tr>");
                }

                sb.AppendLine("        </tbody>");
                sb.AppendLine("      </table>");
                sb.AppendLine("    </div>");
            }
            sb.AppendLine("  </section>");

            // Per-candidate detailed notes, red flags, and interview questions
            for (int i = 0; i < candidates.Count; i++)
            {
                CandidateEvaluationReport c = candidates[i];
                if (c == null)
                {
                    continue;
                }

                sb.AppendLine("  <section class=\"card candidate-detail\">");
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "    <div class=\"eyebrow\">CANDIDATE #{0} BRIEFING &amp; INTERVIEW PLAN</div>{1}",
                    i + 1,
                    Environment.NewLine);
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "    <div class=\"detail-header\"><h2>{0}</h2><span class=\"pill {1}\">{2}/100 &middot; {3}</span></div>{4}",
                    HtmlEncode(c.CandidateName ?? "Unknown Candidate"),
                    GetDecisionPillClass(c.Decision),
                    c.Score,
                    HtmlEncode(c.Decision ?? "Reject"),
                    Environment.NewLine);

                if (!string.IsNullOrWhiteSpace(c.ExecutiveSummary))
                {
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "    <p class=\"summary-text\">{0}</p>{1}",
                        HtmlEncode(c.ExecutiveSummary),
                        Environment.NewLine);
                }

                AppendCandidateRedFlagsAndQuestionsHtml(sb, c);
                sb.AppendLine("  </section>");
            }

            sb.AppendLine("</div>");
            AppendHtmlDocumentEnd(sb);
            return sb.ToString();
        }

        /// <summary>
        /// Renders a standalone, XSS-encoded HTML5 scorecard for a single candidate evaluation report.
        /// </summary>
        public static string ExportSingleCandidateHtml(CandidateEvaluationReport report)
        {
            if (report == null)
            {
                throw new ArgumentNullException("report");
            }

            var sb = new StringBuilder();
            AppendHtmlDocumentStart(sb, "Candidate Evaluation Scorecard - " + (report.CandidateName ?? "Candidate"));

            sb.AppendLine("<div class=\"container\">");

            // Header card
            sb.AppendLine("  <header class=\"card header-card\">");
            sb.AppendLine("    <div class=\"eyebrow\">AGENTIC RECRUITER SCORECARD</div>");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "    <div class=\"detail-header\"><h1>{0}</h1><span class=\"pill {1}\">{2}/100 &middot; {3}</span></div>{4}",
                HtmlEncode(report.CandidateName ?? "Unknown Candidate"),
                GetDecisionPillClass(report.Decision),
                report.Score,
                HtmlEncode(report.Decision ?? "Reject"),
                Environment.NewLine);

            if (report.Rubric != null && !string.IsNullOrWhiteSpace(report.Rubric.RoleSummary))
            {
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "    <p class=\"subtitle\">{0}</p>{1}",
                    HtmlEncode(report.Rubric.RoleSummary),
                    Environment.NewLine);
            }

            sb.AppendLine("    <div class=\"meta-row\">");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Mode: {0}</span>{1}",
                HtmlEncode(report.EvaluationMode ?? "Unknown"),
                Environment.NewLine);
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Model: {0}</span>{1}",
                HtmlEncode(report.ModelUsed ?? string.Empty),
                Environment.NewLine);
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "      <span class=\"pill pill-neutral\">Evaluated (UTC): {0}</span>{1}",
                HtmlEncode(FormatUtc(report.EvaluatedAtUtc)),
                Environment.NewLine);
            sb.AppendLine("    </div>");
            sb.AppendLine("  </header>");

            // Security / OCR / Image-only audit banner
            AppendSingleAuditBannerHtml(sb, report);

            // Executive summary
            sb.AppendLine("  <section class=\"card\">");
            sb.AppendLine("    <div class=\"eyebrow\">EXECUTIVE SUMMARY</div>");
            sb.AppendLine("    <h2>Assessment Overview</h2>");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "    <p class=\"summary-text\">{0}</p>{1}",
                HtmlEncode(string.IsNullOrWhiteSpace(report.ExecutiveSummary) ? "No executive summary recorded." : report.ExecutiveSummary),
                Environment.NewLine);
            sb.AppendLine("  </section>");

            // Weighted rubric & verified evidence table
            sb.AppendLine("  <section class=\"card\">");
            sb.AppendLine("    <div class=\"eyebrow\">RUBRIC &amp; VERBATIM EVIDENCE</div>");
            sb.AppendLine("    <h2>Verified Criterion Breakdown</h2>");
            List<EvidenceItem> evidence = report.Evidence ?? new List<EvidenceItem>();
            if (evidence.Count == 0)
            {
                sb.AppendLine("    <p class=\"muted\">No criterion evidence items were recorded.</p>");
            }
            else
            {
                sb.AppendLine("    <div class=\"table-wrap\">");
                sb.AppendLine("      <table class=\"matrix-table\">");
                sb.AppendLine("        <thead>");
                sb.AppendLine("          <tr>");
                sb.AppendLine("            <th>Criterion</th>");
                sb.AppendLine("            <th>Weight</th>");
                sb.AppendLine("            <th>Status &amp; Verification</th>");
                sb.AppendLine("            <th>Verbatim Quote &amp; Rationale</th>");
                sb.AppendLine("          </tr>");
                sb.AppendLine("        </thead>");
                sb.AppendLine("        <tbody>");
                foreach (EvidenceItem item in evidence)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    sb.AppendLine("          <tr>");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "            <td class=\"criterion-name\">{0}</td>{1}",
                        HtmlEncode(item.CriterionName ?? string.Empty),
                        Environment.NewLine);
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "            <td><span class=\"pill pill-neutral\">{0}%</span></td>{1}",
                        item.Weight,
                        Environment.NewLine);
                    sb.AppendLine("            <td>");
                    sb.AppendLine("              <div class=\"badge-row\">");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "                <span class=\"pill {0}\">{1}</span>{2}",
                        GetStatusPillClass(item.Status),
                        HtmlEncode(item.Status ?? "Missing"),
                        Environment.NewLine);
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "                <span class=\"pill {0}\">{1}</span>{2}",
                        item.QuoteVerified ? "pill-success" : "pill-muted",
                        item.QuoteVerified ? "Verified Quote" : "Unverified",
                        Environment.NewLine);
                    sb.AppendLine("              </div>");
                    sb.AppendLine("            </td>");
                    sb.AppendLine("            <td>");
                    if (!string.IsNullOrWhiteSpace(item.Quote))
                    {
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "              <blockquote class=\"quote\">&ldquo;{0}&rdquo;</blockquote>{1}",
                            HtmlEncode(item.Quote),
                            Environment.NewLine);
                    }
                    if (!string.IsNullOrWhiteSpace(item.Rationale))
                    {
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "              <div class=\"rationale\">{0}</div>{1}",
                            HtmlEncode(item.Rationale),
                            Environment.NewLine);
                    }
                    sb.AppendLine("            </td>");
                    sb.AppendLine("          </tr>");
                }
                sb.AppendLine("        </tbody>");
                sb.AppendLine("      </table>");
                sb.AppendLine("    </div>");
            }
            sb.AppendLine("  </section>");

            // Red flags and interview questions
            sb.AppendLine("  <section class=\"card\">");
            sb.AppendLine("    <div class=\"eyebrow\">RISK AUDIT &amp; INTERVIEW GUIDE</div>");
            sb.AppendLine("    <h2>Red Flags &amp; Targeted Interview Questions</h2>");
            AppendCandidateRedFlagsAndQuestionsHtml(sb, report);
            sb.AppendLine("  </section>");

            sb.AppendLine("</div>");
            AppendHtmlDocumentEnd(sb);
            return sb.ToString();
        }
        #endregion

        #region PUBLIC PDF EXPORTS
        /// <summary>
        /// Generates a local A4 Landscape PDF hiring comparison report using PDFsharp with Unicode font support.
        /// </summary>
        public static void ExportComparisonPdf(
            CandidateComparisonMatrix matrix,
            string outputPath,
            bool highlightDifferences = true)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException("matrix");
            }
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException("Output path cannot be empty.", "outputPath");
            }

            EnsureParentDirectory(outputPath);

            List<CandidateEvaluationReport> candidates = (matrix.Candidates ?? new List<CandidateEvaluationReport>())
                .Where(c => c != null)
                .ToList();
            List<CriterionMatrixRow> rows = (matrix.Rows ?? new List<CriterionMatrixRow>())
                .Where(r => r != null)
                .ToList();

            PdfFontPack fonts = CreatePdfFonts();

            using (var document = new PdfDocument())
            {
                document.Info.Title = "Candidate Comparison Report";
                using (var writer = new PdfLayoutWriter(document, PageOrientation.Landscape, 28.0, 28.0, 30.0, 30.0))
                {
                    writer.DrawParagraph("RECRUITER COMMITTEE SCORECARD", fonts.Eyebrow, PdfTextMuted, 0.0, 2.0);
                    writer.DrawParagraph("Candidate Comparison Report", fonts.Title, PdfTextPrimary, 0.0, 6.0);

                    if (!string.IsNullOrWhiteSpace(matrix.RoleSummary))
                    {
                        writer.DrawParagraph(matrix.RoleSummary, fonts.Body, PdfTextPrimary, 0.0, 6.0);
                    }

                    string metaLine = string.Format(
                        CultureInfo.InvariantCulture,
                        "Candidates: {0}  |  Criteria: {1}  |  Generated (UTC): {2}",
                        candidates.Count,
                        rows.Count,
                        FormatUtc(matrix.GeneratedAtUtc));
                    writer.DrawParagraph(metaLine, fonts.MutedSmall, PdfTextMuted, 0.0, 10.0);

                    // Audit warnings (OCR / Prompt Injection / Skipped Image-Only PDF)
                    AddComparisonAuditBoxPdf(writer, candidates, fonts);

                    // Candidate ranking table
                    if (candidates.Count > 0)
                    {
                        writer.DrawParagraph("Candidate Ranking Summary", fonts.Subheading, PdfTextPrimary, 6.0, 5.0);
                        var rankHeaders = new[] { "Rank", "Candidate", "Score", "Decision", "Audit & Evaluation Mode" };
                        var rankWidths = new[] { 8.0, 28.0, 12.0, 16.0, 36.0 };
                        var rankRows = new List<PdfTableRow>();

                        for (int i = 0; i < candidates.Count; i++)
                        {
                            CandidateEvaluationReport c = candidates[i];
                            var tableRow = new PdfTableRow();
                            tableRow.Cells.Add(new PdfCellSpec("#" + (i + 1).ToString(CultureInfo.InvariantCulture), fonts.BodyBold, PdfTextPrimary, PdfBgWhite));
                            tableRow.Cells.Add(new PdfCellSpec(c.CandidateName ?? "Unknown", fonts.BodyBold, PdfTextPrimary, PdfBgWhite));
                            tableRow.Cells.Add(new PdfCellSpec(c.Score.ToString(CultureInfo.InvariantCulture) + " / 100", fonts.Body, PdfTextPrimary, PdfBgWhite));
                            tableRow.Cells.Add(new PdfCellSpec(c.Decision ?? "Reject", fonts.BodyBold, PdfTextPrimary, GetPdfDecisionBg(c.Decision)));
                            tableRow.Cells.Add(new PdfCellSpec(BuildCandidateAuditTagsText(c), fonts.BodySmall, PdfTextSecondary, PdfBgWhite));
                            rankRows.Add(tableRow);
                        }

                        writer.DrawTable(rankWidths, rankHeaders, rankRows, fonts, 12.0);
                    }

                    // Side-by-side matrix table
                    if (candidates.Count > 0 && rows.Count > 0)
                    {
                        writer.DrawParagraph("Side-by-Side Criterion Matrix", fonts.Subheading, PdfTextPrimary, 6.0, 5.0);
                        int colCount = 1 + candidates.Count;
                        var matrixWidths = new double[colCount];
                        matrixWidths[0] = 22.0;
                        double candWidth = 78.0 / Math.Max(1, candidates.Count);
                        for (int i = 1; i < colCount; i++)
                        {
                            matrixWidths[i] = candWidth;
                        }

                        var matrixHeaders = new string[colCount];
                        matrixHeaders[0] = "Criterion";
                        for (int i = 0; i < candidates.Count; i++)
                        {
                            CandidateEvaluationReport c = candidates[i];
                            matrixHeaders[i + 1] = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\n({1}/100 - {2})",
                                c.CandidateName ?? "Unknown",
                                c.Score,
                                c.Decision ?? "Reject");
                        }

                        var matrixRows = new List<PdfTableRow>();
                        foreach (CriterionMatrixRow row in rows)
                        {
                            bool isDiff = highlightDifferences && row.HasDifference;
                            XColor rowBg = isDiff ? PdfDiffBg : PdfBgWhite;

                            string critLabel = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\nWeight: {1}%{2}{3}",
                                row.CriterionName ?? string.Empty,
                                row.Weight,
                                row.IsMandatory ? " | Mandatory" : string.Empty,
                                isDiff ? " | DIFF" : string.Empty);

                            var tableRow = new PdfTableRow();
                            tableRow.Cells.Add(new PdfCellSpec(critLabel, fonts.BodySmallBold, PdfTextPrimary, rowBg));

                            List<CandidateMatrixCell> cells = row.Cells ?? new List<CandidateMatrixCell>();
                            for (int i = 0; i < candidates.Count; i++)
                            {
                                CandidateMatrixCell cell = i < cells.Count ? cells[i] : null;
                                string cellText = FormatMatrixCellForPdf(cell);
                                tableRow.Cells.Add(new PdfCellSpec(cellText, fonts.BodySmall, PdfTextSecondary, rowBg));
                            }

                            matrixRows.Add(tableRow);
                        }

                        writer.DrawTable(matrixWidths, matrixHeaders, matrixRows, fonts, 12.0);
                    }

                    // Candidate interview questions & red flags
                    foreach (CandidateEvaluationReport c in candidates)
                    {
                        writer.DrawParagraph(
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "{0} ({1}/100 - {2})",
                                c.CandidateName ?? "Unknown Candidate",
                                c.Score,
                                c.Decision ?? "Reject"),
                            fonts.Subheading,
                            PdfTextPrimary,
                            6.0,
                            4.0);

                        if (!string.IsNullOrWhiteSpace(c.ExecutiveSummary))
                        {
                            writer.DrawParagraph(c.ExecutiveSummary, fonts.Body, PdfTextPrimary, 0.0, 5.0);
                        }

                        AddCandidateRedFlagsAndQuestionsPdf(writer, c, fonts);
                    }
                }

                document.Save(outputPath);
            }
        }

        /// <summary>
        /// Generates a local A4 Portrait PDF evaluation scorecard for a single candidate using PDFsharp with Unicode font support.
        /// </summary>
        public static void ExportSingleCandidatePdf(CandidateEvaluationReport report, string outputPath)
        {
            if (report == null)
            {
                throw new ArgumentNullException("report");
            }
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException("Output path cannot be empty.", "outputPath");
            }

            EnsureParentDirectory(outputPath);

            PdfFontPack fonts = CreatePdfFonts();

            using (var document = new PdfDocument())
            {
                document.Info.Title = "Candidate Evaluation Scorecard - " + (report.CandidateName ?? "Candidate");
                using (var writer = new PdfLayoutWriter(document, PageOrientation.Portrait, 32.0, 32.0, 34.0, 34.0))
                {
                    writer.DrawParagraph("AGENTIC RECRUITER SCORECARD", fonts.Eyebrow, PdfTextMuted, 0.0, 2.0);
                    writer.DrawParagraph(report.CandidateName ?? "Unknown Candidate", fonts.Title, PdfTextPrimary, 0.0, 6.0);

                    if (report.Rubric != null && !string.IsNullOrWhiteSpace(report.Rubric.RoleSummary))
                    {
                        writer.DrawParagraph("Role: " + report.Rubric.RoleSummary, fonts.Body, PdfTextPrimary, 0.0, 6.0);
                    }

                    // Metadata summary grid
                    var metaHeaders = new[] { "Weighted Score", "Decision", "Evaluation Mode", "Evaluated (UTC)" };
                    var metaWidths = new[] { 20.0, 25.0, 25.0, 30.0 };
                    var metaRow = new PdfTableRow();
                    metaRow.Cells.Add(new PdfCellSpec(report.Score.ToString(CultureInfo.InvariantCulture) + " / 100", fonts.BodyBold, PdfTextPrimary, PdfBgWhite));
                    metaRow.Cells.Add(new PdfCellSpec(report.Decision ?? "Reject", fonts.BodyBold, PdfTextPrimary, GetPdfDecisionBg(report.Decision)));
                    metaRow.Cells.Add(new PdfCellSpec((report.EvaluationMode ?? "Unknown") + " (" + (report.ModelUsed ?? string.Empty) + ")", fonts.BodySmall, PdfTextSecondary, PdfBgWhite));
                    metaRow.Cells.Add(new PdfCellSpec(FormatUtc(report.EvaluatedAtUtc), fonts.BodySmall, PdfTextSecondary, PdfBgWhite));

                    writer.DrawTable(metaWidths, metaHeaders, new List<PdfTableRow> { metaRow }, fonts, 10.0);

                    // Audit warnings
                    AddSingleAuditBoxPdf(writer, report, fonts);

                    // Executive summary
                    writer.DrawParagraph("Executive Summary", fonts.Subheading, PdfTextPrimary, 6.0, 4.0);
                    writer.DrawParagraph(
                        string.IsNullOrWhiteSpace(report.ExecutiveSummary)
                            ? "No executive summary recorded."
                            : report.ExecutiveSummary,
                        fonts.Body,
                        PdfTextPrimary,
                        0.0,
                        10.0);

                    // Rubric & Evidence table
                    writer.DrawParagraph("Weighted Rubric & Verified Evidence", fonts.Subheading, PdfTextPrimary, 6.0, 5.0);
                    List<EvidenceItem> evidence = (report.Evidence ?? new List<EvidenceItem>()).Where(e => e != null).ToList();
                    if (evidence.Count == 0)
                    {
                        writer.DrawParagraph("No criterion evidence items were recorded.", fonts.MutedSmall, PdfTextMuted, 0.0, 10.0);
                    }
                    else
                    {
                        var evHeaders = new[] { "Criterion", "Weight", "Status & Quote Check", "Verbatim Quote & Rationale" };
                        var evWidths = new[] { 22.0, 10.0, 18.0, 50.0 };
                        var evRows = new List<PdfTableRow>();

                        foreach (EvidenceItem item in evidence)
                        {
                            string statusLine = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\n[{1}]",
                                item.Status ?? "Missing",
                                item.QuoteVerified ? "Verified Quote" : "Unverified");

                            var quoteSb = new StringBuilder();
                            if (!string.IsNullOrWhiteSpace(item.Quote))
                            {
                                quoteSb.Append("\"").Append(item.Quote.Trim()).Append("\"");
                            }
                            if (!string.IsNullOrWhiteSpace(item.Rationale))
                            {
                                if (quoteSb.Length > 0)
                                {
                                    quoteSb.Append("\n");
                                }
                                quoteSb.Append(item.Rationale.Trim());
                            }

                            var evRow = new PdfTableRow();
                            evRow.Cells.Add(new PdfCellSpec(item.CriterionName ?? string.Empty, fonts.BodySmallBold, PdfTextPrimary, PdfBgWhite));
                            evRow.Cells.Add(new PdfCellSpec(item.Weight.ToString(CultureInfo.InvariantCulture) + "%", fonts.BodySmall, PdfTextSecondary, PdfBgWhite));
                            evRow.Cells.Add(new PdfCellSpec(statusLine, fonts.BodySmallBold, PdfTextPrimary, GetPdfStatusBg(item.Status, item.QuoteVerified)));
                            evRow.Cells.Add(new PdfCellSpec(quoteSb.Length > 0 ? quoteSb.ToString() : "-", fonts.BodySmall, PdfTextSecondary, PdfBgWhite));
                            evRows.Add(evRow);
                        }

                        writer.DrawTable(evWidths, evHeaders, evRows, fonts, 12.0);
                    }

                    AddCandidateRedFlagsAndQuestionsPdf(writer, report, fonts);
                }

                document.Save(outputPath);
            }
        }
        #endregion

        #region HTML HELPERS
        private static void AppendHtmlDocumentStart(StringBuilder sb, string title)
        {
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"en\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"utf-8\" />");
            sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "  <title>{0}</title>{1}",
                HtmlEncode(title),
                Environment.NewLine);
            sb.AppendLine("  <style>");
            sb.AppendLine("    :root {");
            sb.AppendLine("      --bg: #f9fafb;");
            sb.AppendLine("      --card: #ffffff;");
            sb.AppendLine("      --line: #e5e7eb;");
            sb.AppendLine("      --text: #111827;");
            sb.AppendLine("      --secondary: #4b5563;");
            sb.AppendLine("      --muted: #6b7280;");
            sb.AppendLine("      --accent: #2563eb;");
            sb.AppendLine("      --accent-soft: #eff6ff;");
            sb.AppendLine("      --diff-bg: #fffbeb;");
            sb.AppendLine("      --diff-accent: #d97706;");
            sb.AppendLine("      --success-bg: #ecfdf5;");
            sb.AppendLine("      --success-fg: #065f46;");
            sb.AppendLine("      --warn-bg: #fffbeb;");
            sb.AppendLine("      --warn-fg: #92400e;");
            sb.AppendLine("      --danger-bg: #fef2f2;");
            sb.AppendLine("      --danger-fg: #991b1b;");
            sb.AppendLine("    }");
            sb.AppendLine("    * { box-sizing: border-box; }");
            sb.AppendLine("    body { margin: 0; padding: 24px; background: var(--bg); color: var(--text); font-family: 'Geist', 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; font-size: 14px; line-height: 1.5; }");
            sb.AppendLine("    .container { max-width: 1180px; margin: 0 auto; display: flex; flex-direction: column; gap: 16px; }");
            sb.AppendLine("    .card { background: var(--card); border: 1px solid var(--line); border-radius: 10px; padding: 20px; }");
            sb.AppendLine("    .eyebrow { font-family: 'Geist Mono', ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; font-size: 11px; letter-spacing: 0.08em; text-transform: uppercase; color: var(--muted); margin-bottom: 6px; font-weight: 600; }");
            sb.AppendLine("    h1 { margin: 0 0 8px 0; font-size: 22px; font-weight: 700; letter-spacing: -0.02em; }");
            sb.AppendLine("    h2 { margin: 0 0 12px 0; font-size: 16px; font-weight: 600; }");
            sb.AppendLine("    h3 { margin: 14px 0 8px 0; font-size: 13px; font-weight: 600; text-transform: uppercase; letter-spacing: 0.04em; color: var(--secondary); }");
            sb.AppendLine("    .subtitle { margin: 0 0 12px 0; color: var(--secondary); }");
            sb.AppendLine("    .muted { color: var(--muted); margin: 0; }");
            sb.AppendLine("    .meta-row, .badge-row { display: flex; flex-wrap: wrap; gap: 6px; align-items: center; }");
            sb.AppendLine("    .pill { display: inline-block; padding: 2px 9px; border-radius: 999px; font-size: 11px; font-weight: 600; border: 1px solid var(--line); background: #f3f4f6; color: var(--secondary); white-space: nowrap; }");
            sb.AppendLine("    .pill-neutral { background: #f3f4f6; color: var(--secondary); border-color: var(--line); }");
            sb.AppendLine("    .pill-muted { background: #f9fafb; color: var(--muted); border-color: var(--line); }");
            sb.AppendLine("    .pill-accent { background: var(--accent-soft); color: var(--accent); border-color: #bfdbfe; }");
            sb.AppendLine("    .pill-success { background: var(--success-bg); color: var(--success-fg); border-color: #a7f3d0; }");
            sb.AppendLine("    .pill-warn { background: var(--warn-bg); color: var(--warn-fg); border-color: #fde68a; }");
            sb.AppendLine("    .pill-danger { background: var(--danger-bg); color: var(--danger-fg); border-color: #fecaca; }");
            sb.AppendLine("    .audit-banner { border-radius: 10px; padding: 14px 18px; border: 1px solid var(--line); }");
            sb.AppendLine("    .audit-clean { background: var(--success-bg); border-color: #a7f3d0; color: var(--success-fg); }");
            sb.AppendLine("    .audit-warn { background: var(--warn-bg); border-color: #fcd34d; color: var(--warn-fg); }");
            sb.AppendLine("    .audit-danger { background: var(--danger-bg); border-color: #fca5a5; color: var(--danger-fg); }");
            sb.AppendLine("    .audit-banner ul { margin: 6px 0 0 18px; padding: 0; }");
            sb.AppendLine("    .summary-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 12px; }");
            sb.AppendLine("    .summary-item { border: 1px solid var(--line); border-radius: 8px; padding: 14px; background: #fcfcfd; display: flex; flex-direction: column; gap: 6px; }");
            sb.AppendLine("    .summary-top { display: flex; justify-content: space-between; align-items: center; }");
            sb.AppendLine("    .rank-badge { font-family: 'Geist Mono', ui-monospace, monospace; font-size: 12px; font-weight: 700; color: var(--accent); }");
            sb.AppendLine("    .candidate-title { font-size: 15px; font-weight: 700; }");
            sb.AppendLine("    .score-line { display: flex; align-items: baseline; gap: 2px; }");
            sb.AppendLine("    .score-value { font-size: 24px; font-weight: 700; font-family: 'Geist Mono', ui-monospace, monospace; }");
            sb.AppendLine("    .score-max { font-size: 12px; color: var(--muted); }");
            sb.AppendLine("    .meta-caption { font-size: 12px; color: var(--muted); }");
            sb.AppendLine("    .detail-header { display: flex; justify-content: space-between; align-items: center; gap: 12px; flex-wrap: wrap; }");
            sb.AppendLine("    .table-wrap { overflow-x: auto; }");
            sb.AppendLine("    .matrix-table { width: 100%; border-collapse: collapse; font-size: 13px; }");
            sb.AppendLine("    .matrix-table th, .matrix-table td { border: 1px solid var(--line); padding: 10px 12px; text-align: left; vertical-align: top; }");
            sb.AppendLine("    .matrix-table thead th { background: #f3f4f6; font-weight: 600; color: var(--text); }");
            sb.AppendLine("    .th-name { font-weight: 700; font-size: 13px; }");
            sb.AppendLine("    .th-meta { font-size: 11px; color: var(--muted); font-weight: 500; margin-top: 2px; }");
            sb.AppendLine("    .criterion-col { min-width: 170px; }");
            sb.AppendLine("    .criterion-name { font-weight: 600; margin-bottom: 6px; }");
            sb.AppendLine("    .row-diff td { background: var(--diff-bg); }");
            sb.AppendLine("    .row-diff td.criterion-cell { box-shadow: inset 3px 0 0 var(--diff-accent); }");
            sb.AppendLine("    .quote { margin: 8px 0 4px 0; padding: 6px 10px; border-left: 3px solid #d1d5db; background: #f9fafb; color: var(--text); font-size: 12px; border-radius: 0 6px 6px 0; }");
            sb.AppendLine("    .rationale { font-size: 12px; color: var(--secondary); margin-top: 4px; }");
            sb.AppendLine("    .summary-text { margin: 4px 0 10px 0; color: var(--secondary); }");
            sb.AppendLine("    .flag-list, .question-list { margin: 6px 0 0 18px; padding: 0; }");
            sb.AppendLine("    .flag-list li, .question-list li { margin-bottom: 8px; }");
            sb.AppendLine("    .listen-for { font-size: 12px; color: var(--muted); margin-top: 2px; }");
            sb.AppendLine("    @page { size: A4; margin: 12mm; }");
            sb.AppendLine("    @media print {");
            sb.AppendLine("      body { background: #ffffff; padding: 0; font-size: 11px; -webkit-print-color-adjust: exact; print-color-adjust: exact; }");
            sb.AppendLine("      .container { max-width: none; gap: 10px; }");
            sb.AppendLine("      .card { break-inside: avoid; page-break-inside: avoid; padding: 14px; }");
            sb.AppendLine("      .matrix-table tr { break-inside: avoid; page-break-inside: avoid; }");
            sb.AppendLine("      .table-wrap { overflow: visible; }");
            sb.AppendLine("    }");
            sb.AppendLine("  </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
        }

        private static void AppendHtmlDocumentEnd(StringBuilder sb)
        {
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
        }

        private static void AppendComparisonAuditBannerHtml(StringBuilder sb, List<CandidateEvaluationReport> candidates)
        {
            List<CandidateEvaluationReport> injected = candidates.Where(c => c != null && c.InjectionDetected).ToList();
            List<CandidateEvaluationReport> ocrUsed = candidates.Where(c => c != null && c.UsedOcrFallback).ToList();
            List<CandidateEvaluationReport> skipped = candidates.Where(c => c != null && c.IsImageOnlyPdfSkipped).ToList();

            if (injected.Count == 0 && ocrUsed.Count == 0 && skipped.Count == 0)
            {
                sb.AppendLine("  <div class=\"audit-banner audit-clean\">");
                sb.AppendLine("    <strong>Security &amp; Extraction Audit:</strong> Clean &mdash; no prompt-injection directives detected and all resumes yielded searchable PDF text without OCR fallback.");
                sb.AppendLine("  </div>");
                return;
            }

            string bannerClass = injected.Count > 0 ? "audit-danger" : "audit-warn";
            sb.AppendFormat(CultureInfo.InvariantCulture, "  <div class=\"audit-banner {0}\">{1}", bannerClass, Environment.NewLine);
            sb.AppendLine("    <strong>OCR &amp; Security Audit Warning:</strong>");
            sb.AppendLine("    <ul>");

            foreach (CandidateEvaluationReport c in injected)
            {
                string signalSummary = (c.InjectionSignals != null && c.InjectionSignals.Count > 0)
                    ? string.Join("; ", c.InjectionSignals)
                    : "Directive pattern matched and neutralized";
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "      <li><strong>Prompt Injection Neutralized ({0}):</strong> {1}</li>{2}",
                    HtmlEncode(c.CandidateName ?? "Unknown"),
                    HtmlEncode(signalSummary),
                    Environment.NewLine);
            }

            foreach (CandidateEvaluationReport c in ocrUsed)
            {
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "      <li><strong>OCR Fallback Used ({0}):</strong> Text was extracted via OCR fallback from an image-based PDF; verify verbatim quotes carefully.</li>{1}",
                    HtmlEncode(c.CandidateName ?? "Unknown"),
                    Environment.NewLine);
            }

            foreach (CandidateEvaluationReport c in skipped)
            {
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "      <li><strong>Image-Only PDF Skipped ({0}):</strong> OCR fallback was disabled; scored 0/100 (Reject).</li>{1}",
                    HtmlEncode(c.CandidateName ?? "Unknown"),
                    Environment.NewLine);
            }

            sb.AppendLine("    </ul>");
            sb.AppendLine("  </div>");
        }

        private static void AppendSingleAuditBannerHtml(StringBuilder sb, CandidateEvaluationReport report)
        {
            if (!report.InjectionDetected && !report.UsedOcrFallback && !report.IsImageOnlyPdfSkipped)
            {
                sb.AppendLine("  <div class=\"audit-banner audit-clean\">");
                sb.AppendLine("    <strong>Security &amp; Extraction Audit:</strong> Clean &mdash; no prompt-injection directives detected and searchable PDF text was extracted cleanly.");
                sb.AppendLine("  </div>");
                return;
            }

            string bannerClass = report.InjectionDetected ? "audit-danger" : "audit-warn";
            sb.AppendFormat(CultureInfo.InvariantCulture, "  <div class=\"audit-banner {0}\">{1}", bannerClass, Environment.NewLine);
            sb.AppendLine("    <strong>OCR &amp; Security Audit Warning:</strong>");
            sb.AppendLine("    <ul>");

            if (report.InjectionDetected)
            {
                string signals = (report.InjectionSignals != null && report.InjectionSignals.Count > 0)
                    ? string.Join("; ", report.InjectionSignals)
                    : "Suspicious directive neutralized by C_Prompt_Guard";
                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "      <li><strong>Prompt Injection Neutralized:</strong> {0}</li>{1}",
                    HtmlEncode(signals),
                    Environment.NewLine);
            }

            if (report.UsedOcrFallback)
            {
                sb.AppendLine("      <li><strong>OCR Fallback Used:</strong> This PDF contained non-searchable pages and was processed with OCR fallback; verify critical claims against the source PDF.</li>");
            }

            if (report.IsImageOnlyPdfSkipped)
            {
                sb.AppendLine("      <li><strong>Image-Only PDF Skipped:</strong> This PDF had no extractable text and OCR fallback was disabled, resulting in Score 0 (Reject).</li>");
            }

            sb.AppendLine("    </ul>");
            sb.AppendLine("  </div>");
        }

        private static void AppendCandidateRedFlagsAndQuestionsHtml(StringBuilder sb, CandidateEvaluationReport report)
        {
            List<string> redFlags = report.RedFlags ?? new List<string>();
            sb.AppendLine("    <h3>Red Flags &amp; Audit Notes</h3>");
            if (redFlags.Count == 0)
            {
                sb.AppendLine("    <p class=\"muted\">None detected.</p>");
            }
            else
            {
                sb.AppendLine("    <ul class=\"flag-list\">");
                foreach (string flag in redFlags)
                {
                    if (!string.IsNullOrWhiteSpace(flag))
                    {
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "      <li>{0}</li>{1}",
                            HtmlEncode(flag),
                            Environment.NewLine);
                    }
                }
                sb.AppendLine("    </ul>");
            }

            List<InterviewQuestion> questions = report.InterviewQuestions ?? new List<InterviewQuestion>();
            sb.AppendLine("    <h3>Targeted Interview Questions</h3>");
            if (questions.Count == 0)
            {
                sb.AppendLine("    <p class=\"muted\">No competency gaps flagged; focus interviews on system depth and team alignment.</p>");
            }
            else
            {
                sb.AppendLine("    <ol class=\"question-list\">");
                foreach (InterviewQuestion q in questions)
                {
                    if (q == null || string.IsNullOrWhiteSpace(q.Question))
                    {
                        continue;
                    }

                    sb.AppendLine("      <li>");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "        <span class=\"pill pill-accent\">{0} &middot; {1}</span> {2}{3}",
                        HtmlEncode(q.TargetCriterion ?? "General"),
                        HtmlEncode(q.GapType ?? "Gap"),
                        HtmlEncode(q.Question),
                        Environment.NewLine);
                    if (!string.IsNullOrWhiteSpace(q.WhatToListenFor))
                    {
                        sb.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "        <div class=\"listen-for\"><strong>What to listen for:</strong> {0}</div>{1}",
                            HtmlEncode(q.WhatToListenFor),
                            Environment.NewLine);
                    }
                    sb.AppendLine("      </li>");
                }
                sb.AppendLine("    </ol>");
            }
        }

        private static string HtmlEncode(string value)
        {
            return WebUtility.HtmlEncode(value ?? string.Empty);
        }

        private static string GetDecisionPillClass(string decision)
        {
            if (string.Equals(decision, "Strong Hire", StringComparison.OrdinalIgnoreCase)
                || string.Equals(decision, "Hire", StringComparison.OrdinalIgnoreCase))
            {
                return "pill-success";
            }
            if (string.Equals(decision, "Hold", StringComparison.OrdinalIgnoreCase))
            {
                return "pill-warn";
            }
            return "pill-danger";
        }

        private static string GetStatusPillClass(string status)
        {
            if (string.Equals(status, "Matched", StringComparison.OrdinalIgnoreCase))
            {
                return "pill-success";
            }
            if (string.Equals(status, "Partial", StringComparison.OrdinalIgnoreCase))
            {
                return "pill-warn";
            }
            return "pill-danger";
        }
        #endregion

        #region PDF HELPERS
        private sealed class PdfFontPack
        {
            public XFont Eyebrow { get; set; }
            public XFont Title { get; set; }
            public XFont Subheading { get; set; }
            public XFont HeaderCell { get; set; }
            public XFont Body { get; set; }
            public XFont BodyBold { get; set; }
            public XFont BodySmall { get; set; }
            public XFont BodySmallBold { get; set; }
            public XFont MutedSmall { get; set; }
        }

        private sealed class PdfCellSpec
        {
            public string Text { get; private set; }
            public XFont Font { get; private set; }
            public XColor Foreground { get; private set; }
            public XColor Background { get; private set; }

            public PdfCellSpec(string text, XFont font, XColor foreground, XColor background)
            {
                Text = text ?? string.Empty;
                Font = font;
                Foreground = foreground;
                Background = background;
            }
        }

        private sealed class PdfTableRow
        {
            public readonly List<PdfCellSpec> Cells = new List<PdfCellSpec>();
        }

        private sealed class PdfLayoutWriter : IDisposable
        {
            private readonly PdfDocument _document;
            private readonly PageOrientation _orientation;
            private readonly double _marginLeft;
            private readonly double _marginRight;
            private readonly double _marginTop;
            private readonly double _marginBottom;
            private PdfPage _page;
            private XGraphics _gfx;
            private double _y;

            public PdfLayoutWriter(
                PdfDocument document,
                PageOrientation orientation,
                double marginLeft,
                double marginRight,
                double marginTop,
                double marginBottom)
            {
                _document = document;
                _orientation = orientation;
                _marginLeft = marginLeft;
                _marginRight = marginRight;
                _marginTop = marginTop;
                _marginBottom = marginBottom;
                StartNewPage();
            }

            private double ContentWidth
            {
                get { return _page.Width.Point - _marginLeft - _marginRight; }
            }

            private double PageBottom
            {
                get { return _page.Height.Point - _marginBottom; }
            }

            public void StartNewPage()
            {
                if (_gfx != null)
                {
                    _gfx.Dispose();
                    _gfx = null;
                }

                _page = _document.AddPage();
                _page.Size = PageSize.A4;
                _page.Orientation = _orientation;
                _gfx = XGraphics.FromPdfPage(_page);
                _y = _marginTop;
            }

            public void EnsureSpace(double requiredHeight)
            {
                if (_y + requiredHeight > PageBottom && _y > _marginTop + 1.0)
                {
                    StartNewPage();
                }
            }

            public void DrawParagraph(
                string text,
                XFont font,
                XColor color,
                double spacingBefore,
                double spacingAfter,
                double indent = 0.0)
            {
                if (spacingBefore > 0.0 && _y > _marginTop + 1.0)
                {
                    _y += spacingBefore;
                }

                double maxWidth = Math.Max(40.0, ContentWidth - indent);
                List<string> lines = WrapText(_gfx, text ?? string.Empty, font, maxWidth);
                if (lines.Count == 0)
                {
                    lines.Add(string.Empty);
                }

                double lineHeight = GetLineHeight(font);
                var brush = new XSolidBrush(color);

                for (int i = 0; i < lines.Count; i++)
                {
                    EnsureSpace(lineHeight);
                    _gfx.DrawString(
                        lines[i],
                        font,
                        brush,
                        new XRect(_marginLeft + indent, _y, maxWidth, lineHeight),
                        XStringFormats.TopLeft);
                    _y += lineHeight;
                }

                _y += spacingAfter;
            }

            public void DrawBoxedNotice(
                string text,
                XFont font,
                XColor fgColor,
                XColor bgColor,
                double spacingAfter)
            {
                const double padX = 8.0;
                const double padY = 6.0;
                double maxTextWidth = Math.Max(40.0, ContentWidth - (padX * 2.0));
                List<string> lines = WrapText(_gfx, text ?? string.Empty, font, maxTextWidth);
                if (lines.Count == 0)
                {
                    lines.Add(string.Empty);
                }

                double lineHeight = GetLineHeight(font);
                double boxHeight = (padY * 2.0) + (lines.Count * lineHeight);

                EnsureSpace(boxHeight);

                var rect = new XRect(_marginLeft, _y, ContentWidth, boxHeight);
                _gfx.DrawRectangle(new XSolidBrush(bgColor), rect);
                _gfx.DrawRectangle(new XPen(PdfBorderLine, 0.75), rect);

                var brush = new XSolidBrush(fgColor);
                double textY = _y + padY;
                for (int i = 0; i < lines.Count; i++)
                {
                    _gfx.DrawString(
                        lines[i],
                        font,
                        brush,
                        new XRect(_marginLeft + padX, textY, maxTextWidth, lineHeight),
                        XStringFormats.TopLeft);
                    textY += lineHeight;
                }

                _y += boxHeight + spacingAfter;
            }

            public void DrawTable(
                double[] widthPercentages,
                string[] headers,
                List<PdfTableRow> rows,
                PdfFontPack fonts,
                double spacingAfter)
            {
                if (widthPercentages == null || widthPercentages.Length == 0)
                {
                    return;
                }

                double totalPct = 0.0;
                for (int i = 0; i < widthPercentages.Length; i++)
                {
                    totalPct += Math.Max(1.0, widthPercentages[i]);
                }

                var colWidths = new double[widthPercentages.Length];
                for (int i = 0; i < widthPercentages.Length; i++)
                {
                    colWidths[i] = ContentWidth * (Math.Max(1.0, widthPercentages[i]) / totalPct);
                }

                PdfTableRow headerRow = null;
                if (headers != null && headers.Length == colWidths.Length)
                {
                    headerRow = new PdfTableRow();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        headerRow.Cells.Add(new PdfCellSpec(headers[i], fonts.HeaderCell, PdfTextPrimary, PdfHeaderBg));
                    }
                    DrawTableRow(headerRow, colWidths, 6.0, 6.0);
                }

                if (rows != null)
                {
                    foreach (PdfTableRow row in rows)
                    {
                        if (row == null)
                        {
                            continue;
                        }

                        double needed = MeasureRowHeight(row, colWidths, 5.0, 5.0);
                        if (_y + needed > PageBottom && _y > _marginTop + 1.0)
                        {
                            StartNewPage();
                            if (headerRow != null)
                            {
                                DrawTableRow(headerRow, colWidths, 6.0, 6.0);
                            }
                        }

                        DrawTableRow(row, colWidths, 5.0, 5.0);
                    }
                }

                _y += spacingAfter;
            }

            private double MeasureRowHeight(PdfTableRow row, double[] colWidths, double padTop, double padBottom)
            {
                const double padX = 6.0;
                double maxHeight = 16.0;

                for (int i = 0; i < colWidths.Length; i++)
                {
                    PdfCellSpec cell = i < row.Cells.Count ? row.Cells[i] : null;
                    if (cell == null)
                    {
                        continue;
                    }

                    double textWidth = Math.Max(16.0, colWidths[i] - (padX * 2.0));
                    List<string> lines = WrapText(_gfx, cell.Text, cell.Font, textWidth);
                    double lineHeight = GetLineHeight(cell.Font);
                    double cellHeight = padTop + padBottom + (Math.Max(1, lines.Count) * lineHeight);
                    if (cellHeight > maxHeight)
                    {
                        maxHeight = cellHeight;
                    }
                }

                return maxHeight;
            }

            private void DrawTableRow(PdfTableRow row, double[] colWidths, double padTop, double padBottom)
            {
                const double padX = 6.0;
                double rowHeight = MeasureRowHeight(row, colWidths, padTop, padBottom);
                var borderPen = new XPen(PdfBorderLine, 0.75);

                double cellX = _marginLeft;
                for (int i = 0; i < colWidths.Length; i++)
                {
                    double colWidth = colWidths[i];
                    PdfCellSpec cell = i < row.Cells.Count
                        ? row.Cells[i]
                        : new PdfCellSpec(string.Empty, null, PdfTextPrimary, PdfBgWhite);

                    var cellRect = new XRect(cellX, _y, colWidth, rowHeight);
                    _gfx.DrawRectangle(new XSolidBrush(cell.Background), cellRect);
                    _gfx.DrawRectangle(borderPen, cellRect);

                    if (cell.Font != null && !string.IsNullOrEmpty(cell.Text))
                    {
                        double textWidth = Math.Max(16.0, colWidth - (padX * 2.0));
                        List<string> lines = WrapText(_gfx, cell.Text, cell.Font, textWidth);
                        double lineHeight = GetLineHeight(cell.Font);
                        var brush = new XSolidBrush(cell.Foreground);

                        double lineY = _y + padTop;
                        for (int lineIdx = 0; lineIdx < lines.Count; lineIdx++)
                        {
                            if (lineY + lineHeight > _y + rowHeight)
                            {
                                break;
                            }
                            _gfx.DrawString(
                                lines[lineIdx],
                                cell.Font,
                                brush,
                                new XRect(cellX + padX, lineY, textWidth, lineHeight),
                                XStringFormats.TopLeft);
                            lineY += lineHeight;
                        }
                    }

                    cellX += colWidth;
                }

                _y += rowHeight;
            }

            private static double GetLineHeight(XFont font)
            {
                return Math.Max(font.GetHeight(), font.Size * 1.3);
            }

            private static List<string> WrapText(XGraphics gfx, string text, XFont font, double maxWidth)
            {
                var result = new List<string>();
                if (string.IsNullOrEmpty(text))
                {
                    return result;
                }

                string normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
                string[] rawLines = normalized.Split('\n');

                for (int i = 0; i < rawLines.Length; i++)
                {
                    string rawLine = rawLines[i];
                    if (rawLine.Length == 0)
                    {
                        result.Add(string.Empty);
                        continue;
                    }

                    string[] words = rawLine.Split(' ');
                    var current = new StringBuilder();

                    for (int w = 0; w < words.Length; w++)
                    {
                        string word = words[w];
                        string candidate = current.Length == 0 ? word : (current.ToString() + " " + word);

                        if (gfx.MeasureString(candidate, font).Width <= maxWidth)
                        {
                            current.Clear();
                            current.Append(candidate);
                            continue;
                        }

                        if (current.Length > 0)
                        {
                            result.Add(current.ToString());
                            current.Clear();
                        }

                        if (gfx.MeasureString(word, font).Width <= maxWidth)
                        {
                            current.Append(word);
                        }
                        else
                        {
                            // Break long unbroken tokens cleanly so cell borders are never overflowed.
                            var chunk = new StringBuilder();
                            for (int c = 0; c < word.Length; c++)
                            {
                                chunk.Append(word[c]);
                                if (gfx.MeasureString(chunk.ToString(), font).Width > maxWidth && chunk.Length > 1)
                                {
                                    char last = chunk[chunk.Length - 1];
                                    chunk.Length = chunk.Length - 1;
                                    result.Add(chunk.ToString());
                                    chunk.Clear();
                                    chunk.Append(last);
                                }
                            }
                            if (chunk.Length > 0)
                            {
                                current.Append(chunk.ToString());
                            }
                        }
                    }

                    if (current.Length > 0)
                    {
                        result.Add(current.ToString());
                    }
                }

                return result;
            }

            public void Dispose()
            {
                if (_gfx != null)
                {
                    _gfx.Dispose();
                    _gfx = null;
                }
            }
        }

        private static PdfFontPack CreatePdfFonts()
        {
            var unicodeOptions = new XPdfFontOptions(PdfFontEncoding.Unicode);
            const string fontFamily = "Arial";

            return new PdfFontPack
            {
                Eyebrow = new XFont(fontFamily, 8.0, XFontStyleEx.Bold, unicodeOptions),
                Title = new XFont(fontFamily, 17.0, XFontStyleEx.Bold, unicodeOptions),
                Subheading = new XFont(fontFamily, 11.5, XFontStyleEx.Bold, unicodeOptions),
                HeaderCell = new XFont(fontFamily, 8.5, XFontStyleEx.Bold, unicodeOptions),
                Body = new XFont(fontFamily, 9.5, XFontStyleEx.Regular, unicodeOptions),
                BodyBold = new XFont(fontFamily, 9.5, XFontStyleEx.Bold, unicodeOptions),
                BodySmall = new XFont(fontFamily, 8.0, XFontStyleEx.Regular, unicodeOptions),
                BodySmallBold = new XFont(fontFamily, 8.0, XFontStyleEx.Bold, unicodeOptions),
                MutedSmall = new XFont(fontFamily, 8.0, XFontStyleEx.Regular, unicodeOptions)
            };
        }

        private static void EnsureParentDirectory(string outputPath)
        {
            string fullPath = Path.GetFullPath(outputPath);
            string dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        private static void AddComparisonAuditBoxPdf(
            PdfLayoutWriter writer,
            List<CandidateEvaluationReport> candidates,
            PdfFontPack fonts)
        {
            var lines = new List<string>();
            bool hasInjection = false;

            foreach (CandidateEvaluationReport c in candidates)
            {
                if (c.InjectionDetected)
                {
                    hasInjection = true;
                    string signals = (c.InjectionSignals != null && c.InjectionSignals.Count > 0)
                        ? string.Join("; ", c.InjectionSignals)
                        : "Directive pattern matched";
                    lines.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "- Prompt Injection Neutralized ({0}): {1}",
                        c.CandidateName ?? "Unknown",
                        signals));
                }
                if (c.UsedOcrFallback)
                {
                    lines.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "- OCR Fallback Used ({0}): Extracted via OCR fallback; verify quotes against original PDF.",
                        c.CandidateName ?? "Unknown"));
                }
                if (c.IsImageOnlyPdfSkipped)
                {
                    lines.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "- Image-Only PDF Skipped ({0}): OCR fallback disabled; scored 0/100 (Reject).",
                        c.CandidateName ?? "Unknown"));
                }
            }

            AddAuditNoticeTablePdf(writer, lines, hasInjection, fonts);
        }

        private static void AddSingleAuditBoxPdf(
            PdfLayoutWriter writer,
            CandidateEvaluationReport report,
            PdfFontPack fonts)
        {
            var lines = new List<string>();
            if (report.InjectionDetected)
            {
                string signals = (report.InjectionSignals != null && report.InjectionSignals.Count > 0)
                    ? string.Join("; ", report.InjectionSignals)
                    : "Directive pattern matched";
                lines.Add("- Prompt Injection Neutralized: " + signals);
            }
            if (report.UsedOcrFallback)
            {
                lines.Add("- OCR Fallback Used: Text was extracted via OCR fallback; verify quotes against original PDF.");
            }
            if (report.IsImageOnlyPdfSkipped)
            {
                lines.Add("- Image-Only PDF Skipped: No searchable text and OCR fallback disabled (Score 0, Reject).");
            }

            AddAuditNoticeTablePdf(writer, lines, report.InjectionDetected, fonts);
        }

        private static void AddAuditNoticeTablePdf(
            PdfLayoutWriter writer,
            List<string> warningLines,
            bool isDanger,
            PdfFontPack fonts)
        {
            if (warningLines.Count == 0)
            {
                writer.DrawBoxedNotice(
                    "Security & Extraction Audit: Clean (No prompt injection detected; searchable PDF text used).",
                    fonts.BodySmallBold,
                    PdfSuccessFg,
                    PdfSuccessBg,
                    10.0);
            }
            else
            {
                XColor fg = isDanger ? PdfDangerFg : PdfWarnFg;
                XColor bg = isDanger ? PdfDangerBg : PdfWarnBg;
                string message = "OCR & Security Audit Warning:\n" + string.Join("\n", warningLines);
                writer.DrawBoxedNotice(message, fonts.BodySmall, fg, bg, 10.0);
            }
        }

        private static void AddCandidateRedFlagsAndQuestionsPdf(
            PdfLayoutWriter writer,
            CandidateEvaluationReport report,
            PdfFontPack fonts)
        {
            List<string> flags = (report.RedFlags ?? new List<string>()).Where(f => !string.IsNullOrWhiteSpace(f)).ToList();
            writer.DrawParagraph("Red Flags & Security Audit", fonts.BodyBold, PdfTextPrimary, 4.0, 3.0);

            if (flags.Count == 0)
            {
                writer.DrawParagraph("- None detected.", fonts.BodySmall, PdfTextSecondary, 0.0, 6.0);
            }
            else
            {
                foreach (string flag in flags)
                {
                    writer.DrawParagraph("- " + flag.Trim(), fonts.BodySmall, PdfTextSecondary, 0.0, 2.0);
                }
            }

            List<InterviewQuestion> questions = (report.InterviewQuestions ?? new List<InterviewQuestion>())
                .Where(q => q != null && !string.IsNullOrWhiteSpace(q.Question))
                .ToList();
            writer.DrawParagraph("Targeted Interview Questions", fonts.BodyBold, PdfTextPrimary, 6.0, 3.0);

            if (questions.Count == 0)
            {
                writer.DrawParagraph("- No competency gaps flagged.", fonts.BodySmall, PdfTextSecondary, 0.0, 8.0);
            }
            else
            {
                for (int i = 0; i < questions.Count; i++)
                {
                    InterviewQuestion q = questions[i];
                    string qLine = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}. [{1} - {2}] {3}",
                        i + 1,
                        q.TargetCriterion ?? "General",
                        q.GapType ?? "Gap",
                        q.Question.Trim());
                    writer.DrawParagraph(qLine, fonts.BodySmallBold, PdfTextPrimary, 0.0, 1.0);

                    if (!string.IsNullOrWhiteSpace(q.WhatToListenFor))
                    {
                        writer.DrawParagraph(
                            "What to listen for: " + q.WhatToListenFor.Trim(),
                            fonts.MutedSmall,
                            PdfTextMuted,
                            0.0,
                            4.0,
                            12.0);
                    }
                }
            }
        }

        private static string FormatMatrixCellForPdf(CandidateMatrixCell cell)
        {
            if (cell == null)
            {
                return "Missing [Unverified]";
            }

            var sb = new StringBuilder();
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "{0} [{1}]",
                cell.Status ?? "Missing",
                cell.QuoteVerified ? "Verified Quote" : "Unverified");

            if (!string.IsNullOrWhiteSpace(cell.Quote))
            {
                sb.AppendLine();
                sb.Append("\"").Append(cell.Quote.Trim()).Append("\"");
            }
            if (!string.IsNullOrWhiteSpace(cell.Rationale))
            {
                sb.AppendLine();
                sb.Append(cell.Rationale.Trim());
            }

            return sb.ToString();
        }

        private static string BuildCandidateAuditTagsText(CandidateEvaluationReport report)
        {
            var parts = new List<string>();
            parts.Add(report.EvaluationMode ?? "Unknown");
            if (report.InjectionDetected)
            {
                parts.Add("Injection Flagged");
            }
            if (report.UsedOcrFallback)
            {
                parts.Add("OCR Used");
            }
            if (report.IsImageOnlyPdfSkipped)
            {
                parts.Add("Image-Only Skipped");
            }
            return string.Join(" | ", parts);
        }

        private static XColor GetPdfDecisionBg(string decision)
        {
            if (string.Equals(decision, "Strong Hire", StringComparison.OrdinalIgnoreCase)
                || string.Equals(decision, "Hire", StringComparison.OrdinalIgnoreCase))
            {
                return PdfSuccessBg;
            }
            if (string.Equals(decision, "Hold", StringComparison.OrdinalIgnoreCase))
            {
                return PdfWarnBg;
            }
            return PdfDangerBg;
        }

        private static XColor GetPdfStatusBg(string status, bool quoteVerified)
        {
            if (quoteVerified && string.Equals(status, "Matched", StringComparison.OrdinalIgnoreCase))
            {
                return PdfSuccessBg;
            }
            if (quoteVerified && string.Equals(status, "Partial", StringComparison.OrdinalIgnoreCase))
            {
                return PdfWarnBg;
            }
            return PdfDangerBg;
        }

        private static string FormatUtc(DateTime utc)
        {
            DateTime effective = utc == default(DateTime) ? DateTime.UtcNow : utc.ToUniversalTime();
            return effective.ToString("yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture);
        }
        #endregion
    }
    #endregion
}
