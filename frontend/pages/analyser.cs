#region HEADER
// File: analyser.cs
// Project: CV_Analyser
// Description: Main application form for CV analysis, ranking, agentic Gemini 3.8 evaluation, and comparison matrix
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CV_Analyser.Backend.AI;
using CV_Analyser.Backend.Core;
using CV_Analyser.Backend.Resume;
using CV_Analyser.Frontend.Atoms;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    // Main application form for loading, analyzing, comparing, and exporting candidate CVs
    public partial class C_Analyser : Form
    {
        #region VARIABLES
        private string Core_Path;
        private List<string> Resume_Names = new List<string>();
        private DataTable Data_Table;
        private DataTable No_Keywords_Table;

        private readonly C_Recruiter_Agent _recruiterAgent = new C_Recruiter_Agent();
        private C_App_Settings _appSettings;
        private readonly C_Ui_Text _uiText;
        private CandidateEvaluationReport _lastAgentReport;
        private CandidateComparisonMatrix _lastMatrix;

        private CancellationTokenSource _agentCts;
        private CancellationTokenSource _matrixCts;

        private readonly List<string> _lastUnreadableFiles = new List<string>();
        private readonly List<string> _lastFilesWithoutText = new List<string>();
        private readonly List<string> _lastOcrFiles = new List<string>();

        private TabControl tabControl_Steps;
        private TabPage step_Cvs, step_Criteria, step_Results, step_Comparison;
        private ComboBox comboBox_Toolbar_Theme;
        private readonly System.Windows.Forms.Timer _stepAnimationTimer = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly Stopwatch _stepAnimationClock = new Stopwatch();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(uint action, uint parameter, out bool value, uint flags);
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
        private const int UseImmersiveDarkMode = 20;
        private bool _isDropHover;
        private bool _isUpdatingControlsFromSettings;
        #endregion

        #region CONSTRUCTORS
        // Initializes the analyser form, settings, presets, drag-and-drop, and Zinc theme
        public C_Analyser()
        {
            _appSettings = C_App_Settings.Load();
            _uiText = new C_Ui_Text(_appSettings.LanguageCode);
            C_Theme.SetThemeMode(_appSettings.ThemeMode);

            InitializeComponent();
            _uiText.ApplyControlText(this);
            _uiText.ApplyMenuText(contextMenuStrip_File.Items);
            _uiText.ApplyMenuText(contextMenuStrip_Help.Items);
            folderBrowserDialog_Open.Description = T(folderBrowserDialog_Open.Description);
            richTextBox_Matrix_Inspector.Text = T(richTextBox_Matrix_Inspector.Text);
            saveFileDialog_Agent_Report.Title = T(saveFileDialog_Agent_Report.Title);
            saveFileDialog_Matrix.Title = T(saveFileDialog_Matrix.Title);
            InitializeDynamicControls();
            InitializeWorkspaceSteps();
            ApplySettingsToControls();
            ApplyThemeAndIcons();
        }
        #endregion

        #region INITIALIZATION & THEME
        private string T(string text) => _uiText.Get(text);

        private void InitializeDynamicControls()
        {
            // Configure quick preset tags in the left rail
            string[] presets = new string[]
            {
                "C#", ".NET", "SQL", "Python", "React", "TypeScript", "Docker", "AWS", "Git", "Agile"
            };

            flowLayoutPanel_Presets.Controls.Clear();
            for (int i = 0; i < presets.Length; i++)
            {
                Button tagBtn = new Button();
                tagBtn.Text = "+ " + presets[i];
                tagBtn.Tag = "secondary";
                tagBtn.AutoSize = true;
                tagBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                tagBtn.MinimumSize = new Size(44, 24);
                tagBtn.Padding = new Padding(6, 1, 6, 1);
                tagBtn.Margin = new Padding(0, 0, 5, 5);
                tagBtn.Font = new Font("Segoe UI", 8.0F, FontStyle.Regular);
                tagBtn.Cursor = Cursors.Hand;
                tagBtn.TabStop = true;
                string presetValue = presets[i];
                tagBtn.Click += delegate(object s, EventArgs e)
                {
                    if (F_Add_Single_Keyword(presetValue))
                    {
                        toastBanner_Main.ShowToast(T("Added criterion: ") + presetValue, "info", 2200);
                    }
                    else
                    {
                        toastBanner_Main.ShowToast(T("Criterion already in list: ") + presetValue, "warning", 2200);
                    }
                };
                flowLayoutPanel_Presets.Controls.Add(tagBtn);
            }

            // Wire drag-and-drop across form, left rail, drop zone, and welcome card
            Control[] dropTargets = new Control[]
            {
                this,
                card_LeftRail,
                panel_DropZone,
                card_Welcome,
                panel_WelcomeInner
            };
            for (int i = 0; i < dropTargets.Length; i++)
            {
                dropTargets[i].AllowDrop = true;
                dropTargets[i].DragEnter += F_Workspace_DragEnter;
                dropTargets[i].DragLeave += F_Workspace_DragLeave;
                dropTargets[i].DragDrop += F_Workspace_DragDrop;
            }

            // Configure tooltips for shortcuts and policy hints
            toolTip_Main.SetToolTip(button_Top_Open, T("Open Resume Folder (Ctrl+O)"));
            toolTip_Main.SetToolTip(button_Top_Rank, T("Rank Candidates (F5)"));
            toolTip_Main.SetToolTip(button_Top_Ai_Audit, T("Run 4-Stage Agentic Audit (Ctrl+E)"));
            toolTip_Main.SetToolTip(button_Top_Compare, T("Build Comparison Matrix (Ctrl+M)"));
            toolTip_Main.SetToolTip(button_Top_Settings, T("Settings & Session API Key (Ctrl+,)"));
            toolTip_Main.SetToolTip(badge_Skipped_Files, T("Click to view skipped PDF details"));
            toolTip_Main.SetToolTip(textBox_Filter_Candidates, T("Filter ranked candidates by filename"));
            toolTip_Main.SetToolTip(textBox_Folder_Name, T("Safe subfolder name for shortlisted CV export"));

            CenterWelcomeCard();
        }

        // Keep the existing controls and their state while giving each workflow its own workspace.
        private void InitializeWorkspaceSteps()
        {
            tabControl_Steps = new TabControl { Name = "tabControl_Steps", Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed, SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(220, 44), AccessibleName = T("Workflow steps") };
            tabControl_Steps.DrawItem += F_TabControl_Workspace_DrawItem;
            _stepAnimationTimer.Tick += delegate {
                if (_stepAnimationClock.ElapsedMilliseconds >= 150) { _stepAnimationTimer.Stop(); _stepAnimationClock.Stop(); }
                tabControl_Steps.Invalidate();
            };
            tabControl_Steps.SelectedIndexChanged += delegate {
                bool clientAnimation;
                if (!SystemInformation.HighContrast && SystemInformation.UIEffectsEnabled &&
                    SystemParametersInfo(0x1042, 0, out clientAnimation, 0) && clientAnimation)
                { _stepAnimationClock.Restart(); _stepAnimationTimer.Start(); }
                else { _stepAnimationTimer.Stop(); _stepAnimationClock.Reset(); }
                tabControl_Steps.Invalidate();
            };
            step_Cvs = new TabPage(T("1  CVs")) { Name = "step_Cvs", Padding = new Padding(12) };
            step_Criteria = new TabPage(T("2  Criteria")) { Name = "step_Criteria", Padding = new Padding(12) };
            step_Results = new TabPage(T("3  Results")) { Name = "step_Results", Padding = new Padding(12) };
            step_Comparison = new TabPage(T("4  Comparison")) { Name = "step_Comparison", Padding = new Padding(12) };
            tabControl_Steps.TabPages.AddRange(new[] { step_Cvs, step_Criteria, step_Results, step_Comparison });
            void ResizeStepTabs(object sender, EventArgs e)
            {
                int stepWidth = (panel_WorkspaceHost.ClientSize.Width - 16) / tabControl_Steps.TabCount;
                if (stepWidth > 0 && stepWidth != tabControl_Steps.ItemSize.Width)
                    tabControl_Steps.ItemSize = new Size(stepWidth, tabControl_Steps.ItemSize.Height);
            }

            panel_WorkspaceHost.Controls.Remove(card_LeftRail);
            panel_WorkspaceHost.Controls.Remove(panel_MainSpacer);
            panel_WorkspaceHost.Controls.Remove(tabControl_Workspace);
            panel_WorkspaceHost.Controls.Add(tabControl_Steps);
            panel_WorkspaceHost.SizeChanged += ResizeStepTabs;
            ResizeStepTabs(panel_WorkspaceHost, EventArgs.Empty);
            tlp_LeftRail.Controls.Remove(panel_DropZone);
            tlp_LeftRail.RowStyles[0].Height = 0;
            card_LeftRail.Dock = DockStyle.Fill;
            step_Criteria.Controls.Add(card_LeftRail);
            panel_DropZone.Dock = DockStyle.Top;
            panel_DropZone.Height = 110;
            step_Cvs.Controls.Add(card_Welcome);
            step_Cvs.Controls.Add(panel_DropZone);
            Button nextCriteria = new Button { Name = "button_Next_Criteria", Text = T("Continue to criteria →"),
                AccessibleName = T("Continue to criteria"), Dock = DockStyle.Bottom, Height = 44, TabIndex = 11, Tag = "primary" };
            nextCriteria.Click += delegate { tabControl_Steps.SelectedTab = step_Criteria; textBox_Keyword.Focus(); };
            step_Cvs.Controls.Add(nextCriteria);
            card_Welcome.Resize += delegate { CenterWelcomeCard(); };
            card_Welcome.Visible = true;
            button_Welcome_Open.Visible = false; // The source panel already offers the same action.
            tlp_Ranked_Workspace.Visible = true;
            tabControl_Workspace.TabPages.Remove(tabPage_Matrix);
            step_Results.Controls.Add(tabControl_Workspace);
            step_Comparison.Controls.Add(tlp_Matrix_Root);

            comboBox_Toolbar_Theme = new ComboBox { Name = "comboBox_Toolbar_Theme",
                AccessibleName = T("Color Theme"), DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 105, TabIndex = 8, Margin = new Padding(8, 5, 0, 0) };
            comboBox_Toolbar_Theme.Items.AddRange(new object[] { T("System"), T("Light"), T("Dark") });
            flow_CommandLeft.Controls.Add(comboBox_Toolbar_Theme);
            // Keep commands and theme selector visible at the supported minimum width.
            Action updateCompactToolbar = delegate {
                bool roomy = ClientSize.Width >= 1440;
                badge_Ai_Mode.Visible = roomy;
                badge_Ocr_Policy.Visible = roomy;
            };
            Resize += delegate { updateCompactToolbar(); };
            updateCompactToolbar();
            SyncToolbarTheme();
            Microsoft.Win32.SystemEvents.UserPreferenceChanged += SystemPreferenceChanged;
            Disposed += delegate {
                Microsoft.Win32.SystemEvents.UserPreferenceChanged -= SystemPreferenceChanged;
                _stepAnimationTimer.Stop();
                _stepAnimationTimer.Dispose();
            };
        }

        private void SyncToolbarTheme()
        {
            if (comboBox_Toolbar_Theme == null) return;
            comboBox_Toolbar_Theme.SelectedIndexChanged -= ToolbarThemeChanged;
            comboBox_Toolbar_Theme.SelectedIndex = _appSettings.ThemeMode == "System" ? 0 : _appSettings.ThemeMode == "Dark" ? 2 : 1;
            comboBox_Toolbar_Theme.SelectedIndexChanged += ToolbarThemeChanged;
        }

        private void ToolbarThemeChanged(object sender, EventArgs e)
        {
            string oldMode = _appSettings.ThemeMode;
            _appSettings.ThemeMode = comboBox_Toolbar_Theme.SelectedIndex == 0 ? "System" : comboBox_Toolbar_Theme.SelectedIndex == 2 ? "Dark" : "Light";
            try { _appSettings.Save(); }
            catch (Exception ex)
            {
                _appSettings.ThemeMode = oldMode;
                SyncToolbarTheme();
                C_App.F_Log_Error("ToolbarThemeChanged", ex);
                toastBanner_Main.ShowToast(T("Could not save theme preference."), "warning", 4000);
                return;
            }
            C_Theme.SetThemeMode(_appSettings.ThemeMode);
            ApplyThemeAndIcons();
        }

        private void SystemPreferenceChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs e)
        {
            if (_appSettings.ThemeMode != "System" || IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)delegate {
                if (IsDisposed) return;
                C_Theme.SetThemeMode("System");
                ApplyThemeAndIcons();
            });
        }

        private void ApplySettingsToControls()
        {
            _isUpdatingControlsFromSettings = true;
            try
            {
                int limit = _appSettings != null ? _appSettings.DefaultCandidateLimit : C_App_Settings.DefaultCandidateLimitValue;
                if (limit < trackBar_CV_Rank.Minimum)
                {
                    limit = trackBar_CV_Rank.Minimum;
                }
                else if (limit > trackBar_CV_Rank.Maximum)
                {
                    limit = trackBar_CV_Rank.Maximum;
                }
                trackBar_CV_Rank.Value = limit;
                F_Update_Limit_Label();

                bool highlightDiff = _appSettings != null ? _appSettings.HighlightMatrixDifferences : true;
                checkBox_Highlight_Diff.Checked = highlightDiff;

                int compareDefault = Math.Max(2, Math.Min(10, limit));
                numericUpDown_Compare_Count.Value = compareDefault;
            }
            finally
            {
                _isUpdatingControlsFromSettings = false;
            }

            F_Update_Policy_And_Mode_Badges();
            if (_lastMatrix != null)
            {
                F_Apply_Matrix_Cell_Styles();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyWindowChrome();
        }

        private void ApplyWindowChrome()
        {
            if (!IsHandleCreated || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                return;

            int dark = C_Theme.IsDark && !SystemInformation.HighContrast ? 1 : 0;
            DwmSetWindowAttribute(Handle, UseImmersiveDarkMode, ref dark, sizeof(int));
        }

        private void ApplyThemeAndIcons()
        {
            ApplyWindowChrome();
            C_Theme.ApplyFormTheme(this);

            // Re-apply DataGridView styling with Score Bar Painter enabled on leaderboard
            C_Theme.StyleDataGridView(dataGridView_Resumes, true);
            C_Theme.StyleDataGridView(dataGridView_Matrix, false);

            // Explicit theming for controls not covered by C_Theme recursion
            tabControl_Steps.BackColor = C_Theme.CanvasBg;
            foreach (TabPage page in tabControl_Steps.TabPages) { page.BackColor = C_Theme.CanvasBg; page.ForeColor = C_Theme.TextPrimary; }
            tabControl_Steps.Invalidate();
            tabControl_Workspace.BackColor = C_Theme.CanvasBg;
            tabControl_Workspace.ForeColor = C_Theme.TextPrimary;
            tabPage_Ranked.BackColor = C_Theme.CanvasBg;
            tabPage_Ranked.ForeColor = C_Theme.TextPrimary;
            tabPage_Agentic.BackColor = C_Theme.CanvasBg;
            tabPage_Agentic.ForeColor = C_Theme.TextPrimary;
            tabPage_Matrix.BackColor = C_Theme.CanvasBg;
            tabPage_Matrix.ForeColor = C_Theme.TextPrimary;

            trackBar_CV_Rank.BackColor = C_Theme.SurfaceCard;

            listBox_Keywords.BackColor = C_Theme.InputBg;
            listBox_Keywords.ForeColor = C_Theme.TextPrimary;
            listBox_Mathces_Keywords.BackColor = C_Theme.InputBg;
            listBox_Mathces_Keywords.ForeColor = C_Theme.TextPrimary;
            listBox_Mismatched_Keywords.BackColor = C_Theme.InputBg;
            listBox_Mismatched_Keywords.ForeColor = C_Theme.TextPrimary;

            richTextBox_Agent_Report.BackColor = C_Theme.InputBg;
            richTextBox_Agent_Report.ForeColor = C_Theme.TextPrimary;
            richTextBox_Matrix_Inspector.BackColor = C_Theme.InputBg;
            richTextBox_Matrix_Inspector.ForeColor = C_Theme.TextPrimary;

            // Theme context menus with Zinc renderer
            C_Zinc_Menu_Renderer renderer = new C_Zinc_Menu_Renderer();
            contextMenuStrip_File.Renderer = renderer;
            contextMenuStrip_File.BackColor = C_Theme.SurfaceCard;
            contextMenuStrip_File.ForeColor = C_Theme.TextPrimary;
            contextMenuStrip_Help.Renderer = renderer;
            contextMenuStrip_Help.BackColor = C_Theme.SurfaceCard;
            contextMenuStrip_Help.ForeColor = C_Theme.TextPrimary;

            // Render crisp vector icons for command bar and surfaces
            F_Set_PictureBox_Vector(pictureBox_Brand_Icon, VectorIconKind.Shield, 22, C_Theme.AccentPrimary);
            F_Set_PictureBox_Vector(pictureBox_Welcome_Icon, VectorIconKind.Folder, 52, C_Theme.AccentPrimary);
            F_Set_PictureBox_Vector(pictureBox_Filter_Icon, VectorIconKind.Search, 16, C_Theme.TextMuted);

            F_Set_Button_Vector(button_Top_Open, VectorIconKind.Folder, 15, C_Theme.TextPrimary);
            F_Set_Button_Vector(button_Top_Rank, VectorIconKind.Search, 15, Color.White);
            F_Set_Button_Vector(button_Top_Ai_Audit, VectorIconKind.Sparkles, 15, C_Theme.AccentPrimary);
            F_Set_Button_Vector(button_Top_Compare, VectorIconKind.Matrix, 15, C_Theme.TextPrimary);
            F_Set_Button_Vector(button_Top_Settings, VectorIconKind.Settings, 15, C_Theme.TextSecondary);

            // Re-apply semantic styles to matrix cells if populated
            if (_lastMatrix != null)
            {
                F_Apply_Matrix_Cell_Styles();
            }

            // Re-apply podium & audit badge colors
            badge_Top1.ApplyTheme();
            badge_Top2.ApplyTheme();
            badge_Top3.ApplyTheme();
            badge_Pdf_Count.ApplyTheme();
            badge_Audit_Decision.ApplyTheme();
            badge_Audit_Score.ApplyTheme();
            badge_Audit_Security.ApplyTheme();
            F_Update_Policy_And_Mode_Badges();

            panel_CommandBar.Invalidate();
            panel_StatusBar.Invalidate();
            panel_DropZone.Invalidate();
            tabControl_Workspace.Invalidate();
        }

        private static void F_Set_PictureBox_Vector(PictureBox box, VectorIconKind kind, int sizePx, Color color)
        {
            if (box == null)
            {
                return;
            }
            Image old = box.Image;
            box.Image = C_Vector_Icons.Render(kind, sizePx, color);
            if (old != null)
            {
                old.Dispose();
            }
        }

        private static void F_Set_Button_Vector(Button btn, VectorIconKind kind, int sizePx, Color color)
        {
            if (btn == null)
            {
                return;
            }
            Image old = btn.Image;
            btn.Image = C_Vector_Icons.Render(kind, sizePx, color);
            if (old != null)
            {
                old.Dispose();
            }
        }

        private void F_Update_Policy_And_Mode_Badges()
        {
            bool ocrEnabled = _appSettings != null && _appSettings.EnableImagePdfOcrFallback;
            if (ocrEnabled)
            {
                badge_Ocr_Policy.SetBadge("OCR: Gemini 3.8", "warning");
            }
            else
            {
                badge_Ocr_Policy.SetBadge(T("OCR: Off (Strict ATS)"), "neutral");
            }

            if (_recruiterAgent.IsOnlineMode)
            {
                string modeText = T("AI: Gemini (") + _recruiterAgent.ActiveModel + ")";
                badge_Ai_Mode.SetBadge(modeText, "success");
                label_Agent_Mode.Text = T("Mode: Gemini (") + _recruiterAgent.ActiveModel + ")";
            }
            else
            {
                badge_Ai_Mode.SetBadge(T("AI: Offline Fallback"), "warning");
                label_Agent_Mode.Text = T("Mode: Offline Fallback (No API Key)");
            }
        }

        private void CenterWelcomeCard()
        {
            if (card_Welcome == null || panel_WelcomeInner == null)
            {
                return;
            }
            int x = Math.Max(16, (card_Welcome.ClientSize.Width - panel_WelcomeInner.Width) / 2);
            int y = Math.Max(16, (card_Welcome.ClientSize.Height - panel_WelcomeInner.Height) / 2);
            panel_WelcomeInner.Location = new Point(x, y);
        }
        #endregion

        #region CORE RESUME RANKING & FOLDER LOADING (REGRESSION CONTRACTS PRESERVED)
        // Calculates the resume display limit from trackBar_CV_Rank
        private int F_Resume_Limit()
        {
            return Math.Max(1, trackBar_CV_Rank.Value);
        }

        private void F_Update_Limit_Label()
        {
            int limit = F_Resume_Limit();
            label_Limit_Value.Text = T("Top ") + limit.ToString(CultureInfo.InvariantCulture) + T(" CVs");
        }

        // Opens a folder of PDF resumes (preserved exact reflection signature for tests/resume-matching.cs)
        private bool F_Open_Resume_Folder(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                return false;
            }

            List<string> resumes = new DirectoryInfo(path).EnumerateFiles()
                .Where(file => file.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                .Select(file => file.Name)
                .ToList();

            if (resumes.Count == 0)
            {
                return false;
            }

            Core_Path = Path.GetFullPath(path);
            Resume_Names = resumes;
            Data_Table = null;
            No_Keywords_Table = null;
            _lastAgentReport = null;
            _lastMatrix = null;
            _lastUnreadableFiles.Clear();
            _lastFilesWithoutText.Clear();
            _lastOcrFiles.Clear();

            badge_Skipped_Files.Visible = false;
            dataGridView_Resumes.DataSource = null;
            textBox_Filter_Candidates.Text = string.Empty;
            label_Filter_Count.Text = T("0 shown");

            richTextBox_Agent_Report.Text = string.Empty;
            badge_Audit_Decision.SetBadge(T("Not Evaluated"), "neutral");
            badge_Audit_Score.SetBadge("— / 100", "neutral");
            badge_Audit_Security.Visible = false;
            label_Audit_Selected_Cv.Text = T("Candidate: ") + Path.GetFileNameWithoutExtension(resumes[0]);
            button_Agentic_Evaluate.Enabled = false;
            button_Export_Agent_Report.Enabled = false;

            dataGridView_Matrix.Columns.Clear();
            dataGridView_Matrix.Rows.Clear();
            button_Export_Matrix_Html.Enabled = false;
            button_Export_Matrix_Pdf.Enabled = false;
            label_Matrix_Summary.Text = T("Ready to compare up to ") + resumes.Count.ToString(CultureInfo.InvariantCulture) + T(" PDF(s)");
            richTextBox_Matrix_Inspector.Text = T("Click Build Matrix to run multi-candidate rubric comparison.");

            string folderDisplay = Path.GetFileName(Core_Path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (string.IsNullOrWhiteSpace(folderDisplay))
            {
                folderDisplay = Core_Path;
            }

            label_Welcome_Title.Text = T("CV folder ready");
            label_Welcome_Subtitle.Text = T("Continue to criteria or choose another folder.");
            label_Folder_Path.Text = Core_Path;
            badge_Pdf_Count.SetBadge(resumes.Count.ToString(CultureInfo.InvariantCulture) + T(" PDFs"), "accent");
            label_Folder_Summary.Text = folderDisplay + " (" + resumes.Count.ToString(CultureInfo.InvariantCulture) + " PDFs)";
            label_Status_Message.Text = T("Loaded ") + resumes.Count.ToString(CultureInfo.InvariantCulture) + T(" PDF resume(s) from ") + Core_Path;

            // Reset KPI and podium before ranking
            label_Checked_CVs_Num.Text = resumes.Count.ToString(CultureInfo.InvariantCulture);
            label_Eliminated_CVs_Num.Text = "0";
            label_Mismatched_Keywords_Num.Text = "0";
            label_Top_Score_Num.Text = "—";
            label_Top_Candidate_Sub.Text = T("Ready to rank");
            F_Change_Top_Cvs_Score();

            card_Welcome.Visible = true;
            tlp_Ranked_Workspace.Visible = true;
            button_Sort.Enabled = true;
            button_Top_Rank.Enabled = true;
            button_Build_Matrix.Enabled = true;
            button_Top_Compare.Enabled = true;

            toastBanner_Main.ShowToast(
                T("Loaded ") + resumes.Count.ToString(CultureInfo.InvariantCulture) + T(" PDF resume(s). Add criteria and press F5 to rank."),
                "info",
                3500);

            return true;
        }

        // Adds one or more comma/semicolon/newline-delimited keywords with case-insensitive deduplication
        // (preserved exact reflection signature for tests/resume-matching.cs)
        private void F_Keywords_Add(object p_sender, EventArgs p_e)
        {
            string raw = textBox_Keyword.Text;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }

            string[] tokens = raw.Split(new char[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int addedCount = 0;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (F_Add_Single_Keyword(tokens[i]))
                {
                    addedCount++;
                }
            }

            textBox_Keyword.Text = string.Empty;
            F_Update_Keywords_Ui_State();

            if (addedCount > 1)
            {
                toastBanner_Main.ShowToast(T("Added ") + addedCount.ToString(CultureInfo.InvariantCulture) + T(" screening criteria."), "info", 2500);
            }
        }

        private bool F_Add_Single_Keyword(string candidateToken)
        {
            if (string.IsNullOrWhiteSpace(candidateToken))
            {
                return false;
            }

            string trimmed = candidateToken.Trim();
            for (int i = 0; i < listBox_Keywords.Items.Count; i++)
            {
                string existing = listBox_Keywords.Items[i] != null ? listBox_Keywords.Items[i].ToString() : string.Empty;
                if (string.Equals(existing, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            listBox_Keywords.Items.Add(trimmed);
            F_Update_Keywords_Ui_State();
            return true;
        }

        private void F_Update_Keywords_Ui_State()
        {
            int count = listBox_Keywords.Items.Count;
            label_Keywords_Count.Text = count.ToString(CultureInfo.InvariantCulture) + (count == 1 ? T(" criterion") : T(" criteria"));
            button_Delete.Enabled = count > 0 && listBox_Keywords.SelectedItems.Count > 0;
            button_Clear_Keywords.Enabled = count > 0;
        }

        private List<string> F_Criteria()
        {
            List<string> criteria = new List<string>();
            for (int i = 0; i < listBox_Keywords.Items.Count; i++)
            {
                object item = listBox_Keywords.Items[i];
                if (item != null)
                {
                    string text = item.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        criteria.Add(text);
                    }
                }
            }

            if (radioButton_True.Checked)
            {
                criteria.Add("university");
            }
            return criteria;
        }

        // Executes CV sorting and analysis pipeline (preserved exact reflection signature for tests/resume-matching.cs)
        private void F_Button_Sort_Click(object p_sender, EventArgs p_e)
        {
            if (string.IsNullOrWhiteSpace(Core_Path) || Resume_Names == null || Resume_Names.Count == 0)
            {
                progressBar_Main.Value = 0;
                toastBanner_Main.ShowToast(T("Open a folder containing PDF resumes first."), "warning", 4000);
                return;
            }

            F_Progress_Step(1);
            bool allowOcr = _appSettings != null && _appSettings.EnableImagePdfOcrFallback;
            C_Analysis_Batch batch = C_Resume.F_Get_Result(Core_Path, Resume_Names, F_Criteria(), allowOcr, null);
            if (!batch.HasCriteria)
            {
                progressBar_Main.Value = 0;
                toastBanner_Main.ShowToast(T("Enter at least one searchable criterion before ranking."), "warning", 4500);
                return;
            }

            _lastUnreadableFiles.Clear();
            _lastUnreadableFiles.AddRange(batch.UnreadableFiles);
            _lastFilesWithoutText.Clear();
            _lastFilesWithoutText.AddRange(batch.FilesWithoutText);
            _lastOcrFiles.Clear();
            _lastOcrFiles.AddRange(batch.OcrExtractedFiles);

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
            F_Apply_Candidate_Filter();
            F_Change_Top_Cvs_Score();

            bool hasRankedRows = Data_Table != null && Data_Table.Rows.Count > 0;
            button_Agentic_Evaluate.Enabled = hasRankedRows;
            button_Go_Ai_Audit.Enabled = hasRankedRows;
            button_Top_Ai_Audit.Enabled = hasRankedRows;

            F_Progress_Step(5);
            int resumeNum = C_Query_Resume.F_Select_Resume_Count();
            label_Checked_CVs_Num.Text = resumeNum.ToString(CultureInfo.InvariantCulture);

            F_Progress_Step(6);
            int eliminated = limit < resumeNum ? (resumeNum - limit) : 0;
            label_Eliminated_CVs_Num.Text = eliminated.ToString(CultureInfo.InvariantCulture);

            F_Progress_Step(7);
            listBox_Mismatched_Keywords.DataSource = batch.MissingCriteria;
            label_Mismatched_Keywords_Num.Text = batch.MissingCriteria.Count.ToString(CultureInfo.InvariantCulture);

            if (hasRankedRows)
            {
                label_Top_Score_Num.Text = Data_Table.Rows[0]["Score"].ToString() + "%";
                label_Top_Candidate_Sub.Text = Data_Table.Rows[0]["Name"].ToString();
            }
            else
            {
                label_Top_Score_Num.Text = "—";
                label_Top_Candidate_Sub.Text = T("No text-readable CVs matched");
            }

            F_Progress_Step(8);
            tlp_Ranked_Workspace.Visible = true;
            tabControl_Steps.SelectedTab = step_Results;
            tabControl_Workspace.SelectedTab = tabPage_Ranked;

            // Non-blocking warning toast + badge for unreadable / image-only PDFs (NEVER modal MessageBox)
            int skippedCount = batch.UnreadableFiles.Count + batch.FilesWithoutText.Count;
            if (skippedCount > 0)
            {
                badge_Skipped_Files.SetBadge(T("Skipped: ") + skippedCount.ToString(CultureInfo.InvariantCulture), "warning");
                badge_Skipped_Files.Visible = true;

                string warningSummary = string.Format(
                    CultureInfo.InvariantCulture,
                    T("Ranked {0} CV(s). Skipped {1} unreadable and {2} image-only PDF(s){3}. Click 'Skipped' badge for names."),
                    resumeNum,
                    batch.UnreadableFiles.Count,
                    batch.FilesWithoutText.Count,
                    allowOcr ? string.Empty : T(" (OCR off)"));
                toastBanner_Main.ShowToast(warningSummary, "warning", 6500);
                label_Status_Message.Text = warningSummary;
            }
            else
            {
                badge_Skipped_Files.Visible = false;
                string okSummary = string.Format(
                    CultureInfo.InvariantCulture,
                    T("Ranked {0} candidate(s) successfully{1}."),
                    resumeNum,
                    batch.OcrExtractedFiles.Count > 0
                        ? " (" + batch.OcrExtractedFiles.Count.ToString(CultureInfo.InvariantCulture) + T(" via Gemini OCR)")
                        : string.Empty);
                toastBanner_Main.ShowToast(okSummary, "success", 3800);
                label_Status_Message.Text = okSummary;
            }

            F_Progress_Step(10);
        }

        private void F_Apply_Candidate_Filter()
        {
            if (No_Keywords_Table == null)
            {
                dataGridView_Resumes.DataSource = null;
                label_Filter_Count.Text = T("0 shown");
                button_Clear_Filter.Enabled = false;
                return;
            }

            string query = (textBox_Filter_Candidates.Text ?? string.Empty).Trim();
            button_Clear_Filter.Enabled = query.Length > 0;

            DataTable tableToBind;
            if (string.IsNullOrEmpty(query))
            {
                tableToBind = No_Keywords_Table;
            }
            else
            {
                DataView view = new DataView(No_Keywords_Table);
                string escaped = EscapeRowFilterLikeValue(query);
                view.RowFilter = string.Format(CultureInfo.InvariantCulture, "Name LIKE '%{0}%'", escaped);
                tableToBind = view.ToTable();
            }

            // Guarantee DataSource is ALWAYS System.Data.DataTable with Name and Score (int) columns
            dataGridView_Resumes.DataSource = tableToBind;
            label_Filter_Count.Text = string.Format(
                CultureInfo.InvariantCulture,
                T("{0} of {1}"),
                tableToBind.Rows.Count,
                No_Keywords_Table.Rows.Count);
        }

        private static string EscapeRowFilterLikeValue(string input)
        {
            StringBuilder sb = new StringBuilder(input.Length + 8);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '\'' )
                {
                    sb.Append("''");
                }
                else if (c == '[' || c == ']' || c == '*' || c == '%')
                {
                    sb.Append('[').Append(c).Append(']');
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private void F_Change_Top_Cvs_Score()
        {
            Label[] scoreLabels = new Label[] { label_CV1_Score, label_CV2_Score, label_CV3_Score };
            Label[] nameLabels = new Label[] { label_CV1_Name, label_CV2_Name, label_CV3_Name };
            Button[] openButtons = new Button[] { button_CV1_Open, button_CV2_Open, button_CV3_Open };

            int rowCount = Data_Table == null ? 0 : Data_Table.Rows.Count;
            for (int i = 0; i < scoreLabels.Length; i++)
            {
                bool active = i < rowCount;
                openButtons[i].Enabled = active;
                if (active)
                {
                    string name = Data_Table.Rows[i]["Name"] != null ? Data_Table.Rows[i]["Name"].ToString() : "—";
                    string score = Data_Table.Rows[i]["Score"] != null ? Data_Table.Rows[i]["Score"].ToString() : "0";
                    scoreLabels[i].Text = T("Score: ") + score + "%";
                    nameLabels[i].Text = name;
                }
                else
                {
                    scoreLabels[i].Text = T("Score: —");
                    nameLabels[i].Text = "—";
                }
            }
        }
        #endregion

        #region FILE SAVING & SAFE PDF LAUNCHING
        // Copies top-ranked CVs to a user-selected directory safely using C_Path_Guard
        private void F_Save_Result()
        {
            if (Data_Table == null || Data_Table.Rows.Count == 0 || string.IsNullOrWhiteSpace(Core_Path))
            {
                toastBanner_Main.ShowToast(T("No ranked CVs are available to save."), "warning", 3500);
                return;
            }

            if (!C_Path_Guard.IsSafeSubfolderName(textBox_Folder_Name.Text))
            {
                toastBanner_Main.ShowToast(T("Enter a valid subfolder name before saving."), "warning", 3500);
                return;
            }

            if (folderBrowserDialog_Open.ShowDialog(this) == DialogResult.OK)
            {
                string savePath = folderBrowserDialog_Open.SelectedPath;
                string fullPath;
                try
                {
                    fullPath = C_Path_Guard.ResolveSafeDirectory(savePath, textBox_Folder_Name.Text.Trim());
                    Directory.CreateDirectory(fullPath);
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Save_Result", ex);
                    toastBanner_Main.ShowToast(T("Could not create folder: ") + ex.Message, "error", 5000);
                    return;
                }

                string fullPrefix = Path.GetFullPath(fullPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;
                int limit = Data_Table.Rows.Count;
                int copiedCount = 0;

                for (int i = 0; i < limit; i++)
                {
                    string cvName = Data_Table.Rows[i]["Name"] != null ? Data_Table.Rows[i]["Name"].ToString() : null;
                    if (string.IsNullOrWhiteSpace(cvName))
                    {
                        continue;
                    }

                    try
                    {
                        string cvPath = C_Path_Guard.ResolveSafePdfFile(Core_Path, cvName);
                        string safeFileName = Path.GetFileName(cvPath);
                        string newCvName = (i + 1).ToString(CultureInfo.InvariantCulture) + "_" + safeFileName;
                        string targetPath = Path.GetFullPath(Path.Combine(fullPath, newCvName));

                        if (!targetPath.StartsWith(fullPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (!File.Exists(targetPath))
                        {
                            File.Copy(cvPath, targetPath);
                            copiedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        C_App.F_Log_Error("F_Save_Result.Copy", ex);
                    }
                }

                toastBanner_Main.ShowToast(
                    T("Saved ") + copiedCount.ToString(CultureInfo.InvariantCulture) + T(" ranked CV(s) to ") + fullPath,
                    "success",
                    5000);
            }
        }

        // Safely resolves and opens a PDF resume inside Core_Path
        private void F_Open_Pdf_Safely(string p_cv_name)
        {
            if (string.IsNullOrWhiteSpace(Core_Path) || string.IsNullOrWhiteSpace(p_cv_name))
            {
                toastBanner_Main.ShowToast(T("No valid resume file is selected."), "warning", 3500);
                return;
            }

            try
            {
                string safePdfPath = C_Path_Guard.ResolveSafePdfFile(Core_Path, p_cv_name);
                Process.Start(new ProcessStartInfo(safePdfPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("F_Open_Pdf_Safely", ex);
                toastBanner_Main.ShowToast(T("Could not open the PDF file safely: ") + ex.Message, "error", 5000);
            }
        }

        private void F_Open_Ranked_Cv(int p_rank_index)
        {
            if (Data_Table == null || p_rank_index < 0 || p_rank_index >= Data_Table.Rows.Count)
            {
                toastBanner_Main.ShowToast(T("Selected resume rank is out of range."), "warning", 3500);
                return;
            }

            object nameValue = Data_Table.Rows[p_rank_index]["Name"];
            string cvName = nameValue != null ? nameValue.ToString() : null;
            F_Open_Pdf_Safely(cvName);
        }

        private string F_Resolve_Target_Cv_Name()
        {
            if (dataGridView_Resumes.SelectedRows.Count > 0
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value != null)
            {
                return dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
            }

            if (Data_Table != null && Data_Table.Rows.Count > 0 && Data_Table.Rows[0]["Name"] != null)
            {
                return Data_Table.Rows[0]["Name"].ToString();
            }

            if (Resume_Names != null && Resume_Names.Count > 0)
            {
                return Resume_Names[0];
            }

            return null;
        }
        #endregion

        #region TAB 2: AGENTIC GEMINI 3.8 AUDIT
        private async void F_Button_Agentic_Evaluate_Click(object p_sender, EventArgs p_e)
        {
            string cvName = F_Resolve_Target_Cv_Name();
            if (string.IsNullOrWhiteSpace(Core_Path) || string.IsNullOrWhiteSpace(cvName))
            {
                toastBanner_Main.ShowToast(T("Please open a resume folder and select a candidate PDF first."), "warning", 4000);
                return;
            }

            if (_agentCts != null)
            {
                _agentCts.Cancel();
                _agentCts.Dispose();
            }
            _agentCts = new CancellationTokenSource();
            CancellationToken token = _agentCts.Token;

            button_Agentic_Evaluate.Enabled = false;
            button_Cancel_Agentic.Enabled = true;
            button_Export_Agent_Report.Enabled = false;
            label_Audit_Selected_Cv.Text = T("Candidate: ") + Path.GetFileNameWithoutExtension(cvName);
            badge_Audit_Decision.SetBadge(T("Evaluating..."), "info");
            badge_Audit_Score.SetBadge("...", "neutral");
            badge_Audit_Security.Visible = false;

            string previousStatus = label_Status_Message.Text;
            label_Status_Message.Text = T("Running 4-stage Agentic Audit on ") + cvName + "...";
            F_Progress_Step(4);

            try
            {
                string safePdfPath = C_Path_Guard.ResolveSafePdfFile(Core_Path, cvName);
                string jobDescription = textBox_Job_Description.Text;
                List<string> criteria = F_Criteria();
                bool allowOcr = _appSettings != null && _appSettings.EnableImagePdfOcrFallback;

                CandidateEvaluationReport report = await Task.Run(async delegate()
                {
                    bool usedOcr = false;
                    string rawText = await _recruiterAgent.ExtractResumeTextWithPolicyAsync(
                        safePdfPath,
                        allowOcr,
                        delegate(bool ocrFlag) { usedOcr = ocrFlag; },
                        token).ConfigureAwait(false);

                    CandidateEvaluationReport eval = await _recruiterAgent.EvaluateCandidateAsync(
                        cvName,
                        rawText,
                        jobDescription,
                        criteria,
                        token).ConfigureAwait(false);
                    eval.UsedOcrFallback = usedOcr;
                    return eval;
                }, token);

                _lastAgentReport = report;
                label_Agent_Mode.Text = T("Mode: ") + T(report.EvaluationMode);
                richTextBox_Agent_Report.Text = report.ExportMarkdownReport();

                badge_Audit_Decision.SetBadge(T(report.Decision ?? "Reject"), F_Get_Decision_Tone(report.Decision));
                badge_Audit_Score.SetBadge(report.Score.ToString(CultureInfo.InvariantCulture) + " / 100", F_Get_Score_Tone(report.Score));

                if (report.InjectionDetected)
                {
                    badge_Audit_Security.SetBadge(T("Injection Flagged"), "danger");
                    badge_Audit_Security.Visible = true;
                }
                else if (report.IsImageOnlyPdfSkipped)
                {
                    badge_Audit_Security.SetBadge(T("Image-Only PDF Skipped"), "danger");
                    badge_Audit_Security.Visible = true;
                }
                else if (report.UsedOcrFallback)
                {
                    badge_Audit_Security.SetBadge(T("OCR Fallback Used"), "warning");
                    badge_Audit_Security.Visible = true;
                }
                else
                {
                    badge_Audit_Security.SetBadge(T("Verbatim Verified"), "success");
                    badge_Audit_Security.Visible = true;
                }

                button_Export_Agent_Report.Enabled = true;
                string doneMsg = string.Format(
                    CultureInfo.InvariantCulture,
                    T("Agentic Audit finished for {0}: {1}/100 ({2})."),
                    cvName,
                    report.Score,
                    T(report.Decision));
                label_Status_Message.Text = doneMsg;
                toastBanner_Main.ShowToast(doneMsg, report.IsImageOnlyPdfSkipped ? "warning" : "success", 4500);
            }
            catch (OperationCanceledException)
            {
                badge_Audit_Decision.SetBadge(T("Canceled"), "neutral");
                label_Status_Message.Text = previousStatus;
                toastBanner_Main.ShowToast(T("Agentic Audit was canceled."), "info", 3000);
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("F_Button_Agentic_Evaluate_Click", ex);
                badge_Audit_Decision.SetBadge(T("Error"), "danger");
                label_Status_Message.Text = previousStatus;
                toastBanner_Main.ShowToast(T("Agentic evaluation failed: ") + ex.Message, "error", 5500);
            }
            finally
            {
                progressBar_Main.Value = 0;
                button_Cancel_Agentic.Enabled = false;
                button_Agentic_Evaluate.Enabled = !string.IsNullOrWhiteSpace(Core_Path) && Resume_Names.Count > 0;
            }
        }

        private void F_Button_Cancel_Agentic_Click(object p_sender, EventArgs p_e)
        {
            if (_agentCts != null && !_agentCts.IsCancellationRequested)
            {
                _agentCts.Cancel();
                button_Cancel_Agentic.Enabled = false;
                label_Status_Message.Text = T("Canceling Agentic Audit...");
            }
        }

        private void F_Button_Export_Agent_Report_Click(object p_sender, EventArgs p_e)
        {
            if (_lastAgentReport == null)
            {
                toastBanner_Main.ShowToast(T("Run an Agentic Audit first before exporting."), "warning", 3500);
                return;
            }

            string rawName = _lastAgentReport.CandidateName ?? "candidate";
            string baseName = Path.GetFileNameWithoutExtension(rawName);
            string safeBaseName = F_Sanitize_Filename(baseName, "candidate");

            saveFileDialog_Agent_Report.Filter =
                T("HTML5 Scorecard (*.html)|*.html|PDF Hiring Report (*.pdf)|*.pdf|Markdown Report (*.md)|*.md|JSON Report (*.json)|*.json");
            saveFileDialog_Agent_Report.FileName = safeBaseName + "_agent_report";

            if (saveFileDialog_Agent_Report.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    string targetPath = saveFileDialog_Agent_Report.FileName;
                    string ext = (Path.GetExtension(targetPath) ?? string.Empty).ToLowerInvariant();
                    if (ext == ".html" || ext == ".htm")
                    {
                        string html = C_Scorecard_Exporter.ExportSingleCandidateHtml(_lastAgentReport);
                        File.WriteAllText(targetPath, html, new UTF8Encoding(false));
                    }
                    else if (ext == ".pdf")
                    {
                        C_Scorecard_Exporter.ExportSingleCandidatePdf(_lastAgentReport, targetPath);
                    }
                    else if (ext == ".json")
                    {
                        File.WriteAllText(targetPath, _lastAgentReport.ExportJsonReport(), new UTF8Encoding(false));
                    }
                    else
                    {
                        File.WriteAllText(targetPath, _lastAgentReport.ExportMarkdownReport(), new UTF8Encoding(false));
                    }

                    toastBanner_Main.ShowToast(T("Exported evaluation scorecard: ") + Path.GetFileName(targetPath), "success", 4000);
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Button_Export_Agent_Report_Click", ex);
                    toastBanner_Main.ShowToast(T("Could not export report: ") + ex.Message, "error", 5500);
                }
            }
        }
        #endregion

        #region TAB 3: COMPARISON MATRIX & SCORECARD
        private async void F_Button_Build_Matrix_Click(object p_sender, EventArgs p_e)
        {
            if (string.IsNullOrWhiteSpace(Core_Path) || Resume_Names == null || Resume_Names.Count == 0)
            {
                toastBanner_Main.ShowToast(T("Open a resume folder first before building a comparison matrix."), "warning", 4000);
                return;
            }

            int requestedCount = (int)numericUpDown_Compare_Count.Value;
            List<string> targetFiles = new List<string>();
            if (Data_Table != null && Data_Table.Rows.Count > 0)
            {
                for (int i = 0; i < Data_Table.Rows.Count && targetFiles.Count < requestedCount; i++)
                {
                    object nameObj = Data_Table.Rows[i]["Name"];
                    if (nameObj != null)
                    {
                        string fileName = nameObj.ToString();
                        if (!string.IsNullOrWhiteSpace(fileName) && !targetFiles.Contains(fileName))
                        {
                            targetFiles.Add(fileName);
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < Resume_Names.Count && targetFiles.Count < requestedCount; i++)
                {
                    targetFiles.Add(Resume_Names[i]);
                }
            }

            if (targetFiles.Count == 0)
            {
                toastBanner_Main.ShowToast(T("No candidate PDFs are available to compare."), "warning", 3500);
                return;
            }

            if (_matrixCts != null)
            {
                _matrixCts.Cancel();
                _matrixCts.Dispose();
            }
            var matrixCancellation = new CancellationTokenSource();
            _matrixCts = matrixCancellation;
            CancellationToken token = matrixCancellation.Token;

            button_Build_Matrix.Enabled = false;
            button_Cancel_Matrix.Enabled = true;
            button_Export_Matrix_Html.Enabled = false;
            button_Export_Matrix_Pdf.Enabled = false;
            label_Matrix_Progress.Text = T("Starting batch evaluation...");
            label_Status_Message.Text = T("Building comparison matrix for ") + targetFiles.Count.ToString(CultureInfo.InvariantCulture) + T(" candidate(s)...");
            progressBar_Main.Value = 5;
            bool acceptProgress = true;

            try
            {
                string jobDescription = textBox_Job_Description.Text;
                List<string> criteria = F_Criteria();
                bool allowOcr = _appSettings != null && _appSettings.EnableImagePdfOcrFallback;

                IProgress<BatchEvaluationProgress> progress = new Progress<BatchEvaluationProgress>(delegate(BatchEvaluationProgress p)
                {
                    if (InvokeRequired)
                    {
                        if (IsHandleCreated && !IsDisposed && !Disposing)
                            BeginInvoke((Action)(() => UpdateMatrixProgress(p)));
                        return;
                    }
                    UpdateMatrixProgress(p);
                });

                void UpdateMatrixProgress(BatchEvaluationProgress p)
                {
                    if (!acceptProgress || IsDisposed || Disposing || p == null || token.IsCancellationRequested
                        || !ReferenceEquals(_matrixCts, matrixCancellation) || button_Build_Matrix.Enabled)
                    {
                        return;
                    }
                    int total = Math.Max(1, p.TotalCount);
                    int pct = Math.Max(5, Math.Min(100, (int)Math.Round(100.0 * p.CompletedCount / total)));
                    progressBar_Main.Value = pct;
                    label_Matrix_Progress.Text = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}/{1}: {2}",
                        p.CompletedCount,
                        p.TotalCount,
                        p.CurrentCandidate ?? string.Empty);
                }

                CandidateComparisonMatrix matrix = await C_Candidate_Comparison.EvaluateBatchAsync(
                    _recruiterAgent,
                    Core_Path,
                    targetFiles,
                    jobDescription,
                    criteria,
                    allowOcr,
                    progress,
                    token);

                acceptProgress = false;
                _lastMatrix = matrix;
                F_Populate_Matrix_Grid();
                F_Apply_Matrix_Cell_Styles();

                button_Export_Matrix_Html.Enabled = true;
                button_Export_Matrix_Pdf.Enabled = true;

                int diffCount = matrix.Rows.Count(r => r != null && r.HasDifference);
                int skippedPdfCount = matrix.Candidates.Count(c => c != null && c.IsImageOnlyPdfSkipped);

                label_Matrix_Progress.Text = T("Completed (") + matrix.Candidates.Count.ToString(CultureInfo.InvariantCulture) + T(" candidates)");
                label_Matrix_Summary.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    T("{0} candidates · {1} criteria · {2} differing"),
                    matrix.Candidates.Count,
                    matrix.Rows.Count,
                    diffCount);

                if (dataGridView_Matrix.Rows.Count > 0 && dataGridView_Matrix.Columns.Count > 2)
                {
                    dataGridView_Matrix.CurrentCell = dataGridView_Matrix.Rows[0].Cells[2];
                    F_Inspect_Matrix_Cell(0, 2);
                }

                if (skippedPdfCount > 0)
                {
                    toastBanner_Main.ShowToast(
                        T("Matrix built (") + skippedPdfCount.ToString(CultureInfo.InvariantCulture) + T(" image-only PDF skipped; OCR off)."),
                        "warning",
                        5000);
                }
                else
                {
                    toastBanner_Main.ShowToast(
                        T("Comparison matrix ready for ") + matrix.Candidates.Count.ToString(CultureInfo.InvariantCulture) + T(" candidate(s)."),
                        "success",
                        4000);
                }
                label_Status_Message.Text = label_Matrix_Summary.Text;
            }
            catch (OperationCanceledException)
            {
                acceptProgress = false;
                label_Matrix_Progress.Text = T("Canceled");
                label_Status_Message.Text = T("Comparison matrix canceled.");
                toastBanner_Main.ShowToast(T("Comparison matrix evaluation was canceled."), "info", 3000);
            }
            catch (Exception ex)
            {
                acceptProgress = false;
                C_App.F_Log_Error("F_Button_Build_Matrix_Click", ex);
                label_Matrix_Progress.Text = T("Failed");
                toastBanner_Main.ShowToast(T("Comparison matrix failed: ") + ex.Message, "error", 5500);
            }
            finally
            {
                progressBar_Main.Value = 0;
                button_Cancel_Matrix.Enabled = false;
                button_Build_Matrix.Enabled = !string.IsNullOrWhiteSpace(Core_Path) && Resume_Names.Count > 0;
            }
        }

        private void F_Button_Cancel_Matrix_Click(object p_sender, EventArgs p_e)
        {
            if (_matrixCts != null && !_matrixCts.IsCancellationRequested)
            {
                _matrixCts.Cancel();
                button_Cancel_Matrix.Enabled = false;
                label_Matrix_Progress.Text = T("Canceling...");
            }
        }

        private void F_Populate_Matrix_Grid()
        {
            dataGridView_Matrix.Columns.Clear();
            dataGridView_Matrix.Rows.Clear();

            if (_lastMatrix == null)
            {
                return;
            }

            DataGridViewTextBoxColumn critCol = new DataGridViewTextBoxColumn();
            critCol.Name = "col_Criterion";
            critCol.HeaderText = T("Criterion");
            critCol.SortMode = DataGridViewColumnSortMode.NotSortable;
            critCol.FillWeight = 130f;
            dataGridView_Matrix.Columns.Add(critCol);

            DataGridViewTextBoxColumn weightCol = new DataGridViewTextBoxColumn();
            weightCol.Name = "col_Weight";
            weightCol.HeaderText = T("Weight");
            weightCol.SortMode = DataGridViewColumnSortMode.NotSortable;
            weightCol.FillWeight = 65f;
            dataGridView_Matrix.Columns.Add(weightCol);

            List<CandidateEvaluationReport> candidates = _lastMatrix.Candidates ?? new List<CandidateEvaluationReport>();
            for (int c = 0; c < candidates.Count; c++)
            {
                CandidateEvaluationReport cand = candidates[c];
                DataGridViewTextBoxColumn candCol = new DataGridViewTextBoxColumn();
                candCol.Name = "col_Candidate_" + c.ToString(CultureInfo.InvariantCulture);
                candCol.HeaderText = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} ({1}/100 · {2})",
                    cand.CandidateName ?? T("Candidate"),
                    cand.Score,
                    T(cand.Decision ?? "Reject"));
                candCol.SortMode = DataGridViewColumnSortMode.NotSortable;
                candCol.FillWeight = 100f;
                dataGridView_Matrix.Columns.Add(candCol);
            }

            List<CriterionMatrixRow> rows = _lastMatrix.Rows ?? new List<CriterionMatrixRow>();
            for (int r = 0; r < rows.Count; r++)
            {
                CriterionMatrixRow row = rows[r];
                int gridRowIdx = dataGridView_Matrix.Rows.Add();
                DataGridViewRow gridRow = dataGridView_Matrix.Rows[gridRowIdx];
                gridRow.Tag = row;

                gridRow.Cells[0].Value = row.CriterionName ?? string.Empty;
                gridRow.Cells[1].Value = row.Weight.ToString(CultureInfo.InvariantCulture) + "%"
                    + (row.IsMandatory ? T(" · Mandatory") : string.Empty);

                for (int c = 0; c < candidates.Count; c++)
                {
                    CandidateMatrixCell cell = (row.Cells != null && c < row.Cells.Count) ? row.Cells[c] : null;
                    DataGridViewCell gridCell = gridRow.Cells[c + 2];
                    gridCell.Tag = cell;
                    gridCell.Value = F_Format_Matrix_Cell_Text(cell);
                }
            }
        }

        private string F_Format_Matrix_Cell_Text(CandidateMatrixCell cell)
        {
            if (cell == null)
            {
                return T("Missing");
            }

            string status = cell.Status ?? "Missing";
            if (string.Equals(status, "Skipped", StringComparison.OrdinalIgnoreCase))
            {
                return T("Skipped (Image PDF)");
            }
            if (string.Equals(status, "Missing", StringComparison.OrdinalIgnoreCase))
            {
                return T("Missing");
            }
            return T(status) + (cell.QuoteVerified ? T(" [Verified]") : T(" [Unverified]"));
        }

        private void F_Apply_Matrix_Cell_Styles()
        {
            if (_lastMatrix == null || dataGridView_Matrix.Rows.Count == 0)
            {
                return;
            }

            bool highlightDiff = checkBox_Highlight_Diff.Checked;
            for (int r = 0; r < dataGridView_Matrix.Rows.Count; r++)
            {
                DataGridViewRow gridRow = dataGridView_Matrix.Rows[r];
                CriterionMatrixRow modelRow = gridRow.Tag as CriterionMatrixRow;
                bool isDiff = highlightDiff && modelRow != null && modelRow.HasDifference;

                Color defaultRowBg = (r % 2 == 1)
                    ? dataGridView_Matrix.AlternatingRowsDefaultCellStyle.BackColor
                    : dataGridView_Matrix.DefaultCellStyle.BackColor;

                gridRow.Cells[0].Style.BackColor = isDiff ? C_Theme.WarningBg : defaultRowBg;
                gridRow.Cells[0].Style.ForeColor = isDiff ? C_Theme.WarningFg : C_Theme.TextPrimary;
                gridRow.Cells[0].Style.Font = isDiff
                    ? new Font("Segoe UI Semibold", 9.2F, FontStyle.Bold)
                    : dataGridView_Matrix.DefaultCellStyle.Font;

                string weightText = modelRow != null
                    ? (modelRow.Weight.ToString(CultureInfo.InvariantCulture) + "%"
                        + (modelRow.IsMandatory ? T(" · Mandatory") : string.Empty)
                        + (isDiff ? T(" · DIFF") : string.Empty))
                    : string.Empty;
                gridRow.Cells[1].Value = weightText;
                gridRow.Cells[1].Style.BackColor = isDiff ? C_Theme.WarningBg : defaultRowBg;
                gridRow.Cells[1].Style.ForeColor = isDiff ? C_Theme.WarningFg : C_Theme.TextSecondary;

                for (int c = 2; c < gridRow.Cells.Count; c++)
                {
                    DataGridViewCell gridCell = gridRow.Cells[c];
                    CandidateMatrixCell cell = gridCell.Tag as CandidateMatrixCell;
                    string status = cell != null ? (cell.Status ?? "Missing") : "Missing";

                    Color fg;
                    Color bg;
                    if (string.Equals(status, "Matched", StringComparison.OrdinalIgnoreCase))
                    {
                        fg = C_Theme.SuccessFg;
                        bg = isDiff ? C_Theme.WarningBg : C_Theme.SuccessBg;
                    }
                    else if (string.Equals(status, "Partial", StringComparison.OrdinalIgnoreCase))
                    {
                        fg = C_Theme.AccentPrimary;
                        bg = isDiff ? C_Theme.WarningBg : C_Theme.AccentSoft;
                    }
                    else
                    {
                        fg = C_Theme.DangerFg;
                        bg = isDiff ? C_Theme.WarningBg : C_Theme.DangerBg;
                    }

                    gridCell.Style.BackColor = bg;
                    gridCell.Style.ForeColor = fg;
                }
            }
        }

        private void F_DataGridView_Matrix_CellClick(object p_sender, DataGridViewCellEventArgs p_e)
        {
            if (p_e.RowIndex >= 0 && p_e.ColumnIndex >= 0)
            {
                F_Inspect_Matrix_Cell(p_e.RowIndex, p_e.ColumnIndex);
            }
        }

        private void F_DataGridView_Matrix_SelectionChanged(object p_sender, EventArgs p_e)
        {
            if (dataGridView_Matrix.CurrentCell != null)
            {
                F_Inspect_Matrix_Cell(dataGridView_Matrix.CurrentCell.RowIndex, dataGridView_Matrix.CurrentCell.ColumnIndex);
            }
        }

        private void F_Inspect_Matrix_Cell(int rowIndex, int colIndex)
        {
            if (_lastMatrix == null || rowIndex < 0 || rowIndex >= _lastMatrix.Rows.Count)
            {
                return;
            }

            CriterionMatrixRow row = _lastMatrix.Rows[rowIndex];
            if (row == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                T("Criterion: {0}  |  Weight: {1}%{2}{3}{4}"),
                row.CriterionName,
                row.Weight,
                row.IsMandatory ? T("  |  Mandatory") : string.Empty,
                row.HasDifference ? T("  |  DIFFERENCE DETECTED") : string.Empty,
                Environment.NewLine);
            sb.AppendLine(new string('-', 72));

            int candidateIndex = colIndex - 2;
            if (candidateIndex >= 0 && candidateIndex < _lastMatrix.Candidates.Count)
            {
                CandidateEvaluationReport candidate = _lastMatrix.Candidates[candidateIndex];
                CandidateMatrixCell cell = (row.Cells != null && candidateIndex < row.Cells.Count) ? row.Cells[candidateIndex] : null;

                sb.AppendFormat(
                    CultureInfo.InvariantCulture,
                    T("Candidate: {0}  ({1}/100 · {2}){3}"),
                    candidate.CandidateName ?? T("Unknown"),
                    candidate.Score,
                    T(candidate.Decision ?? "Reject"),
                    Environment.NewLine);

                if (cell != null)
                {
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        T("Status: {0}  |  Quote Verification: {1}{2}{2}"),
                        T(cell.Status ?? "Missing"),
                        cell.QuoteVerified ? T("VERIFIED VERBATIM IN PDF") : T("None / Unverified"),
                        Environment.NewLine);

                    sb.AppendLine(T("Verified Quote:"));
                    sb.AppendLine(string.IsNullOrWhiteSpace(cell.Quote) ? T("  (No verbatim quote captured for this criterion.)") : "  \"" + cell.Quote.Trim() + "\"");
                    sb.AppendLine();

                    if (!string.IsNullOrWhiteSpace(cell.Rationale))
                    {
                        sb.AppendLine(T("Rationale:"));
                        sb.AppendLine("  " + cell.Rationale.Trim());
                        sb.AppendLine();
                    }
                }

                // Append targeted interview questions for this criterion (or all candidate questions as context)
                List<InterviewQuestion> questions = candidate.InterviewQuestions ?? new List<InterviewQuestion>();
                List<InterviewQuestion> matchingQuestions = questions
                    .Where(q => q != null && string.Equals((q.TargetCriterion ?? string.Empty).Trim(), (row.CriterionName ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (matchingQuestions.Count > 0)
                {
                    sb.AppendLine(T("Targeted Interview Question(s) for This Criterion:"));
                    for (int i = 0; i < matchingQuestions.Count; i++)
                    {
                        InterviewQuestion q = matchingQuestions[i];
                        sb.AppendFormat(CultureInfo.InvariantCulture, "  • [{0}] {1}{2}", T(q.GapType ?? "Gap"), q.Question, Environment.NewLine);
                        if (!string.IsNullOrWhiteSpace(q.WhatToListenFor))
                        {
                            sb.AppendLine(T("    What to listen for: ") + q.WhatToListenFor);
                        }
                    }
                }
                else if (questions.Count > 0)
                {
                    sb.AppendLine(T("Candidate Interview Focus (Top Questions):"));
                    for (int i = 0; i < Math.Min(3, questions.Count); i++)
                    {
                        InterviewQuestion q = questions[i];
                        sb.AppendFormat(CultureInfo.InvariantCulture, "  • [{0} - {1}] {2}{3}", q.TargetCriterion, T(q.GapType), q.Question, Environment.NewLine);
                        if (!string.IsNullOrWhiteSpace(q.WhatToListenFor))
                        {
                            sb.AppendLine(T("    What to listen for: ") + q.WhatToListenFor);
                        }
                    }
                }
                else
                {
                    sb.AppendLine(T("Targeted Interview Question: All criteria verified — probe system design & ownership depth."));
                }
            }
            else
            {
                // Criterion column selected: summarize all candidates for this criterion
                for (int i = 0; i < _lastMatrix.Candidates.Count; i++)
                {
                    CandidateEvaluationReport c = _lastMatrix.Candidates[i];
                    CandidateMatrixCell cell = (row.Cells != null && i < row.Cells.Count) ? row.Cells[i] : null;
                    string status = cell != null ? cell.Status : "Missing";
                    string quotePreview = (cell != null && !string.IsNullOrWhiteSpace(cell.Quote))
                        ? "\"" + cell.Quote.Trim() + "\""
                        : T("(no quote)");
                    sb.AppendFormat(
                        CultureInfo.InvariantCulture,
                        "• {0} ({1}/100): {2} {3} — {4}{5}",
                        c.CandidateName,
                        c.Score,
                        T(status),
                        (cell != null && cell.QuoteVerified) ? T("[Verified]") : string.Empty,
                        quotePreview,
                        Environment.NewLine);
                }
            }

            richTextBox_Matrix_Inspector.Text = sb.ToString();
        }

        private void F_CheckBox_Highlight_Diff_CheckedChanged(object p_sender, EventArgs p_e)
        {
            if (!_isUpdatingControlsFromSettings && _lastMatrix != null)
            {
                F_Apply_Matrix_Cell_Styles();
            }
        }

        private void F_Button_Export_Matrix_Html_Click(object p_sender, EventArgs p_e)
        {
            if (_lastMatrix == null)
            {
                toastBanner_Main.ShowToast(T("Build a comparison matrix first before exporting."), "warning", 3500);
                return;
            }

            saveFileDialog_Matrix.Filter = T("HTML5 Scorecard (*.html)|*.html");
            saveFileDialog_Matrix.FileName = "candidate_comparison_scorecard";
            if (saveFileDialog_Matrix.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    string html = C_Scorecard_Exporter.ExportComparisonHtml(_lastMatrix, checkBox_Highlight_Diff.Checked);
                    File.WriteAllText(saveFileDialog_Matrix.FileName, html, new UTF8Encoding(false));
                    toastBanner_Main.ShowToast(T("Comparison HTML scorecard exported: ") + Path.GetFileName(saveFileDialog_Matrix.FileName), "success", 4000);
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Button_Export_Matrix_Html_Click", ex);
                    toastBanner_Main.ShowToast(T("Could not export HTML scorecard: ") + ex.Message, "error", 5500);
                }
            }
        }

        private void F_Button_Export_Matrix_Pdf_Click(object p_sender, EventArgs p_e)
        {
            if (_lastMatrix == null)
            {
                toastBanner_Main.ShowToast(T("Build a comparison matrix first before exporting."), "warning", 3500);
                return;
            }

            saveFileDialog_Matrix.Filter = T("PDF Hiring Report (*.pdf)|*.pdf");
            saveFileDialog_Matrix.FileName = "candidate_comparison_report";
            if (saveFileDialog_Matrix.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    C_Scorecard_Exporter.ExportComparisonPdf(_lastMatrix, saveFileDialog_Matrix.FileName, checkBox_Highlight_Diff.Checked);
                    toastBanner_Main.ShowToast(T("Comparison PDF report exported: ") + Path.GetFileName(saveFileDialog_Matrix.FileName), "success", 4000);
                }
                catch (Exception ex)
                {
                    C_App.F_Log_Error("F_Button_Export_Matrix_Pdf_Click", ex);
                    toastBanner_Main.ShowToast(T("Could not export PDF report: ") + ex.Message, "error", 5500);
                }
            }
        }
        #endregion

        #region KEYBOARD SHORTCUTS & DRAG-AND-DROP
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.O)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                F_Tool_Strip_Menu_Item_Open_Click(this, EventArgs.Empty);
                return;
            }

            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                F_Button_Sort_Click(this, EventArgs.Empty);
                return;
            }

            if (e.Control && e.KeyCode == Keys.E)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                F_Button_Top_Ai_Audit_Click(this, EventArgs.Empty);
                return;
            }

            if (e.Control && e.KeyCode == Keys.M)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                F_Button_Top_Compare_Click(this, EventArgs.Empty);
                return;
            }

            if (e.Control && e.KeyCode == Keys.Oemcomma)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                F_Open_Settings_Click(this, EventArgs.Empty);
                return;
            }

            base.OnKeyDown(e);
        }

        private void F_Workspace_DragEnter(object p_sender, DragEventArgs p_e)
        {
            if (p_e.Data != null && p_e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                p_e.Effect = DragDropEffects.Copy;
                if (!_isDropHover)
                {
                    _isDropHover = true;
                    panel_DropZone.Invalidate();
                }
            }
            else
            {
                p_e.Effect = DragDropEffects.None;
            }
        }

        private void F_Workspace_DragLeave(object p_sender, EventArgs p_e)
        {
            if (_isDropHover)
            {
                _isDropHover = false;
                panel_DropZone.Invalidate();
            }
        }

        private void F_Workspace_DragDrop(object p_sender, DragEventArgs p_e)
        {
            _isDropHover = false;
            panel_DropZone.Invalidate();

            if (p_e.Data == null || !p_e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                return;
            }

            string[] dropped = p_e.Data.GetData(DataFormats.FileDrop) as string[];
            if (dropped == null || dropped.Length == 0)
            {
                return;
            }

            string targetFolder = null;
            for (int i = 0; i < dropped.Length; i++)
            {
                string item = dropped[i];
                if (string.IsNullOrWhiteSpace(item))
                {
                    continue;
                }

                if (Directory.Exists(item))
                {
                    targetFolder = item;
                    break;
                }

                if (File.Exists(item) && item.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    targetFolder = Path.GetDirectoryName(item);
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(targetFolder) || !F_Open_Resume_Folder(targetFolder))
            {
                toastBanner_Main.ShowToast(T("No PDF files found in the dropped folder or selection."), "warning", 4500);
            }
        }
        #endregion

        #region UI EVENT HANDLERS & MENUS
        private void F_Analyser_Load(object p_sender, EventArgs p_e)
        {
            F_Form_Clear(p_sender, p_e);
        }

        private void F_Analyser_Resize(object p_sender, EventArgs p_e)
        {
            CenterWelcomeCard();
        }

        private void F_Analyser_Form_Closing(object p_sender, FormClosingEventArgs p_e)
        {
            if (_agentCts != null)
            {
                _agentCts.Cancel();
                _agentCts.Dispose();
                _agentCts = null;
            }
            if (_matrixCts != null)
            {
                _matrixCts.Cancel();
                _matrixCts.Dispose();
                _matrixCts = null;
            }
        }

        private void F_Form_Clear(object p_sender, EventArgs p_e)
        {
            Core_Path = null;
            Resume_Names.Clear();
            Data_Table = null;
            No_Keywords_Table = null;
            _lastAgentReport = null;
            _lastMatrix = null;
            _lastUnreadableFiles.Clear();
            _lastFilesWithoutText.Clear();
            _lastOcrFiles.Clear();

            badge_Skipped_Files.Visible = false;
            badge_Pdf_Count.SetBadge(T("0 PDFs"), "neutral");
            label_Folder_Path.Text = T("Drop folder or PDFs here...");
            label_Folder_Summary.Text = T("No folder");
            label_Status_Message.Text = T("Welcome to CV Analyser. Open or drop a folder of PDF resumes to begin.");
            progressBar_Main.Value = 0;

            textBox_Keyword.Text = string.Empty;
            textBox_Folder_Name.Text = string.Empty;
            textBox_Filter_Candidates.Text = string.Empty;
            textBox_Job_Description.Text = string.Empty;
            richTextBox_Agent_Report.Text = string.Empty;
            richTextBox_Matrix_Inspector.Text = T("Select any cell in the comparison matrix above to inspect the verified verbatim CV quote, rationale, and targeted interview question.");

            radioButton_False.Checked = true;
            radioButton_True.Checked = false;

            listBox_Keywords.DataSource = null;
            listBox_Keywords.Items.Clear();
            F_Update_Keywords_Ui_State();

            listBox_Mismatched_Keywords.DataSource = null;
            listBox_Mismatched_Keywords.Items.Clear();

            listBox_Mathces_Keywords.DataSource = null;
            listBox_Mathces_Keywords.Items.Clear();

            dataGridView_Resumes.DataSource = null;
            dataGridView_Resumes.Rows.Clear();
            dataGridView_Matrix.Columns.Clear();
            dataGridView_Matrix.Rows.Clear();

            button_CV1_Open.Enabled = false;
            button_CV2_Open.Enabled = false;
            button_CV3_Open.Enabled = false;
            button_CV_Open.Enabled = false;
            button_Go_Ai_Audit.Enabled = false;
            button_Save.Enabled = false;
            button_Agentic_Evaluate.Enabled = false;
            button_Cancel_Agentic.Enabled = false;
            button_Export_Agent_Report.Enabled = false;
            button_Build_Matrix.Enabled = false;
            button_Cancel_Matrix.Enabled = false;
            button_Export_Matrix_Html.Enabled = false;
            button_Export_Matrix_Pdf.Enabled = false;
            button_Sort.Enabled = true;
            button_Top_Rank.Enabled = true;

            label_CV1_Score.Text = T("Score: —");
            label_CV2_Score.Text = T("Score: —");
            label_CV3_Score.Text = T("Score: —");
            label_CV1_Name.Text = "—";
            label_CV2_Name.Text = "—";
            label_CV3_Name.Text = "—";
            label_CV_Name.Text = T("Select a candidate row");
            label_CV_Score.Text = T("Score: —");
            label_Matches_Num.Text = "0";
            label_Checked_CVs_Num.Text = "0";
            label_Eliminated_CVs_Num.Text = "0";
            label_Mismatched_Keywords_Num.Text = "0";
            label_Top_Score_Num.Text = "—";
            label_Top_Candidate_Sub.Text = T("Run ranking to score");
            label_Filter_Count.Text = T("0 shown");
            label_Audit_Selected_Cv.Text = T("Candidate: —");
            label_Matrix_Progress.Text = T("Ready");
            label_Matrix_Summary.Text = T("Click Build Matrix to compare top candidates");

            badge_Audit_Decision.SetBadge(T("Not Evaluated"), "neutral");
            badge_Audit_Score.SetBadge("— / 100", "neutral");
            badge_Audit_Security.Visible = false;

            card_Welcome.Visible = true;
            label_Welcome_Title.Text = T("Drop a Resume Folder to Begin");
            label_Welcome_Subtitle.Text = T("Drag and drop a folder or PDF resumes anywhere here, then add screening criteria and press F5 to rank candidates.");
            tlp_Ranked_Workspace.Visible = true;
            tabControl_Steps.SelectedTab = step_Cvs;
            tabControl_Workspace.SelectedTab = tabPage_Ranked;
            CenterWelcomeCard();
            F_Update_Policy_And_Mode_Badges();
        }

        private void F_Form_Exit(object p_sender, EventArgs p_e)
        {
            Application.Exit();
        }

        private void F_Tool_Strip_Menu_Item_Open_Click(object p_sender, EventArgs p_e)
        {
            if (folderBrowserDialog_Open.ShowDialog(this) == DialogResult.OK)
            {
                if (!F_Open_Resume_Folder(folderBrowserDialog_Open.SelectedPath))
                {
                    toastBanner_Main.ShowToast(T("No PDF files were found in the selected folder."), "warning", 4500);
                }
            }
        }

        private void F_Tool_Strip_Menu_Item_Save_Click(object p_sender, EventArgs p_e)
        {
            F_Save_Result();
        }

        private void F_Open_Settings_Click(object p_sender, EventArgs p_e)
        {
            using (C_Settings_Dialog dialog = new C_Settings_Dialog(_appSettings, _uiText))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.UpdatedSettings != null)
                {
                    _appSettings = dialog.UpdatedSettings;
                    C_Theme.SetThemeMode(_appSettings.ThemeMode);
                    ApplySettingsToControls();
                    SyncToolbarTheme();
                    ApplyThemeAndIcons();
                    string message = _uiText.LanguageCode == _appSettings.LanguageCode
                        ? T("Settings saved.")
                        : T("Settings saved. Restart CV Analyser to change the interface language.");
                    toastBanner_Main.ShowToast(message, "success", 4500);
                }
            }
        }

        private void F_Button_Top_Ai_Audit_Click(object p_sender, EventArgs p_e)
        {
            tabControl_Steps.SelectedTab = step_Results;
            tabControl_Workspace.SelectedTab = tabPage_Agentic;
            string target = F_Resolve_Target_Cv_Name();
            if (!string.IsNullOrWhiteSpace(target))
            {
                label_Audit_Selected_Cv.Text = T("Candidate: ") + Path.GetFileNameWithoutExtension(target);
                if (!button_Cancel_Agentic.Enabled)
                {
                    F_Button_Agentic_Evaluate_Click(p_sender, p_e);
                }
            }
            else
            {
                toastBanner_Main.ShowToast(T("Open a resume folder first to run an Agentic Audit."), "warning", 3500);
            }
        }

        private void F_Button_Top_Compare_Click(object p_sender, EventArgs p_e)
        {
            tabControl_Steps.SelectedTab = step_Comparison;
            if (!string.IsNullOrWhiteSpace(Core_Path) && Resume_Names.Count > 0 && !button_Cancel_Matrix.Enabled)
            {
                F_Button_Build_Matrix_Click(p_sender, p_e);
            }
            else if (string.IsNullOrWhiteSpace(Core_Path))
            {
                toastBanner_Main.ShowToast(T("Open a resume folder first to build a comparison matrix."), "warning", 3500);
            }
        }

        private void F_Button_Menu_File_Click(object p_sender, EventArgs p_e)
        {
            contextMenuStrip_File.Show(button_Menu_File, new Point(0, button_Menu_File.Height));
        }

        private void F_Button_Menu_Help_Click(object p_sender, EventArgs p_e)
        {
            contextMenuStrip_Help.Show(button_Menu_Help, new Point(0, button_Menu_Help.Height));
        }

        private void F_MenuItem_Help_Started_Click(object p_sender, EventArgs p_e)
        {
            MessageBox.Show(
                this,
                T("1. Open or drag-and-drop a folder containing candidate PDF resumes (Ctrl+O).\n") +
                T("2. Add screening keywords (single or comma/semicolon/newline separated) or click preset tags.\n") +
                T("3. Press F5 or click 'Rank Candidates' to compute deterministic ATS match scores.\n") +
                T("4. Switch to 'Agentic Gemini 3.8 Audit' (Ctrl+E) for verbatim quote verification and interview questions, or 'Comparison Matrix' (Ctrl+M) to compare top candidates side-by-side."),
                T("Getting Started — CV Analyser"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void F_MenuItem_Help_Tips_Click(object p_sender, EventArgs p_e)
        {
            MessageBox.Show(
                this,
                T("Keyboard Shortcuts:\n") +
                T("  • Ctrl+O : Open resume folder\n") +
                T("  • F5     : Rank candidates\n") +
                T("  • Ctrl+E : Run Agentic Gemini 3.8 Audit\n") +
                T("  • Ctrl+M : Build Comparison Matrix\n") +
                T("  • Ctrl+, : Open Settings & Session API Key\n") +
                T("  • Delete : Remove selected screening criteria\n\n") +
                T("ATS Policy:\n") +
                T("  Image-only PDFs lack selectable text and are flagged without OCR by default. Enable experimental Gemini OCR fallback in Settings only when reviewing scanned legacy CVs."),
                T("Shortcuts & ATS Tips"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void F_MenuItem_Help_About_Click(object p_sender, EventArgs p_e)
        {
            MessageBox.Show(
                this,
                C_Constants.APP_NAME + " v" + C_Constants.APP_VERSION + "\n\n" +
                T("ATS-safe PDF resume ranking, Gemini 3.8 Flash 4-stage verbatim evidence auditing, and recruiter committee scorecard export."),
                T("About ") + C_Constants.APP_NAME,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void F_Tool_Strip_Menu_Item_Feedback_Click(object p_sender, EventArgs p_e)
        {
            C_App.F_Browser_Start("https://forms.gle/g5EeNw6S2DhqqVAY9");
        }

        private void F_Tool_Strip_Menu_Item_Support_Click(object p_sender, EventArgs p_e)
        {
            C_App.F_Browser_Start("https://github.com/beydah");
        }

        private void F_Badge_Skipped_Files_Click(object p_sender, EventArgs p_e)
        {
            List<string> lines = new List<string>();
            if (_lastUnreadableFiles.Count > 0)
            {
                lines.Add(T("Unreadable PDFs: ") + string.Join(", ", _lastUnreadableFiles));
            }
            if (_lastFilesWithoutText.Count > 0)
            {
                lines.Add(T("Image-only / No selectable text: ") + string.Join(", ", _lastFilesWithoutText));
            }
            if (lines.Count > 0)
            {
                toastBanner_Main.ShowToast(string.Join("  |  ", lines), "warning", 8000);
            }
        }

        private void F_Text_Box_Keyword_Key_Down(object p_sender, KeyEventArgs p_e)
        {
            if (p_e.KeyCode == Keys.Enter)
            {
                p_e.Handled = true;
                p_e.SuppressKeyPress = true;
                F_Keywords_Add(p_sender, p_e);
            }
        }

        private void F_ListBox_Keywords_Key_Down(object p_sender, KeyEventArgs p_e)
        {
            if (p_e.KeyCode == Keys.Delete)
            {
                p_e.Handled = true;
                F_Button_Delete_Click(p_sender, p_e);
            }
        }

        private void F_ListBox_Keywords_Selection_Changed(object p_sender, EventArgs p_e)
        {
            F_Update_Keywords_Ui_State();
        }

        private void F_Button_Delete_Click(object p_sender, EventArgs p_e)
        {
            if (listBox_Keywords.SelectedIndices.Count == 0)
            {
                return;
            }

            List<int> indices = new List<int>();
            foreach (int idx in listBox_Keywords.SelectedIndices)
            {
                indices.Add(idx);
            }
            indices.Sort();
            for (int i = indices.Count - 1; i >= 0; i--)
            {
                listBox_Keywords.Items.RemoveAt(indices[i]);
            }

            F_Update_Keywords_Ui_State();
        }

        private void F_Button_Clear_Keywords_Click(object p_sender, EventArgs p_e)
        {
            listBox_Keywords.Items.Clear();
            F_Update_Keywords_Ui_State();
            toastBanner_Main.ShowToast(T("Cleared all screening criteria."), "info", 2500);
        }

        private void F_TrackBar_Limit_Value_Changed(object p_sender, EventArgs p_e)
        {
            F_Update_Limit_Label();
        }

        private void F_Progress_Step(int p_step)
        {
            int value = p_step * 10;
            if (value >= 100)
            {
                progressBar_Main.Value = 0;
            }
            else
            {
                progressBar_Main.Value = Math.Max(0, value);
            }
        }

        private void F_TextBox_Filter_Candidates_Text_Changed(object p_sender, EventArgs p_e)
        {
            F_Apply_Candidate_Filter();
        }

        private void F_Button_Clear_Filter_Click(object p_sender, EventArgs p_e)
        {
            textBox_Filter_Candidates.Text = string.Empty;
        }

        private void F_DataGridView_Resumes_DataBindingComplete(object p_sender, DataGridViewBindingCompleteEventArgs p_e)
        {
            if (dataGridView_Resumes.Columns.Contains("Que"))
            {
                DataGridViewColumn colQue = dataGridView_Resumes.Columns["Que"];
                colQue.HeaderText = "#";
                colQue.FillWeight = 16f;
                colQue.MinimumWidth = 42;
            }
            if (dataGridView_Resumes.Columns.Contains("Name"))
            {
                DataGridViewColumn colName = dataGridView_Resumes.Columns["Name"];
                colName.HeaderText = T("Candidate Resume");
                colName.FillWeight = 54f;
            }
            if (dataGridView_Resumes.Columns.Contains("Score"))
            {
                DataGridViewColumn colScore = dataGridView_Resumes.Columns["Score"];
                colScore.HeaderText = T("Match Score");
                colScore.FillWeight = 30f;
                colScore.MinimumWidth = 120;
            }
        }

        private void F_DataGridView_Resumes_CellDoubleClick(object p_sender, DataGridViewCellEventArgs p_e)
        {
            if (p_e.RowIndex >= 0)
            {
                F_Button_Cv_Open_Click(p_sender, EventArgs.Empty);
            }
        }

        private void F_Data_Grid_View_Resumes_Selection_Changed(object p_sender, EventArgs p_e)
        {
            bool hasSelection = dataGridView_Resumes.SelectedRows.Count > 0
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Score"] != null
                && dataGridView_Resumes.SelectedRows[0].Cells["Score"].Value != null;

            button_CV_Open.Enabled = hasSelection;
            bool hasAnyCandidate = hasSelection || (Data_Table != null && Data_Table.Rows.Count > 0);
            button_Agentic_Evaluate.Enabled = hasAnyCandidate && !button_Cancel_Agentic.Enabled;
            button_Go_Ai_Audit.Enabled = hasAnyCandidate;
            button_Top_Ai_Audit.Enabled = hasAnyCandidate;

            if (hasSelection)
            {
                string cvName = dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
                int score;
                int.TryParse(dataGridView_Resumes.SelectedRows[0].Cells["Score"].Value.ToString(), out score);
                string[] keywords = C_Query_Resume.F_Select_Keywords(cvName).Split('\n');

                label_CV_Score.Text = T("Score: ") + score.ToString(CultureInfo.InvariantCulture) + "%";
                label_CV_Name.Text = cvName;
                List<string> matched = keywords.Where(x => !string.IsNullOrEmpty(x)).ToList();
                listBox_Mathces_Keywords.DataSource = matched;
                label_Matches_Num.Text = matched.Count.ToString(CultureInfo.InvariantCulture);

                if (!button_Cancel_Agentic.Enabled)
                {
                    label_Audit_Selected_Cv.Text = T("Candidate: ") + Path.GetFileNameWithoutExtension(cvName);
                }
            }
            else
            {
                label_CV_Name.Text = T("Select a candidate row");
                label_CV_Score.Text = T("Score: —");
                listBox_Mathces_Keywords.DataSource = null;
                label_Matches_Num.Text = "0";
            }
        }

        private void F_Button_Cv1_Open_Click(object p_sender, EventArgs p_e) { F_Open_Ranked_Cv(0); }
        private void F_Button_Cv2_Open_Click(object p_sender, EventArgs p_e) { F_Open_Ranked_Cv(1); }
        private void F_Button_Cv3_Open_Click(object p_sender, EventArgs p_e) { F_Open_Ranked_Cv(2); }

        private void F_Button_Cv_Open_Click(object p_sender, EventArgs p_e)
        {
            if (dataGridView_Resumes.SelectedRows.Count == 0
                || dataGridView_Resumes.SelectedRows[0].Cells["Name"] == null
                || dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value == null)
            {
                toastBanner_Main.ShowToast(T("Select a candidate row first."), "warning", 3000);
                return;
            }

            string cvName = dataGridView_Resumes.SelectedRows[0].Cells["Name"].Value.ToString();
            F_Open_Pdf_Safely(cvName);
        }

        private void F_Text_Box_Folder_Name_Text_Changed(object p_sender, EventArgs p_e)
        {
            if (!string.IsNullOrEmpty(textBox_Folder_Name.Text))
            {
                string text = textBox_Folder_Name.Text;
                string wrongChars = "\"*,<é!'^%&/()=?;>:£$½{[]}\\|@€₺¨~æß´`.#";
                char[] invalidFileChars = Path.GetInvalidFileNameChars();
                string sanitized = new string(text.Where(c => !wrongChars.Contains(c) && !invalidFileChars.Contains(c)).ToArray());

                if (!string.Equals(sanitized, text, StringComparison.Ordinal))
                {
                    textBox_Folder_Name.Text = sanitized;
                    textBox_Folder_Name.SelectionStart = textBox_Folder_Name.Text.Length;
                }
            }

            button_Save.Enabled = C_Path_Guard.IsSafeSubfolderName(textBox_Folder_Name.Text)
                && Data_Table != null && Data_Table.Rows.Count > 0;
        }

        private void F_Button_Save_Click(object p_sender, EventArgs p_e)
        {
            F_Save_Result();
        }
        #endregion

        #region CUSTOM PAINTING & HELPERS
        private void F_Panel_BottomBorder_Paint(object p_sender, PaintEventArgs p_e)
        {
            Control c = p_sender as Control;
            if (c == null)
            {
                return;
            }
            using (Pen pen = new Pen(C_Theme.BorderLine, 1f))
            {
                p_e.Graphics.DrawLine(pen, 0, c.Height - 1, c.Width, c.Height - 1);
            }
        }

        private void F_Panel_TopBorder_Paint(object p_sender, PaintEventArgs p_e)
        {
            Control c = p_sender as Control;
            if (c == null)
            {
                return;
            }
            using (Pen pen = new Pen(C_Theme.BorderLine, 1f))
            {
                p_e.Graphics.DrawLine(pen, 0, 0, c.Width, 0);
            }
        }

        private void F_Panel_DropZone_Paint(object p_sender, PaintEventArgs p_e)
        {
            Panel panel = p_sender as Panel;
            if (panel == null)
            {
                return;
            }
            Rectangle rect = new Rectangle(0, 0, Math.Max(1, panel.Width - 1), Math.Max(1, panel.Height - 1));
            Color borderColor = _isDropHover ? C_Theme.AccentPrimary : C_Theme.BorderLine;
            using (Pen pen = new Pen(borderColor, _isDropHover ? 1.8f : 1f))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                p_e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void F_TabControl_Workspace_DrawItem(object p_sender, DrawItemEventArgs p_e)
        {
            TabControl tc = p_sender as TabControl;
            if (tc == null || p_e.Index < 0 || p_e.Index >= tc.TabPages.Count)
            {
                return;
            }

            TabPage page = tc.TabPages[p_e.Index];
            bool selected = (p_e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color bg = selected ? C_Theme.SurfaceCard : C_Theme.SurfaceMuted;
            Color fg = selected ? C_Theme.TextPrimary : C_Theme.TextSecondary;

            using (SolidBrush bgBrush = new SolidBrush(bg))
            {
                p_e.Graphics.FillRectangle(bgBrush, p_e.Bounds);
            }

            if (selected)
            {
                using (SolidBrush accentBrush = new SolidBrush(C_Theme.AccentPrimary))
                {
                    float progress = tc == tabControl_Steps && _stepAnimationClock.IsRunning
                        ? Math.Min(1f, _stepAnimationClock.ElapsedMilliseconds / 150f) : 1f;
                    int width = Math.Max(1, (int)(p_e.Bounds.Width * progress));
                    p_e.Graphics.FillRectangle(accentBrush, p_e.Bounds.Left, p_e.Bounds.Bottom - 3, width, 3);
                }
            }

            using (Pen borderPen = new Pen(C_Theme.BorderLine, 1f))
            {
                p_e.Graphics.DrawRectangle(borderPen, p_e.Bounds.Left, p_e.Bounds.Top, p_e.Bounds.Width - 1, p_e.Bounds.Height - 1);
            }

            Font tabFont = selected
                ? new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
                : new Font("Segoe UI", 9.2F, FontStyle.Regular);

            TextRenderer.DrawText(
                p_e.Graphics,
                page.Text,
                tabFont,
                p_e.Bounds,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            if (tc.Focused && selected)
                ControlPaint.DrawFocusRectangle(p_e.Graphics, Rectangle.Inflate(p_e.Bounds, -5, -5), fg, bg);
            tabFont.Dispose();
        }

        private static string F_Get_Decision_Tone(string decision)
        {
            if (string.Equals(decision, "Strong Hire", StringComparison.OrdinalIgnoreCase))
            {
                return "success";
            }
            if (string.Equals(decision, "Hire", StringComparison.OrdinalIgnoreCase))
            {
                return "accent";
            }
            if (string.Equals(decision, "Hold", StringComparison.OrdinalIgnoreCase))
            {
                return "warning";
            }
            return "danger";
        }

        private static string F_Get_Score_Tone(int score)
        {
            if (score >= 75)
            {
                return "success";
            }
            if (score >= 45)
            {
                return "accent";
            }
            return "danger";
        }

        private static string F_Sanitize_Filename(string baseName, string fallback)
        {
            if (string.IsNullOrWhiteSpace(baseName))
            {
                return fallback;
            }
            char[] invalid = Path.GetInvalidFileNameChars();
            string cleaned = new string(baseName.Where(c => !invalid.Contains(c)).ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? fallback : cleaned;
        }
        #endregion

        #region NESTED MENU RENDERER
        private sealed class C_Zinc_Menu_Renderer : ToolStripProfessionalRenderer
        {
            public C_Zinc_Menu_Renderer()
                : base(new C_Zinc_Color_Table())
            {
                RoundedEdges = true;
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = C_Theme.TextPrimary;
                base.OnRenderItemText(e);
            }
        }

        private sealed class C_Zinc_Color_Table : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return C_Theme.SurfaceCard; } }
            public override Color MenuBorder { get { return C_Theme.BorderLine; } }
            public override Color MenuItemBorder { get { return C_Theme.BorderLine; } }
            public override Color MenuItemSelected { get { return C_Theme.AccentSoft; } }
            public override Color MenuItemSelectedGradientBegin { get { return C_Theme.AccentSoft; } }
            public override Color MenuItemSelectedGradientEnd { get { return C_Theme.AccentSoft; } }
            public override Color ImageMarginGradientBegin { get { return C_Theme.SurfaceMuted; } }
            public override Color ImageMarginGradientMiddle { get { return C_Theme.SurfaceMuted; } }
            public override Color ImageMarginGradientEnd { get { return C_Theme.SurfaceMuted; } }
            public override Color SeparatorDark { get { return C_Theme.BorderLine; } }
            public override Color SeparatorLight { get { return C_Theme.SurfaceCard; } }
        }
        #endregion
    }
    #endregion
}
