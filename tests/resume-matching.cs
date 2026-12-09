using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using CV_Analyser.Backend.Core;
using CV_Analyser.Backend.Resume;
using CV_Analyser.Backend.AI;
using CV_Analyser.Tests;
using CV_Analyser.Frontend.Pages;

internal static class ResumeMatchingTest
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void CheckWindowsForm(string folder, string screenshotsDir)
    {
        var type = typeof(C_Analyser);
        const BindingFlags privateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        using (var form = new C_Analyser())
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new System.Drawing.Point(-32000, -32000);
            form.Show();
            Check((bool)type.GetMethod("F_Open_Resume_Folder", privateInstance)
                .Invoke(form, new object[] { folder }), "The WinForms analyser must load the PDF folder.");
            var steps = (TabControl)type.GetField("tabControl_Steps", privateInstance).GetValue(form);
            Check(steps.SelectedTab == (TabPage)type.GetField("step_Cvs", privateInstance).GetValue(form),
                "Importing PDFs must keep the CV step visible.");
            Capture(form, screenshotsDir, "workflow-01-import");
            var next = (Button)form.Controls.Find("button_Next_Criteria", true).Single();
            next.PerformClick();
            Check(steps.SelectedTab == (TabPage)type.GetField("step_Criteria", privateInstance).GetValue(form),
                "The Next button must open criteria.");
            var keyword = (TextBox)type.GetField("textBox_Keyword", privateInstance).GetValue(form);
            var criteria = new[] { "data science", "engineering", "veri analizi", "mühendisliği" };
            foreach (string criterion in criteria)
            {
                keyword.Text = criterion;
                type.GetMethod("F_Keywords_Add", privateInstance).Invoke(form, new object[] { null, EventArgs.Empty });
            }
            Capture(form, screenshotsDir, "workflow-02-criteria");
            type.GetMethod("F_Button_Sort_Click", privateInstance).Invoke(form, new object[] { null, EventArgs.Empty });
            Check(steps.SelectedTab == (TabPage)type.GetField("step_Results", privateInstance).GetValue(form),
                "Ranking must open the results step.");
            var grid = (DataGridView)type.GetField("dataGridView_Resumes", privateInstance).GetValue(form);
            var result = (System.Data.DataTable)grid.DataSource;
            Check(result.Rows.Count == 2 && result.Rows.Cast<System.Data.DataRow>().All(row => (int)row["Score"] == 50),
                "Both real WinForms grid results must display two of four criteria, worth 50% each.");
            Capture(form, screenshotsDir, "workflow-03-results");
            var theme = (ComboBox)type.GetField("comboBox_Toolbar_Theme", privateInstance).GetValue(form);
            theme.SelectedIndex = 2;
            Check(C_App_Settings.Load().ThemeMode == "Dark" && CV_Analyser.Frontend.Atoms.C_Theme.IsDark,
                "The toolbar Dark option must update and persist the active theme.");
            Capture(form, screenshotsDir, "workflow-03-results-dark");
            theme.SelectedIndex = 0;
            Check(C_App_Settings.Load().ThemeMode == "System", "The toolbar System option must persist.");
            theme.SelectedIndex = 1;
            var count = (NumericUpDown)type.GetField("numericUpDown_Compare_Count", privateInstance).GetValue(form);
            count.Value = 2;
            var compare = (Button)type.GetField("button_Top_Compare", privateInstance).GetValue(form);
            compare.PerformClick();
            Check(steps.SelectedTab == (TabPage)type.GetField("step_Comparison", privateInstance).GetValue(form),
                "The comparison action must open the comparison step.");
            var matrixField = type.GetField("_lastMatrix", privateInstance);
            var build = (Button)type.GetField("button_Build_Matrix", privateInstance).GetValue(form);
            var progress = (ProgressBar)type.GetField("progressBar_Main", privateInstance).GetValue(form);
            var progressLabel = (Label)type.GetField("label_Matrix_Progress", privateInstance).GetValue(form);
            var uiText = (CV_Analyser.Frontend.Atoms.C_Ui_Text)type.GetField("_uiText", privateInstance).GetValue(form);
            string completed = uiText.Get("Completed (");
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while ((!build.Enabled || !progressLabel.Text.StartsWith(completed, StringComparison.Ordinal))
                && timeout.Elapsed < TimeSpan.FromSeconds(30))
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            var matrix = (CandidateComparisonMatrix)matrixField.GetValue(form);
            Check(matrix != null && matrix.Candidates.Count == 2 && matrix.Rows.Count == 4,
                "The comparison matrix must display the two synthetic candidates and their four criteria.");
            Application.DoEvents();
            Check(progress.Value == 0 && progressLabel.Text.StartsWith(completed, StringComparison.Ordinal),
                "Queued progress updates must not overwrite the completed comparison state. "
                + "Progress: " + progress.Value + "; status: " + progressLabel.Text);
            Capture(form, screenshotsDir, "workflow-04-comparison");
            if (!string.IsNullOrWhiteSpace(screenshotsDir))
            {
                theme.SelectedIndex = 2;
                Capture(form, screenshotsDir, "workflow-04-comparison-dark");
                theme.SelectedIndex = 1;
            }
            form.Close();
        }
    }

    private static void Capture(Form form, string screenshotsDir, string name)
    {
        if (string.IsNullOrWhiteSpace(screenshotsDir)) return;
        Directory.CreateDirectory(screenshotsDir);
        const BindingFlags privateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        var source = (Label)form.GetType().GetField("label_Folder_Path", privateInstance).GetValue(form);
        string original = source.Text;
        source.Text = "Synthetic CVs";
        var status = (Label)form.GetType().GetField("label_Status_Message", privateInstance).GetValue(form);
        string originalStatus = status.Text;
        if (originalStatus.EndsWith(original, StringComparison.Ordinal))
            status.Text = originalStatus.Substring(0, originalStatus.Length - original.Length) + "Synthetic CVs";
        try
        {
            UiUxAccessibilityTests.SaveAndVerifyBitmapScreenshot(form, Path.Combine(screenshotsDir, name + ".png"), name);
        }
        finally
        {
            source.Text = original;
            status.Text = originalStatus;
        }
    }

    public static void Run(string screenshotsDir)
    {
        string[] evidence;
        var criteria = new[] { "C#", "C++", ".NET", "data science", "SQL", "c#" };
        Check(C_Resume.F_Analyze("C# C# C++ Data\nScience MySQL", criteria, out evidence) == 60,
            "Three distinct matches from five criteria must give 60 percent.");
        Check(evidence.OrderBy(x => x).SequenceEqual(new[] { "C#", "C++", "data science" }.OrderBy(x => x)),
            "Evidence must retain the original criterion and full phrase.");
        Check(C_Resume.F_Analyze(".NET, İSTANBUL mühendisliği", new[] { ".NET", "istanbul mühendisliği" }, out evidence) == 100,
            "Technology names and Turkish text must match.");
        Check(C_Resume.F_Analyze("C++ NoSQL neuroscience", new[] { "C", "SQL", "science" }, out evidence) == 0,
            "Substring matches must not count.");
        Check(C_Resume.F_Analyze("C#", new[] { "", " " }, out evidence) == 0 && evidence.Length == 0,
            "Empty criteria must yield no evidence.");
        Check(C_Resume.F_Analyze("front-\nend platform\nengi-\nneering", new[] { "front end", "engineering" }, out evidence) == 100,
            "Both a real hyphen and a wrapped word must remain searchable.");

        string cwd = Environment.CurrentDirectory;
        string originalSettings = C_App_Settings.CustomSettingsPath;
        string previousApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            Environment.CurrentDirectory = temp;
            C_App_Settings.CustomSettingsPath = Path.Combine(temp, "settings.json");
            new C_App_Settings { ThemeMode = "Light" }.Save();
            Environment.SetEnvironmentVariable("GEMINI_API_KEY", null);
            PdfFixture.Write(Path.Combine(temp, "valid.pdf"), "C# C++ Data Science");
            PdfFixture.Write(Path.Combine(temp, "no-text.pdf"), null);
            File.WriteAllText(Path.Combine(temp, "broken.pdf"), "This is not a PDF");
            var files = new System.Collections.Generic.List<string> { "valid.pdf", "no-text.pdf", "broken.pdf" };
            var result = C_Resume.F_Get_Result(temp, files, criteria);
            Check(result.HasCriteria && result.FilesWithoutText.SequenceEqual(new[] { "no-text.pdf" })
                && result.UnreadableFiles.SequenceEqual(new[] { "broken.pdf" }), "PDF error states should be distinct.");
            Check(C_Query_Resume.F_Select_Resumes(5).Rows.Count == 1
                && (int)C_Query_Resume.F_Select_Resumes(5).Rows[0]["Score"] == 60, "Store only the valid PDF with score 60.");
            Check(result.MissingCriteria.OrderBy(x => x).SequenceEqual(new[] { ".NET", "SQL" }.OrderBy(x => x)),
                "Missing criteria must retain each full criterion.");
            Check(!C_Resume.F_Get_Result(temp, files, new string[0]).HasCriteria
                && C_Query_Resume.F_Select_Resume_Count() == 1, "Empty criteria should preserve the previous batch.");

            string columns = Directory.CreateDirectory(Path.Combine(temp, "Synthetic CVs")).FullName;
            PdfFixture.WriteColumns(Path.Combine(columns, "en.pdf"),
                new[] { "data", "science and engi-", "neering engineering" },
                new[] { "analytics", "platform design", "distributed systems" }, secondColumnOffset: 6);
            PdfFixture.WriteColumns(Path.Combine(columns, "tr.pdf"),
                new[] { "veri", "analizi ve mühen-", "disliği mühendisliği" },
                new[] { "görselleştirme", "dağıtık sistemler", "iletişim" }, secondColumnOffset: -6);
            var columnCriteria = new[] { "data science", "engineering", "veri analizi", "mühendisliği",
                "data analytics", "veri görselleştirme", "ENGINEERING" };
            var columnFiles = new System.Collections.Generic.List<string> { "en.pdf", "tr.pdf" };
            var columnBatch = C_Resume.F_Get_Result(columns, columnFiles, columnCriteria);
            var scores = C_Query_Resume.F_Select_Resumes(5).Rows.Cast<System.Data.DataRow>().ToArray();
            Check(scores.Length == 2 && scores.All(row => (int)row["Score"] == 33),
                "Each bilingual fixture must match two of six unique criteria exactly once.");
            Check(columnBatch.MissingCriteria.SequenceEqual(new[] { "data analytics", "veri görselleştirme" }),
                "A phrase must not join text across independent columns.");
            CheckWindowsForm(columns, screenshotsDir);
        }
        finally
        {
            Environment.CurrentDirectory = cwd;
            C_App_Settings.CustomSettingsPath = originalSettings;
            Environment.SetEnvironmentVariable("GEMINI_API_KEY", previousApiKey);
            Directory.Delete(temp, true);
        }
        Console.WriteLine("CV matching and synthetic PDF checks passed.");
    }
}
