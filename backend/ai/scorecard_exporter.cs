#region HEADER
// File: scorecard_exporter.cs
// Project: CV_Analyser
// Description: Standalone XSS-safe HTML5 and iTextSharp PDF scorecard exporters for single and multi-candidate evaluations
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfFont = iTextSharp.text.Font;
#endregion

namespace CV_Analyser.Backend.AI
{
    #region EXPORTER
    /// <summary>
    /// Exports single-candidate and multi-candidate comparison scorecards to standalone HTML5 (A4 print-ready)
    /// and local PDF hiring reports via iTextSharp.
    /// </summary>
    public static class C_Scorecard_Exporter
    {
        #region CONSTANTS
        private static readonly BaseColor PdfBgMuted = new BaseColor(249, 250, 251);
        private static readonly BaseColor PdfHeaderBg = new BaseColor(243, 244, 246);
        private static readonly BaseColor PdfBorderLine = new BaseColor(229, 231, 235);
        private static readonly BaseColor PdfTextPrimary = new BaseColor(17, 24, 39);
        private static readonly BaseColor PdfTextSecondary = new BaseColor(75, 85, 99);
        private static readonly BaseColor PdfTextMuted = new BaseColor(107, 114, 128);
        private static readonly BaseColor PdfAccent = new BaseColor(37, 99, 235);
        private static readonly BaseColor PdfDiffBg = new BaseColor(255, 251, 235);
        private static readonly BaseColor PdfSuccessBg = new BaseColor(236, 253, 245);
        private static readonly BaseColor PdfSuccessFg = new BaseColor(6, 95, 70);
        private static readonly BaseColor PdfWarnBg = new BaseColor(255, 251, 235);
        private static readonly BaseColor PdfWarnFg = new BaseColor(146, 64, 14);
        private static readonly BaseColor PdfDangerBg = new BaseColor(254, 242, 242);
        private static readonly BaseColor PdfDangerFg = new BaseColor(153, 27, 27);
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
        /// Generates a local PDF hiring comparison report using iTextSharp with Unicode font support.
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
            Rectangle pageSize = candidates.Count > 2 ? PageSize.A4.Rotate() : PageSize.A4;

            using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var document = new Document(pageSize, 28f, 28f, 30f, 30f);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                writer.CloseStream = false;

                document.Open();
                try
                {
                    AddPdfSectionEyebrow(document, "RECRUITER COMMITTEE SCORECARD", fonts);
                    AddPdfTitle(document, "Candidate Comparison Report", fonts);

                    if (!string.IsNullOrWhiteSpace(matrix.RoleSummary))
                    {
                        var rolePara = new Paragraph(matrix.RoleSummary, fonts.Body);
                        rolePara.SpacingAfter = 6f;
                        document.Add(rolePara);
                    }

                    string metaLine = string.Format(
                        CultureInfo.InvariantCulture,
                        "Candidates: {0}  |  Criteria: {1}  |  Generated (UTC): {2}",
                        candidates.Count,
                        rows.Count,
                        FormatUtc(matrix.GeneratedAtUtc));
                    var metaPara = new Paragraph(metaLine, fonts.MutedSmall);
                    metaPara.SpacingAfter = 10f;
                    document.Add(metaPara);

                    // Audit warnings (OCR / Prompt Injection / Skipped Image-Only PDF)
                    AddComparisonAuditBoxPdf(document, candidates, fonts);

                    // Candidate ranking table
                    if (candidates.Count > 0)
                    {
                        AddPdfSubheading(document, "Candidate Ranking Summary", fonts);
                        var rankTable = new PdfPTable(5);
                        rankTable.WidthPercentage = 100f;
                        rankTable.HeaderRows = 1;
                        rankTable.SetWidths(new float[] { 8f, 28f, 12f, 16f, 36f });
                        rankTable.SpacingAfter = 12f;

                        AddPdfHeaderCell(rankTable, "Rank", fonts);
                        AddPdfHeaderCell(rankTable, "Candidate", fonts);
                        AddPdfHeaderCell(rankTable, "Score", fonts);
                        AddPdfHeaderCell(rankTable, "Decision", fonts);
                        AddPdfHeaderCell(rankTable, "Audit & Evaluation Mode", fonts);

                        for (int i = 0; i < candidates.Count; i++)
                        {
                            CandidateEvaluationReport c = candidates[i];
                            AddPdfBodyCell(rankTable, "#" + (i + 1).ToString(CultureInfo.InvariantCulture), fonts.BodyBold, BaseColor.WHITE);
                            AddPdfBodyCell(rankTable, c.CandidateName ?? "Unknown", fonts.BodyBold, BaseColor.WHITE);
                            AddPdfBodyCell(rankTable, c.Score.ToString(CultureInfo.InvariantCulture) + " / 100", fonts.Body, BaseColor.WHITE);
                            AddPdfBodyCell(rankTable, c.Decision ?? "Reject", fonts.BodyBold, GetPdfDecisionBg(c.Decision));
                            AddPdfBodyCell(rankTable, BuildCandidateAuditTagsText(c), fonts.BodySmall, BaseColor.WHITE);
                        }

                        document.Add(rankTable);
                    }

                    // Side-by-side matrix table
                    if (candidates.Count > 0 && rows.Count > 0)
                    {
                        AddPdfSubheading(document, "Side-by-Side Criterion Matrix", fonts);
                        int colCount = 1 + candidates.Count;
                        var matrixTable = new PdfPTable(colCount);
                        matrixTable.WidthPercentage = 100f;
                        matrixTable.HeaderRows = 1;
                        matrixTable.SpacingAfter = 12f;

                        float[] widths = new float[colCount];
                        widths[0] = 22f;
                        float candWidth = 78f / Math.Max(1, candidates.Count);
                        for (int i = 1; i < colCount; i++)
                        {
                            widths[i] = candWidth;
                        }
                        matrixTable.SetWidths(widths);

                        AddPdfHeaderCell(matrixTable, "Criterion", fonts);
                        foreach (CandidateEvaluationReport c in candidates)
                        {
                            string header = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\n({1}/100 - {2})",
                                c.CandidateName ?? "Unknown",
                                c.Score,
                                c.Decision ?? "Reject");
                            AddPdfHeaderCell(matrixTable, header, fonts);
                        }

                        foreach (CriterionMatrixRow row in rows)
                        {
                            bool isDiff = highlightDifferences && row.HasDifference;
                            BaseColor rowBg = isDiff ? PdfDiffBg : BaseColor.WHITE;

                            string critLabel = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\nWeight: {1}%{2}{3}",
                                row.CriterionName ?? string.Empty,
                                row.Weight,
                                row.IsMandatory ? " | Mandatory" : string.Empty,
                                isDiff ? " | DIFF" : string.Empty);
                            AddPdfBodyCell(matrixTable, critLabel, fonts.BodySmallBold, rowBg);

                            List<CandidateMatrixCell> cells = row.Cells ?? new List<CandidateMatrixCell>();
                            for (int i = 0; i < candidates.Count; i++)
                            {
                                CandidateMatrixCell cell = i < cells.Count ? cells[i] : null;
                                string cellText = FormatMatrixCellForPdf(cell);
                                AddPdfBodyCell(matrixTable, cellText, fonts.BodySmall, rowBg);
                            }
                        }

                        document.Add(matrixTable);
                    }

                    // Candidate interview questions & red flags
                    foreach (CandidateEvaluationReport c in candidates)
                    {
                        AddPdfSubheading(
                            document,
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "{0} ({1}/100 - {2})",
                                c.CandidateName ?? "Unknown Candidate",
                                c.Score,
                                c.Decision ?? "Reject"),
                            fonts);

                        if (!string.IsNullOrWhiteSpace(c.ExecutiveSummary))
                        {
                            var summaryPara = new Paragraph(c.ExecutiveSummary, fonts.Body);
                            summaryPara.SpacingAfter = 5f;
                            document.Add(summaryPara);
                        }

                        AddCandidateRedFlagsAndQuestionsPdf(document, c, fonts);
                    }
                }
                finally
                {
                    if (document.IsOpen())
                    {
                        document.Close();
                    }
                }
            }
        }

        /// <summary>
        /// Generates a local PDF evaluation scorecard for a single candidate using iTextSharp with Unicode font support.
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

            using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var document = new Document(PageSize.A4, 32f, 32f, 34f, 34f);
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                writer.CloseStream = false;

                document.Open();
                try
                {
                    AddPdfSectionEyebrow(document, "AGENTIC RECRUITER SCORECARD", fonts);
                    AddPdfTitle(document, report.CandidateName ?? "Unknown Candidate", fonts);

                    if (report.Rubric != null && !string.IsNullOrWhiteSpace(report.Rubric.RoleSummary))
                    {
                        var rolePara = new Paragraph("Role: " + report.Rubric.RoleSummary, fonts.Body);
                        rolePara.SpacingAfter = 6f;
                        document.Add(rolePara);
                    }

                    // Metadata summary grid
                    var metaTable = new PdfPTable(4);
                    metaTable.WidthPercentage = 100f;
                    metaTable.SetWidths(new float[] { 20f, 25f, 25f, 30f });
                    metaTable.SpacingAfter = 10f;

                    AddPdfHeaderCell(metaTable, "Weighted Score", fonts);
                    AddPdfHeaderCell(metaTable, "Decision", fonts);
                    AddPdfHeaderCell(metaTable, "Evaluation Mode", fonts);
                    AddPdfHeaderCell(metaTable, "Evaluated (UTC)", fonts);

                    AddPdfBodyCell(metaTable, report.Score.ToString(CultureInfo.InvariantCulture) + " / 100", fonts.BodyBold, BaseColor.WHITE);
                    AddPdfBodyCell(metaTable, report.Decision ?? "Reject", fonts.BodyBold, GetPdfDecisionBg(report.Decision));
                    AddPdfBodyCell(metaTable, (report.EvaluationMode ?? "Unknown") + " (" + (report.ModelUsed ?? string.Empty) + ")", fonts.BodySmall, BaseColor.WHITE);
                    AddPdfBodyCell(metaTable, FormatUtc(report.EvaluatedAtUtc), fonts.BodySmall, BaseColor.WHITE);
                    document.Add(metaTable);

                    // Audit warnings
                    AddSingleAuditBoxPdf(document, report, fonts);

                    // Executive summary
                    AddPdfSubheading(document, "Executive Summary", fonts);
                    var execPara = new Paragraph(
                        string.IsNullOrWhiteSpace(report.ExecutiveSummary)
                            ? "No executive summary recorded."
                            : report.ExecutiveSummary,
                        fonts.Body);
                    execPara.SpacingAfter = 10f;
                    document.Add(execPara);

                    // Rubric & Evidence table
                    AddPdfSubheading(document, "Weighted Rubric & Verified Evidence", fonts);
                    List<EvidenceItem> evidence = (report.Evidence ?? new List<EvidenceItem>()).Where(e => e != null).ToList();
                    if (evidence.Count == 0)
                    {
                        var emptyPara = new Paragraph("No criterion evidence items were recorded.", fonts.MutedSmall);
                        emptyPara.SpacingAfter = 10f;
                        document.Add(emptyPara);
                    }
                    else
                    {
                        var evTable = new PdfPTable(4);
                        evTable.WidthPercentage = 100f;
                        evTable.HeaderRows = 1;
                        evTable.SetWidths(new float[] { 22f, 10f, 18f, 50f });
                        evTable.SpacingAfter = 12f;

                        AddPdfHeaderCell(evTable, "Criterion", fonts);
                        AddPdfHeaderCell(evTable, "Weight", fonts);
                        AddPdfHeaderCell(evTable, "Status & Quote Check", fonts);
                        AddPdfHeaderCell(evTable, "Verbatim Quote & Rationale", fonts);

                        foreach (EvidenceItem item in evidence)
                        {
                            AddPdfBodyCell(evTable, item.CriterionName ?? string.Empty, fonts.BodySmallBold, BaseColor.WHITE);
                            AddPdfBodyCell(evTable, item.Weight.ToString(CultureInfo.InvariantCulture) + "%", fonts.BodySmall, BaseColor.WHITE);

                            string statusLine = string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}\n[{1}]",
                                item.Status ?? "Missing",
                                item.QuoteVerified ? "Verified Quote" : "Unverified");
                            AddPdfBodyCell(evTable, statusLine, fonts.BodySmallBold, GetPdfStatusBg(item.Status, item.QuoteVerified));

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
                            AddPdfBodyCell(evTable, quoteSb.Length > 0 ? quoteSb.ToString() : "-", fonts.BodySmall, BaseColor.WHITE);
                        }

                        document.Add(evTable);
                    }

                    AddCandidateRedFlagsAndQuestionsPdf(document, report, fonts);
                }
                finally
                {
                    if (document.IsOpen())
                    {
                        document.Close();
                    }
                }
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
            public PdfFont Eyebrow { get; set; }
            public PdfFont Title { get; set; }
            public PdfFont Subheading { get; set; }
            public PdfFont HeaderCell { get; set; }
            public PdfFont Body { get; set; }
            public PdfFont BodyBold { get; set; }
            public PdfFont BodySmall { get; set; }
            public PdfFont BodySmallBold { get; set; }
            public PdfFont MutedSmall { get; set; }
        }

        private static PdfFontPack CreatePdfFonts()
        {
            BaseFont regularBase = null;
            BaseFont boldBase = null;

            try
            {
                string fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
                if (!string.IsNullOrWhiteSpace(fontsDir))
                {
                    string arialPath = Path.Combine(fontsDir, "arial.ttf");
                    if (File.Exists(arialPath))
                    {
                        regularBase = BaseFont.CreateFont(arialPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    }

                    string arialBoldPath = Path.Combine(fontsDir, "arialbd.ttf");
                    if (File.Exists(arialBoldPath))
                    {
                        boldBase = BaseFont.CreateFont(arialBoldPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    }
                    else if (regularBase != null)
                    {
                        boldBase = regularBase;
                    }
                }
            }
            catch
            {
                regularBase = null;
                boldBase = null;
            }

            if (regularBase == null)
            {
                regularBase = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            }
            if (boldBase == null)
            {
                boldBase = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            }

            return new PdfFontPack
            {
                Eyebrow = new PdfFont(boldBase, 8f, PdfFont.NORMAL, PdfTextMuted),
                Title = new PdfFont(boldBase, 17f, PdfFont.NORMAL, PdfTextPrimary),
                Subheading = new PdfFont(boldBase, 11.5f, PdfFont.NORMAL, PdfTextPrimary),
                HeaderCell = new PdfFont(boldBase, 8.5f, PdfFont.NORMAL, PdfTextPrimary),
                Body = new PdfFont(regularBase, 9.5f, PdfFont.NORMAL, PdfTextPrimary),
                BodyBold = new PdfFont(boldBase, 9.5f, PdfFont.NORMAL, PdfTextPrimary),
                BodySmall = new PdfFont(regularBase, 8f, PdfFont.NORMAL, PdfTextSecondary),
                BodySmallBold = new PdfFont(boldBase, 8f, PdfFont.NORMAL, PdfTextPrimary),
                MutedSmall = new PdfFont(regularBase, 8f, PdfFont.NORMAL, PdfTextMuted)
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

        private static void AddPdfSectionEyebrow(Document document, string text, PdfFontPack fonts)
        {
            var para = new Paragraph(text, fonts.Eyebrow);
            para.SpacingAfter = 2f;
            document.Add(para);
        }

        private static void AddPdfTitle(Document document, string text, PdfFontPack fonts)
        {
            var para = new Paragraph(text, fonts.Title);
            para.SpacingAfter = 6f;
            document.Add(para);
        }

        private static void AddPdfSubheading(Document document, string text, PdfFontPack fonts)
        {
            var para = new Paragraph(text, fonts.Subheading);
            para.SpacingBefore = 6f;
            para.SpacingAfter = 5f;
            document.Add(para);
        }

        private static void AddPdfHeaderCell(PdfPTable table, string text, PdfFontPack fonts)
        {
            var cell = new PdfPCell(new Phrase(text ?? string.Empty, fonts.HeaderCell));
            cell.BackgroundColor = PdfHeaderBg;
            cell.BorderColor = PdfBorderLine;
            cell.BorderWidth = 0.75f;
            cell.PaddingTop = 6f;
            cell.PaddingBottom = 6f;
            cell.PaddingLeft = 7f;
            cell.PaddingRight = 7f;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            table.AddCell(cell);
        }

        private static void AddPdfBodyCell(PdfPTable table, string text, PdfFont font, BaseColor background)
        {
            var cell = new PdfPCell(new Phrase(text ?? string.Empty, font));
            cell.BackgroundColor = background ?? BaseColor.WHITE;
            cell.BorderColor = PdfBorderLine;
            cell.BorderWidth = 0.75f;
            cell.PaddingTop = 5f;
            cell.PaddingBottom = 5f;
            cell.PaddingLeft = 7f;
            cell.PaddingRight = 7f;
            cell.VerticalAlignment = Element.ALIGN_TOP;
            table.AddCell(cell);
        }

        private static void AddComparisonAuditBoxPdf(
            Document document,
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

            AddAuditNoticeTablePdf(document, lines, hasInjection, fonts);
        }

        private static void AddSingleAuditBoxPdf(
            Document document,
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

            AddAuditNoticeTablePdf(document, lines, report.InjectionDetected, fonts);
        }

        private static void AddAuditNoticeTablePdf(
            Document document,
            List<string> warningLines,
            bool isDanger,
            PdfFontPack fonts)
        {
            var box = new PdfPTable(1);
            box.WidthPercentage = 100f;
            box.SpacingAfter = 10f;

            if (warningLines.Count == 0)
            {
                var cleanFont = new PdfFont(fonts.BodySmallBold.BaseFont, 8.5f, PdfFont.NORMAL, PdfSuccessFg);
                AddPdfBodyCell(
                    box,
                    "Security & Extraction Audit: Clean (No prompt injection detected; searchable PDF text used).",
                    cleanFont,
                    PdfSuccessBg);
            }
            else
            {
                BaseColor fg = isDanger ? PdfDangerFg : PdfWarnFg;
                BaseColor bg = isDanger ? PdfDangerBg : PdfWarnBg;
                var warnFont = new PdfFont(fonts.BodySmall.BaseFont, 8.5f, PdfFont.NORMAL, fg);
                string message = "OCR & Security Audit Warning:\n" + string.Join("\n", warningLines);
                AddPdfBodyCell(box, message, warnFont, bg);
            }

            document.Add(box);
        }

        private static void AddCandidateRedFlagsAndQuestionsPdf(
            Document document,
            CandidateEvaluationReport report,
            PdfFontPack fonts)
        {
            List<string> flags = (report.RedFlags ?? new List<string>()).Where(f => !string.IsNullOrWhiteSpace(f)).ToList();
            var flagHeading = new Paragraph("Red Flags & Security Audit", fonts.BodyBold);
            flagHeading.SpacingBefore = 4f;
            flagHeading.SpacingAfter = 3f;
            document.Add(flagHeading);

            if (flags.Count == 0)
            {
                var nonePara = new Paragraph("- None detected.", fonts.BodySmall);
                nonePara.SpacingAfter = 6f;
                document.Add(nonePara);
            }
            else
            {
                foreach (string flag in flags)
                {
                    var itemPara = new Paragraph("- " + flag.Trim(), fonts.BodySmall);
                    itemPara.SpacingAfter = 2f;
                    document.Add(itemPara);
                }
            }

            List<InterviewQuestion> questions = (report.InterviewQuestions ?? new List<InterviewQuestion>())
                .Where(q => q != null && !string.IsNullOrWhiteSpace(q.Question))
                .ToList();
            var qHeading = new Paragraph("Targeted Interview Questions", fonts.BodyBold);
            qHeading.SpacingBefore = 6f;
            qHeading.SpacingAfter = 3f;
            document.Add(qHeading);

            if (questions.Count == 0)
            {
                var noQPara = new Paragraph("- No competency gaps flagged.", fonts.BodySmall);
                noQPara.SpacingAfter = 8f;
                document.Add(noQPara);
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
                    var qPara = new Paragraph(qLine, fonts.BodySmallBold);
                    qPara.SpacingAfter = 1f;
                    document.Add(qPara);

                    if (!string.IsNullOrWhiteSpace(q.WhatToListenFor))
                    {
                        var listenPara = new Paragraph("   What to listen for: " + q.WhatToListenFor.Trim(), fonts.MutedSmall);
                        listenPara.SpacingAfter = 4f;
                        document.Add(listenPara);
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

        private static BaseColor GetPdfDecisionBg(string decision)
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

        private static BaseColor GetPdfStatusBg(string status, bool quoteVerified)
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
