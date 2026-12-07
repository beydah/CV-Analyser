using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using CV_Analyser.Backend.Resume;
using iTextSharp.text;
using iTextSharp.text.pdf;

internal static class ResumeMatchingTest
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void WritePdf(string path, string content)
    {
        using (var document = new Document())
        {
            var writer = PdfWriter.GetInstance(document, File.Create(path));
            document.Open();
            if (content != null) document.Add(new Paragraph(content));
            else
            {
                writer.DirectContent.Rectangle(20, 20, 80, 80);
                writer.DirectContent.Stroke();
            }
        }
    }

    private static void WriteColumns(string path, string[] left, string[] right)
    {
        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
        var font = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        using (var document = new Document())
        {
            var writer = PdfWriter.GetInstance(document, File.Create(path));
            document.Open();
            var canvas = writer.DirectContent;
            canvas.BeginText();
            canvas.SetFontAndSize(font, 12);
            for (int row = 0; row < left.Length; row++)
            {
                canvas.SetTextMatrix(50, 740 - 16 * row);
                canvas.ShowText(left[row]);
                canvas.SetTextMatrix(325, 740 - 16 * row);
                canvas.ShowText(right[row]);
            }
            canvas.EndText();
        }
    }

    private static void CheckWindowsForm(string appPath, string folder)
    {
        var type = Assembly.LoadFrom(appPath).GetType("CV_Analyser.Frontend.Pages.C_Analyser", true);
        const BindingFlags privateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        using (var form = (Form)Activator.CreateInstance(type))
        {
            form.Show();
            Check((bool)type.GetMethod("F_Open_Resume_Folder", privateInstance)
                .Invoke(form, new object[] { folder }), "The WinForms analyser must load the PDF folder.");
            var keyword = (TextBox)type.GetField("textBox_Keyword", privateInstance).GetValue(form);
            foreach (string criterion in new[] { "data science", "engineering", "veri analizi", "mühendisliği" })
            {
                keyword.Text = criterion;
                type.GetMethod("F_Keywords_Add", privateInstance).Invoke(form, new object[] { null, EventArgs.Empty });
            }
            type.GetMethod("F_Button_Sort_Click", privateInstance).Invoke(form, new object[] { null, EventArgs.Empty });
            var grid = (DataGridView)type.GetField("dataGridView_Resumes", privateInstance).GetValue(form);
            var result = (System.Data.DataTable)grid.DataSource;
            Check(result.Rows.Count == 2 && result.Rows.Cast<System.Data.DataRow>().All(row => (int)row["Score"] == 50),
                "Both real WinForms grid results must display two of four criteria, worth 50% each.");
            form.Close();
        }
    }

    [STAThread]
    public static void Main(string[] args)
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
        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            Environment.CurrentDirectory = temp;
            WritePdf(Path.Combine(temp, "valid.pdf"), "C# C++ Data Science");
            WritePdf(Path.Combine(temp, "no-text.pdf"), null);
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

            string columns = Directory.CreateDirectory(Path.Combine(temp, "columns")).FullName;
            WriteColumns(Path.Combine(columns, "en.pdf"),
                new[] { "data", "science and engi-", "neering engineering" },
                new[] { "analytics", "platform design", "distributed systems" });
            WriteColumns(Path.Combine(columns, "tr.pdf"),
                new[] { "veri", "analizi ve mühen-", "disliği mühendisliği" },
                new[] { "görselleştirme", "dağıtık sistemler", "iletişim" });
            var columnCriteria = new[] { "data science", "engineering", "veri analizi", "mühendisliği",
                "data analytics", "veri görselleştirme", "ENGINEERING" };
            var columnFiles = new System.Collections.Generic.List<string> { "en.pdf", "tr.pdf" };
            var columnBatch = C_Resume.F_Get_Result(columns, columnFiles, columnCriteria);
            var scores = C_Query_Resume.F_Select_Resumes(5).Rows.Cast<System.Data.DataRow>().ToArray();
            Check(scores.Length == 2 && scores.All(row => (int)row["Score"] == 33),
                "Each bilingual fixture must match two of six unique criteria exactly once.");
            Check(columnBatch.MissingCriteria.SequenceEqual(new[] { "data analytics", "veri görselleştirme" }),
                "A phrase must not join text across independent columns.");
            if (args.Length > 0) CheckWindowsForm(args[0], columns);
        }
        finally
        {
            Environment.CurrentDirectory = cwd;
            Directory.Delete(temp, true);
        }
        Console.WriteLine("CV matching and synthetic PDF checks passed.");
    }
}
