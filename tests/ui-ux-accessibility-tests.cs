using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using CV_Analyser.Backend.AI;
using CV_Analyser.Backend.Core;
using CV_Analyser.Frontend.Atoms;
using CV_Analyser.Frontend.Pages;

namespace CV_Analyser.Tests
{
    public static class UiUxAccessibilityTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private static void Check(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception("UiUxAccessibilityTests failed: " + message);
            }
        }

        private static T GetFieldValue<T>(object instance, string fieldName)
        {
            FieldInfo field = instance.GetType().GetField(fieldName, PrivateInstance);
            Check(field != null, "Expected private field '" + fieldName + "' on " + instance.GetType().Name + ".");
            return (T)field.GetValue(instance);
        }

        private static void SetFieldValue(object instance, string fieldName, object value)
        {
            FieldInfo field = instance.GetType().GetField(fieldName, PrivateInstance);
            Check(field != null, "Expected private field '" + fieldName + "' on " + instance.GetType().Name + ".");
            field.SetValue(instance, value);
        }

        private static void InvokePrivateMethod(object instance, string methodName, params object[] args)
        {
            MethodInfo method = instance.GetType().GetMethod(methodName, PrivateInstance);
            Check(method != null, "Expected private method '" + methodName + "' on " + instance.GetType().Name + ".");
            method.Invoke(instance, args);
        }

        private static void AssertTabOrder(Control[] orderedControls, string formLabel)
        {
            for (int i = 1; i < orderedControls.Length; i++)
            {
                Check(orderedControls[i - 1].TabIndex < orderedControls[i].TabIndex,
                    formLabel + ": expected " + orderedControls[i - 1].Name + " (TabIndex=" + orderedControls[i - 1].TabIndex
                    + ") < " + orderedControls[i].Name + " (TabIndex=" + orderedControls[i].TabIndex + ").");
            }
        }

        private static void TestThemeAndVectorIconsAndPasswordToggle()
        {
            string previousMode = C_Theme.CurrentThemeMode;
            try
            {
                C_Theme.SetThemeMode("Light");
                Check(!C_Theme.IsDark && C_Theme.CurrentThemeMode == "Light",
                    "C_Theme must switch to Light mode.");
                Color lightBg = C_Theme.CanvasBg;
                Color lightText = C_Theme.TextPrimary;

                C_Theme.SetThemeMode("Dark");
                Check(C_Theme.IsDark && C_Theme.CurrentThemeMode == "Dark",
                    "C_Theme must switch to Dark mode.");
                Check(C_Theme.CanvasBg.ToArgb() != lightBg.ToArgb(),
                    "Dark mode CanvasBg must differ from Light mode CanvasBg.");
                Check(C_Theme.TextPrimary.ToArgb() != lightText.ToArgb(),
                    "Dark mode TextPrimary must differ from Light mode TextPrimary.");

                C_Theme.SetThemeMode("Light");

                Array iconKinds = Enum.GetValues(typeof(VectorIconKind));
                Check(iconKinds.Length >= 10, "VectorIconKind enum must define vector icons.");
                foreach (VectorIconKind kind in iconKinds)
                {
                    using (Bitmap bmp = C_Vector_Icons.Render(kind, 24, C_Theme.AccentPrimary))
                    {
                        Check(bmp != null && bmp.Width == 24 && bmp.Height == 24,
                            "Rendered vector icon '" + kind + "' must have 24x24 dimensions.");

                        bool hasVisiblePixel = false;
                        for (int y = 0; y < bmp.Height && !hasVisiblePixel; y++)
                        {
                            for (int x = 0; x < bmp.Width; x++)
                            {
                                if (bmp.GetPixel(x, y).A > 0)
                                {
                                    hasVisiblePixel = true;
                                    break;
                                }
                            }
                        }
                        Check(hasVisiblePixel, "Rendered vector icon '" + kind + "' must not be blank.");
                    }
                }

                using (var textBox = new TextBox())
                using (var pictureBox = new PictureBox())
                {
                    textBox.PasswordChar = '*';
                    pictureBox.Size = new Size(24, 24);

                    bool activeAfterShow = C_Ui_Helper.F_Toggle_Password_Visibility(textBox, pictureBox, false);
                    Check(activeAfterShow && textBox.PasswordChar == '\0' && pictureBox.Image != null,
                        "F_Toggle_Password_Visibility(false) must reveal password and render open eye icon.");

                    bool activeAfterHide = C_Ui_Helper.F_Toggle_Password_Visibility(textBox, pictureBox, true);
                    Check(!activeAfterHide && textBox.PasswordChar == '*' && pictureBox.Image != null,
                        "F_Toggle_Password_Visibility(true) must mask password and render closed eye icon.");

                    if (pictureBox.Image != null)
                    {
                        pictureBox.Image.Dispose();
                        pictureBox.Image = null;
                    }
                }
            }
            finally
            {
                C_Theme.SetThemeMode(previousMode);
            }
        }

        internal static void SaveAndVerifyBitmapScreenshot(Form form, string filePath, string label)
        {
            form.PerformLayout();
            Application.DoEvents();

            int width = Math.Max(1, form.Width);
            int height = Math.Max(1, form.Height);
            using (var bmp = new Bitmap(width, height))
            {
                form.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, width, height));
                bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                Check(File.Exists(filePath), label + " screenshot file must exist.");
                var info = new FileInfo(filePath);
                Check(info.Length > 1024, label + " screenshot PNG must not be empty.");

                // Sample pixels across the bitmap to confirm rendered non-uniform content
                HashSet<int> sampledColors = new HashSet<int>();
                int stepX = Math.Max(1, width / 20);
                int stepY = Math.Max(1, height / 20);
                for (int y = 0; y < height; y += stepY)
                {
                    for (int x = 0; x < width; x += stepX)
                    {
                        sampledColors.Add(bmp.GetPixel(x, y).ToArgb());
                        if (sampledColors.Count >= 4)
                        {
                            return;
                        }
                    }
                }
                Check(sampledColors.Count >= 2, label + " screenshot must contain visible UI elements.");
            }
        }

        private static void TestFormsAccessibilityWorkflowAndScreenshots(string tempDir, string screenshotsDir)
        {
            Check(Thread.CurrentThread.GetApartmentState() == ApartmentState.STA,
                "UI tests must run on an [STAThread].");

            bool captureScreenshots = !string.IsNullOrWhiteSpace(screenshotsDir);
            if (captureScreenshots)
            {
                Directory.CreateDirectory(screenshotsDir);
            }

            // Settings dialog
            using (var settingsDialog = new C_Settings_Dialog(new C_App_Settings()))
            {
                CheckBox ocrCheckBox = GetFieldValue<CheckBox>(settingsDialog, "checkBox_Ocr_Fallback");
                Check(ocrCheckBox.Checked == false,
                    "C_Settings_Dialog OCR fallback checkbox must default to Checked == false.");

                AssertTabOrder(new Control[]
                {
                    GetFieldValue<ComboBox>(settingsDialog, "comboBox_Theme"),
                    GetFieldValue<ComboBox>(settingsDialog, "comboBox_Language"),
                    GetFieldValue<NumericUpDown>(settingsDialog, "numericUpDown_Default_Limit"),
                    GetFieldValue<CheckBox>(settingsDialog, "checkBox_Highlight_Diff"),
                    ocrCheckBox,
                    GetFieldValue<TextBox>(settingsDialog, "textBox_Session_Api_Key"),
                    GetFieldValue<Button>(settingsDialog, "button_Save"),
                    GetFieldValue<Button>(settingsDialog, "button_Cancel")
                }, "C_Settings_Dialog");

                if (captureScreenshots)
                {
                    settingsDialog.StartPosition = FormStartPosition.Manual;
                    settingsDialog.Location = new Point(-32000, -32000);
                    settingsDialog.Show();
                    SaveAndVerifyBitmapScreenshot(settingsDialog, Path.Combine(screenshotsDir, "settings-dialog.png"), "settings-dialog");
                    settingsDialog.Close();
                }
            }

            // Main analyser: keyboard order, PDF ranking, live filters and matrix.
            string resumeDir = Path.Combine(tempDir, "ui_resumes");
            Directory.CreateDirectory(resumeDir);
            PdfFixture.Write(Path.Combine(resumeDir, "alice-senior.pdf"),
                "Alice Senior\nSenior C# and .NET architect with SQL Server optimization.");
            PdfFixture.Write(Path.Combine(resumeDir, "bob-mid.pdf"),
                "Bob Mid\nBackend C# and SQL developer.");
            PdfFixture.Write(Path.Combine(resumeDir, "carol-junior.pdf"),
                "Carol Junior\nJunior C# trainee.");

            using (var analyser = new C_Analyser())
            {
                AssertTabOrder(new Control[]
                {
                    GetFieldValue<Button>(analyser, "button_Menu_File"),
                    GetFieldValue<Button>(analyser, "button_Menu_Help"),
                    GetFieldValue<Button>(analyser, "button_Top_Open"),
                    GetFieldValue<Button>(analyser, "button_Top_Rank"),
                    GetFieldValue<Button>(analyser, "button_Top_Ai_Audit"),
                    GetFieldValue<Button>(analyser, "button_Top_Compare"),
                    GetFieldValue<Button>(analyser, "button_Top_Settings"),
                    GetFieldValue<ComboBox>(analyser, "comboBox_Toolbar_Theme")
                }, "Analyser toolbar");

                AssertTabOrder(new Control[]
                {
                    GetFieldValue<TextBox>(analyser, "textBox_Keyword"),
                    GetFieldValue<Button>(analyser, "button_Add_Keyword"),
                    GetFieldValue<ListBox>(analyser, "listBox_Keywords"),
                    GetFieldValue<Button>(analyser, "button_Delete"),
                    GetFieldValue<Button>(analyser, "button_Clear_Keywords"),
                    GetFieldValue<Button>(analyser, "button_Sort")
                }, "Criteria step");

                analyser.StartPosition = FormStartPosition.Manual;
                analyser.Location = new Point(-32000, -32000);
                analyser.Show();
                Application.DoEvents();

                MethodInfo openMethod = typeof(C_Analyser).GetMethod("F_Open_Resume_Folder", PrivateInstance);
                bool opened = (bool)openMethod.Invoke(analyser, new object[] { resumeDir });
                Check(opened, "C_Analyser must open the temporary PDF resume folder.");

                TextBox keywordBox = GetFieldValue<TextBox>(analyser, "textBox_Keyword");
                ListBox keywordsList = GetFieldValue<ListBox>(analyser, "listBox_Keywords");
                keywordBox.Text = "C#, .NET, SQL, c#";
                InvokePrivateMethod(analyser, "F_Keywords_Add", new object[] { null, EventArgs.Empty });
                Check(keywordsList.Items.Count == 3,
                    "Comma-separated input 'C#, .NET, SQL, c#' must add 3 unique criteria (got " + keywordsList.Items.Count + ").");

                InvokePrivateMethod(analyser, "F_Button_Sort_Click", new object[] { null, EventArgs.Empty });

                DataGridView grid = GetFieldValue<DataGridView>(analyser, "dataGridView_Resumes");
                DataTable initialTable = grid.DataSource as DataTable;
                Check(initialTable != null && initialTable.Rows.Count == 3,
                    "Ranked DataGridView.DataSource must be a DataTable with 3 rows.");

                // Live filter must preserve DataTable binding
                TextBox filterBox = GetFieldValue<TextBox>(analyser, "textBox_Filter_Candidates");
                filterBox.Text = "alice";
                Application.DoEvents();
                DataTable filteredTable = grid.DataSource as DataTable;
                Check(filteredTable != null && filteredTable.Rows.Count == 1,
                    "Live filter 'alice' must preserve DataTable DataSource with 1 matching row.");

                filterBox.Text = string.Empty;
                Application.DoEvents();
                DataTable restoredTable = grid.DataSource as DataTable;
                Check(restoredTable != null && restoredTable.Rows.Count == 3,
                    "Clearing live filter must preserve DataTable DataSource with 3 rows.");

                if (captureScreenshots)
                {
                    SaveAndVerifyBitmapScreenshot(analyser, Path.Combine(screenshotsDir, "analyser-light.png"), "analyser-light");

                    // Populate Comparison Matrix tab for analyser-matrix.png
                    using (var offlineClient = new C_Gemini_Client(null, string.Empty, "gemini-3.8-flash"))
                    {
                        var agent = new C_Recruiter_Agent(offlineClient);
                        CandidateComparisonMatrix matrix = C_Candidate_Comparison.EvaluateBatchAsync(
                            agent,
                            resumeDir,
                            new[] { "alice-senior.pdf", "bob-mid.pdf", "carol-junior.pdf" },
                            string.Empty,
                            new[] { "C#", ".NET", "SQL" },
                            false).GetAwaiter().GetResult();

                        SetFieldValue(analyser, "_lastMatrix", matrix);
                        InvokePrivateMethod(analyser, "F_Populate_Matrix_Grid");
                        InvokePrivateMethod(analyser, "F_Apply_Matrix_Cell_Styles");

                        TabControl tabs = GetFieldValue<TabControl>(analyser, "tabControl_Steps");
                        TabPage matrixTab = GetFieldValue<TabPage>(analyser, "step_Comparison");
                        tabs.SelectedTab = matrixTab;

                        DataGridView matrixGrid = GetFieldValue<DataGridView>(analyser, "dataGridView_Matrix");
                        if (matrixGrid.Rows.Count > 0 && matrixGrid.Columns.Count > 2)
                        {
                            matrixGrid.CurrentCell = matrixGrid.Rows[0].Cells[2];
                            InvokePrivateMethod(analyser, "F_Inspect_Matrix_Cell", new object[] { 0, 2 });
                        }

                        SaveAndVerifyBitmapScreenshot(analyser, Path.Combine(screenshotsDir, "analyser-matrix.png"), "analyser-matrix");
                    }
                }

                analyser.Close();
            }

            TestTurkishInterface(resumeDir, screenshotsDir);
        }

        private static void TestTurkishInterface(string resumeDir, string screenshotsDir)
        {
            C_App_Settings settings = C_App_Settings.Load();
            using (var dialog = new C_Settings_Dialog(settings))
            {
                var language = GetFieldValue<ComboBox>(dialog, "comboBox_Language");
                Check(language.SelectedIndex == 0 && language.Text == "English",
                    "The settings dialog must initially show the English selection.");
                language.SelectedIndex = 1;
                InvokePrivateMethod(dialog, "OnSaveClick", null, EventArgs.Empty);
            }
            Check(C_App_Settings.Load().LanguageCode == "tr", "Turkish must survive a settings reload.");
            using (var dialog = new C_Settings_Dialog(settings))
            {
                var language = GetFieldValue<ComboBox>(dialog, "comboBox_Language");
                Check(language.SelectedIndex == 1 && language.Text == "Türkçe",
                    "The settings dialog must display its saved Turkish selection.");
            }
            using (var analyser = new C_Analyser())
            {
                Check(GetFieldValue<Button>(analyser, "button_Menu_File").Text.StartsWith("Dosya", StringComparison.Ordinal),
                    "The Turkish file menu must show Dosya.");
                Check(GetFieldValue<TabPage>(analyser, "step_Comparison").Text.Contains("Karşılaştırma", StringComparison.Ordinal),
                    "The Turkish matrix tab must show Karşılaştırma.");
                analyser.StartPosition = FormStartPosition.Manual;
                analyser.Location = new Point(-32000, -32000);
                analyser.Show();
                MethodInfo open = typeof(C_Analyser).GetMethod("F_Open_Resume_Folder", PrivateInstance);
                Check((bool)open.Invoke(analyser, new object[] { resumeDir }), "The Turkish form must open the PDF folder.");
                GetFieldValue<TextBox>(analyser, "textBox_Keyword").Text = "C#, .NET, SQL";
                InvokePrivateMethod(analyser, "F_Keywords_Add", null, EventArgs.Empty);
                InvokePrivateMethod(analyser, "F_Button_Sort_Click", null, EventArgs.Empty);
                Check(GetFieldValue<Label>(analyser, "label_CV1_Score").Text.StartsWith("Puan:", StringComparison.Ordinal),
                    "The Turkish results must show localized score text.");
                if (!string.IsNullOrWhiteSpace(screenshotsDir))
                    SaveAndVerifyBitmapScreenshot(analyser, Path.Combine(screenshotsDir, "analyser-tr-ranked.png"),
                        "analyser-tr-ranked");
                analyser.Close();
            }
        }

        public static void RunAll(string screenshotsDir = null)
        {
            string previousSettingsPath = C_App_Settings.CustomSettingsPath;
            string previousTheme = C_Theme.CurrentThemeMode;
            string tempDir = Path.Combine(Path.GetTempPath(), "cv_ui_test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                C_App_Settings.CustomSettingsPath = Path.Combine(tempDir, "ui_settings.json");
                C_Theme.SetThemeMode("Light");

                TestThemeAndVectorIconsAndPasswordToggle();
                TestFormsAccessibilityWorkflowAndScreenshots(tempDir, screenshotsDir);
            }
            finally
            {
                C_Theme.SetThemeMode(previousTheme);
                C_App_Settings.CustomSettingsPath = previousSettingsPath;
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            Console.WriteLine("UI/UX, theme, vector icon, accessibility, and screenshot tests passed.");
        }
    }
}
