#region HEADER
// File: analyser.cs
// Project: CV_Analyser
// Description: Main application form for CV analysis, ranking, and agentic Gemini 3.8 evaluation
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CV_Analyser.Backend.AI;
using CV_Analyser.Backend.Core;
using CV_Analyser.Backend.Resume;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    // Main application form for loading, analyzing, and exporting CVs
    public partial class C_Analyser : Form
    {
        #region VARIABLES
        string Core_Path;
        List<string> Resume_Names = new List<string>();
        DataTable Data_Table;
        DataTable No_Keywords_Table;
        private readonly C_Recruiter_Agent _recruiterAgent = new C_Recruiter_Agent();
        private CandidateEvaluationReport _lastAgentReport;
        #endregion

        #region FUNCTIONS
        // Initializes the analyser form
        public C_Analyser()
        {
            InitializeComponent();
        }

        // Calculates the resume display limit from trackbar value
        private int F_Resume_Limit()
        {
            int limit = trackBar_CV_Rank.Value;
            if (limit < 1) { limit = 5; }
            else { limit *= 10; }
            return limit;
        }

        // Copies top-ranked CVs to a user-selected directory safely using C_Path_Guard
        private void F_Save_Result()
        {
            if (Data_Table == null || Data_Table.Rows.Count == 0 || string.IsNullOrWhiteSpace(Core_Path))
            {
                MessageBox.Show
                    ("No ranked CVs are available to save.", "Warning",
                     MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (folderBrowserDialog_Open.ShowDialog() == DialogResult.OK)
            {
                string save_path = folderBrowserDialog_Open.SelectedPath;
                string full_path;
                try
                {
                    full_path = C_Path_Guard.ResolveSafeDirectory(save_path, textBox_Folder_Name.Text.Trim());
                    Directory.CreateDirectory(full_path);
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Save_Result", ex);
                    MessageBox.Show
                        ("Could not create folder: " + ex.Message, "Warning",
                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string fullPrefix = Path.GetFullPath(full_path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;
                int limit = Data_Table.Rows.Count;
                int copiedCount = 0;

                for (int i = 0; i < limit; i++)
                {
                    string cv_name = Data_Table.Rows[i]["Name"] != null ? Data_Table.Rows[i]["Name"].ToString() : null;
                    if (string.IsNullOrWhiteSpace(cv_name))
                    {
                        continue;
                    }

                    try
                    {
                        string cv_path = C_Path_Guard.ResolveSafePdfFile(Core_Path, cv_name);
                        string safeFileName = Path.GetFileName(cv_path);
                        string new_cv_name = (i + 1).ToString() + "_" + safeFileName;
                        string target_path = Path.GetFullPath(System.IO.Path.Combine(full_path, new_cv_name));

                        if (!target_path.StartsWith(fullPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (!File.Exists(target_path))
                        {
                            File.Copy(cv_path, target_path);
                            copiedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        C_App.F_Log_Error("F_Save_Result.Copy", ex);
                    }
                }

                MessageBox.Show
                    ("CVs Saved Successfully (" + copiedCount + " file(s)).", "Successfully",
                     MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Safely resolves and opens a PDF resume inside Core_Path
        private void F_Open_Pdf_Safely(string p_cv_name)
        {
            if (string.IsNullOrWhiteSpace(Core_Path) || string.IsNullOrWhiteSpace(p_cv_name))
            {
                C_App.F_Show_Error("No valid resume file is selected.");
                return;
            }

            try
            {
                string safe_pdf_path = C_Path_Guard.ResolveSafePdfFile(Core_Path, p_cv_name);
                Process.Start(new ProcessStartInfo(safe_pdf_path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("F_Open_Pdf_Safely", ex);
                C_App.F_Show_Error("Could not open the PDF file safely: " + ex.Message);
            }
        }

        // Safely opens a ranked CV card by zero-based row index
        private void F_Open_Ranked_Cv(int p_rank_index)
        {
            if (Data_Table == null || p_rank_index < 0 || p_rank_index >= Data_Table.Rows.Count)
            {
                C_App.F_Show_Error("Selected resume rank is out of range.");
                return;
            }

            object nameValue = Data_Table.Rows[p_rank_index]["Name"];
            string cv_name = nameValue != null ? nameValue.ToString() : null;
            F_Open_Pdf_Safely(cv_name);
        }

        // Updates the Agentic Evaluation mode indicator label
        private void F_Update_Agent_Mode_Label()
        {
            label_Agent_Mode.Text = _recruiterAgent.IsOnlineMode
                ? "Mode: Gemini (" + _recruiterAgent.ActiveModel + ")"
                : "Mode: Offline Fallback (No GEMINI_API_KEY)";
        }

        // Resets all form elements to initial state
        private void F_Form_Clear(object p_sender, EventArgs p_e)
        {
            tableLayoutPanel_Left.Visible = false;
            tableLayoutPanel_Mid.Visible = false;
            tableLayoutPanel_Right.Visible = false;

            toolStripLabel_Message.Text = "Welcome to CV Analyser. Please open folder for start.";

            textBox_Keyword.Text = "";
            textBox_Folder_Name.Text = "";
            textBox_Job_Description.Text = "";
            richTextBox_Agent_Report.Text = "";
            _lastAgentReport = null;
            button_Agentic_Evaluate.Enabled = false;
            button_Export_Agent_Report.Enabled = false;
            F_Update_Agent_Mode_Label();

            radioButton_False.Checked = true;
            radioButton_True.Checked = false;

            listBox_Keywords.DataSource = null;
            listBox_Keywords.Items.Clear();

            listBox_Mismatched_Keywords.DataSource = null;
            listBox_Mismatched_Keywords.Items.Clear();

            listBox_Mathces_Keywords.DataSource = null;
            listBox_Mathces_Keywords.Items.Clear();

            dataGridView_Resumes.DataSource = null;
            dataGridView_Resumes.Rows.Clear();

            Data_Table = null;
            No_Keywords_Table = null;
            Resume_Names.Clear();
        }

        // Handles form load event
        private void F_Analyser_Load(object p_sender, EventArgs p_e)
        {
            F_Form_Clear(p_sender, p_e);
        }

        // Empty handler for form closing event
        private void F_Analyser_Form_Closing(object p_sender, FormClosingEventArgs p_e) { }

        // Exits the application
        private void F_Form_Exit(object p_sender, EventArgs p_e)
        {
            Application.Exit();
        }

        // Opens a folder dialog to select CV directory
        private void F_Tool_Strip_Menu_Item_Open_Click(object p_sender, EventArgs p_e)
        {
            if (folderBrowserDialog_Open.ShowDialog() == DialogResult.OK)
            {
                if (!F_Open_Resume_Folder(folderBrowserDialog_Open.SelectedPath))
                {
                    MessageBox.Show
                        ("No PDF file found in the selected folder.", "Warning",
                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool F_Open_Resume_Folder(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                return false;
            }

            var resumes = new DirectoryInfo(path).EnumerateFiles()
                .Where(file => file.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                .Select(file => file.Name).ToList();
            if (resumes.Count == 0) return false;

            Core_Path = Path.GetFullPath(path);
            Resume_Names = resumes;
            Data_Table = null;
            _lastAgentReport = null;
            dataGridView_Resumes.DataSource = null;
            richTextBox_Agent_Report.Text = "";
            button_Agentic_Evaluate.Enabled = false;
            button_Export_Agent_Report.Enabled = false;
            toolStripLabel_Message.Text = "Folder Path: " + Core_Path;
            tableLayoutPanel_Left.Visible = true;
            tableLayoutPanel_Mid.Visible = false;
            tableLayoutPanel_Right.Visible = false;
            return true;
        }

        // Saves analysis results to selected directory
        private void F_Tool_Strip_Menu_Item_Save_Click(object p_sender, EventArgs p_e)
        {
            if (tableLayoutPanel_Left.Visible &&
                tableLayoutPanel_Right.Visible &&
                Data_Table != null &&
                Data_Table.Rows.Count > 0 &&
                C_Path_Guard.IsSafeSubfolderName(textBox_Folder_Name.Text))
            {
                F_Save_Result();
            }
        }

        // Opens feedback form in browser
        private void F_Tool_Strip_Menu_Item_Feedback_Click(object p_sender, EventArgs p_e)
        {
            C_App.F_Browser_Start("https://forms.gle/g5EeNw6S2DhqqVAY9");
        }

        // Opens support page in browser
        private void F_Tool_Strip_Menu_Item_Support_Click(object p_sender, EventArgs p_e)
        {
            C_App.F_Browser_Start("https://github.com/beydah");
        }

        // Adds keyword to the keywords list
        private void F_Keywords_Add(object p_sender, EventArgs p_e)
        {
            if (!string.IsNullOrWhiteSpace(textBox_Keyword.Text))
            {
                listBox_Keywords.Items.Add(textBox_Keyword.Text.Trim());
                textBox_Keyword.Text = "";
                button_Delete.Enabled = true;
            }
        }

        // Adds keyword on Enter key press
        private void F_Text_Box_Keyword_Key_Up(object p_sender, KeyEventArgs p_e)
        {
            if (p_e.KeyCode == Keys.Enter) { F_Keywords_Add(p_sender, p_e); }
        }

        // Removes selected keyword from the list
        private void F_Button_Delete_Click(object p_sender, EventArgs p_e)
        {
            if (listBox_Keywords.SelectedItem != null)
            {
                listBox_Keywords.Items.Remove(listBox_Keywords.SelectedItem);
                if (listBox_Keywords.Items.Count == 0) { button_Delete.Enabled = false; }
            }
        }

        // Updates progress bar by step
        private void F_Progress_Step(int p_step)
        {
            toolStripProgressBar_Long_Process.Value = p_step * 10;
            if (p_step * 10 == 100) { toolStripProgressBar_Long_Process.Value = 0; }
        }

        private List<string> F_Criteria()
        {
            var criteria = listBox_Keywords.Items.Cast<string>().ToList();
            if (radioButton_True.Checked) criteria.Add("university");
            return criteria;
        }

        private void F_Change_Top_Cvs_Score()
        {
            var labels = new[] { label_CV1_Score, label_CV2_Score, label_CV3_Score };
            var buttons = new[] { button_CV1_Open, button_CV2_Open, button_CV3_Open };
            int rowCount = Data_Table == null ? 0 : Data_Table.Rows.Count;
            for (int i = 0; i < labels.Length; i++)
            {
                buttons[i].Enabled = i < rowCount;
                labels[i].Text = buttons[i].Enabled ? "Score: " + Data_Table.Rows[i]["Score"] + "%" : "Score: —";
            }
        }

        // Executes CV sorting and analysis pipeline
        private void F_Button_Sort_Click(object p_sender, EventArgs p_e)
        {
            F_Progress_Step(1);
            var batch = C_Resume.F_Get_Result(Core_Path, Resume_Names, F_Criteria());
            if (!batch.HasCriteria)
            {
                toolStripProgressBar_Long_Process.Value = 0;
                MessageBox.Show("Enter at least one searchable criterion.", "No criteria");
                return;
            }

            var warnings = new List<string>();
            if (batch.UnreadableFiles.Count > 0)
                warnings.Add("Unreadable PDF files:\n" + string.Join("\n", batch.UnreadableFiles));
            if (batch.FilesWithoutText.Count > 0)
                warnings.Add("PDF files without searchable text:\n" + string.Join("\n", batch.FilesWithoutText));
            if (warnings.Count > 0)
                MessageBox.Show(string.Join("\n\n", warnings), "Some PDFs were skipped");

            F_Progress_Step(2);
            int limit = F_Resume_Limit();
            Data_Table = C_Query_Resume.F_Select_Resumes(limit);

            F_Progress_Step(3);
            No_Keywords_Table = Data_Table.Copy();
            if (No_Keywords_Table.Columns.Contains("Keywords"))
            {
                No_Keywords_Table.Columns.Remove("Keywords");
            }

            F_Progress_Step(4);
            dataGridView_Resumes.DataSource = No_Keywords_Table;
            F_Change_Top_Cvs_Score();
            button_Agentic_Evaluate.Enabled = Data_Table != null && Data_Table.Rows.Count > 0;

            F_Progress_Step(5);
            int resume_num = C_Query_Resume.F_Select_Resume_Count();
            label_Checked_CVs_Num.Text = resume_num.ToString();

            F_Progress_Step(6);
            if (limit < resume_num) { label_Eliminated_CVs_Num.Text = (resume_num - limit).ToString(); }
            else { label_Eliminated_CVs_Num.Text = "0"; }

            F_Progress_Step(7);
            listBox_Mismatched_Keywords.DataSource = batch.MissingCriteria;
            label_Mismatched_Keywords_Num.Text = batch.MissingCriteria.Count.ToString();

            F_Progress_Step(8);
            tableLayoutPanel_Mid.Visible = true;
            tableLayoutPanel_Right.Visible = true;

            F_Progress_Step(9);
            F_Progress_Step(10);
        }

        // Opens the first ranked CV file
        private void F_Button_Cv1_Open_Click(object p_sender, EventArgs p_e)
        {
            F_Open_Ranked_Cv(0);
        }

        // Opens the second ranked CV file
        private void F_Button_Cv2_Open_Click(object p_sender, EventArgs p_e)
        {
            F_Open_Ranked_Cv(1);
        }

        // Opens the third ranked CV file
        private void F_Button_Cv3_Open_Click(object p_sender, EventArgs p_e)
        {
            F_Open_Ranked_Cv(2);
        }

        // Updates keyword details when a resume row is selected
        private void F_Data_Grid_View_Resumes_Selection_Changed(object p_sender, EventArgs p_e)
        {
            bool hasSelection = dataGridView_Resumes.SelectedRows.Count > 0
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Score"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Score"].Value != null;

            button_CV_Open.Enabled = hasSelection;
            button_Agentic_Evaluate.Enabled = hasSelection || (Data_Table != null && Data_Table.Rows.Count > 0);

            if (hasSelection)
            {
                string cv_name = dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
                int score;
                int.TryParse(dataGridView_Resumes.SelectedRows[0].Cells["Score"].Value.ToString(), out score);
                string[] keywords = C_Query_Resume.F_Select_Keywords(cv_name).Split('\n');

                label_CV_Score.Text = "Score: " + score + "%";
                label_CV_Name.Text = cv_name;
                listBox_Mathces_Keywords.DataSource = keywords.Where(x => !string.IsNullOrEmpty(x)).ToList();
                label_Matches_Num.Text = listBox_Mathces_Keywords.Items.Count.ToString();
            }
            else
            {
                label_CV_Name.Text = string.Empty;
                label_CV_Score.Text = "Score: —";
                listBox_Mathces_Keywords.DataSource = null;
                label_Matches_Num.Text = "0";
            }
        }

        // Opens the currently selected CV file
        private void F_Button_Cv_Open_Click(object p_sender, EventArgs p_e)
        {
            if (dataGridView_Resumes.SelectedRows.Count == 0
                || dataGridView_Resumes.SelectedRows[0].Cells["Name"] == null
                || dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value == null)
            {
                C_App.F_Show_Error("Please select a resume row first.");
                return;
            }

            string cv_name = dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
            F_Open_Pdf_Safely(cv_name);
        }

        // Strips invalid characters and path traversal segments from folder name input
        private void F_Text_Box_Folder_Name_Text_Changed(object p_sender, EventArgs p_e)
        {
            if (!string.IsNullOrEmpty(textBox_Folder_Name.Text))
            {
                string text = textBox_Folder_Name.Text;
                string wrong_chars = "\"*,<é!'^%&/()=?;>:£$½{[]}\\|@€₺¨~æß´`.#";
                char[] invalidFileChars = Path.GetInvalidFileNameChars();
                string sanitized = new string(text.Where(c => !wrong_chars.Contains(c) && !invalidFileChars.Contains(c)).ToArray());

                if (!string.Equals(sanitized, text, StringComparison.Ordinal))
                {
                    textBox_Folder_Name.Text = sanitized;
                    textBox_Folder_Name.SelectionStart = textBox_Folder_Name.Text.Length;
                }
            }

            button_Save.Enabled = C_Path_Guard.IsSafeSubfolderName(textBox_Folder_Name.Text);
        }

        // Triggers save result workflow
        private void F_Button_Save_Click(object p_sender, EventArgs p_e) { F_Save_Result(); }

        // Runs the 4-stage Agentic Gemini 3.8 Evaluation pipeline on the selected CV
        private async void F_Button_Agentic_Evaluate_Click(object p_sender, EventArgs p_e)
        {
            string cv_name = null;
            if (dataGridView_Resumes.SelectedRows.Count > 0
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value != null)
            {
                cv_name = dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
            }
            else if (Data_Table != null && Data_Table.Rows.Count > 0 && Data_Table.Rows[0]["Name"] != null)
            {
                cv_name = Data_Table.Rows[0]["Name"].ToString();
            }

            if (string.IsNullOrWhiteSpace(Core_Path) || string.IsNullOrWhiteSpace(cv_name))
            {
                C_App.F_Show_Error("Please rank and select a valid resume PDF first.");
                return;
            }

            button_Agentic_Evaluate.Enabled = false;
            button_Export_Agent_Report.Enabled = false;
            string previousStatus = toolStripLabel_Message.Text;
            toolStripLabel_Message.Text = "Running Agentic Evaluation on " + cv_name + "...";
            F_Progress_Step(3);

            try
            {
                string safe_pdf_path = C_Path_Guard.ResolveSafePdfFile(Core_Path, cv_name);
                string jobDescription = textBox_Job_Description.Text;
                List<string> criteria = F_Criteria();

                CandidateEvaluationReport report = await Task.Run(async () =>
                {
                    string rawText = C_Recruiter_Agent.ExtractTextFromPdf(safe_pdf_path);
                    return await _recruiterAgent.EvaluateCandidateAsync(cv_name, rawText, jobDescription, criteria).ConfigureAwait(false);
                });

                _lastAgentReport = report;
                label_Agent_Mode.Text = "Mode: " + report.EvaluationMode;
                richTextBox_Agent_Report.Text = report.ExportMarkdownReport();
                button_Export_Agent_Report.Enabled = true;
                toolStripLabel_Message.Text = "Agentic Evaluation completed (" + report.Score + "/100 - " + report.Decision + ").";
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("F_Button_Agentic_Evaluate_Click", ex);
                toolStripLabel_Message.Text = previousStatus;
                C_App.F_Show_Error("Agentic evaluation failed: " + ex.Message);
            }
            finally
            {
                toolStripProgressBar_Long_Process.Value = 0;
                button_Agentic_Evaluate.Enabled = Data_Table != null && Data_Table.Rows.Count > 0;
            }
        }

        // Exports the latest agentic evaluation report as Markdown or JSON
        private void F_Button_Export_Agent_Report_Click(object p_sender, EventArgs p_e)
        {
            if (_lastAgentReport == null)
            {
                C_App.F_Show_Error("Run an Agentic Evaluation first before exporting.");
                return;
            }

            string baseName = Path.GetFileNameWithoutExtension(_lastAgentReport.CandidateName ?? "candidate");
            string safeBaseName = string.IsNullOrWhiteSpace(baseName)
                ? "candidate"
                : new string(baseName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)).ToArray());
            if (string.IsNullOrWhiteSpace(safeBaseName))
            {
                safeBaseName = "candidate";
            }

            saveFileDialog_Agent_Report.FileName = safeBaseName + "_agent_report";
            if (saveFileDialog_Agent_Report.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string targetPath = saveFileDialog_Agent_Report.FileName;
                    bool isJson = string.Equals(Path.GetExtension(targetPath), ".json", StringComparison.OrdinalIgnoreCase);
                    string content = isJson ? _lastAgentReport.ExportJsonReport() : _lastAgentReport.ExportMarkdownReport();
                    File.WriteAllText(targetPath, content, new UTF8Encoding(false));
                    C_App.F_Show_Info("Evaluation report exported successfully.");
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Button_Export_Agent_Report_Click", ex);
                    C_App.F_Show_Error("Could not export report: " + ex.Message);
                }
            }
        }
        #endregion
    }
    #endregion
}
