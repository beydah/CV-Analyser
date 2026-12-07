#region HEADER
// File: settings_dialog.cs
// Project: CV_Analyser
// Description: Modal Zinc-themed settings dialog for theme, OCR fallback, candidate limit, diff highlight, and session Gemini API key
#endregion

#region LIBRARIES
using System;
using System.Drawing;
using System.Windows.Forms;
using CV_Analyser.Backend.Core;
using CV_Analyser.Frontend.Atoms;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    /// <summary>
    /// Modal dialog allowing users to inspect and persist application preferences while keeping
    /// any session Gemini API key strictly in memory.
    /// </summary>
    public class C_Settings_Dialog : Form
    {
        #region FIELDS
        private readonly C_App_Settings _settings;
        private bool _apiKeyVisible;

        private C_Modern_Card card_Settings;
        private C_Badge_Pill badge_Api_Status;
        private ComboBox comboBox_Theme;
        private CheckBox checkBox_Ocr_Fallback;
        private Label label_Ocr_Warning;
        private NumericUpDown numericUpDown_Default_Limit;
        private CheckBox checkBox_Highlight_Diff;
        private TextBox textBox_Session_Api_Key;
        private PictureBox pictureBox_Api_Key_Eye;
        private Button button_Save;
        private Button button_Cancel;
        #endregion

        #region PROPERTIES
        public C_App_Settings UpdatedSettings { get; private set; }
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Initializes the settings dialog using the persisted settings.json values and current session API key.
        /// </summary>
        public C_Settings_Dialog()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes the settings dialog from the provided settings instance or loads from disk when null.
        /// </summary>
        public C_Settings_Dialog(C_App_Settings currentSettings)
        {
            _settings = currentSettings ?? C_App_Settings.Load();
            InitializeLayout();
            LoadValues();
            ApplyTheme();
        }
        #endregion

        #region UI SETUP
        private void InitializeLayout()
        {
            SuspendLayout();

            Text = "CV Analyser — Settings";
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 520);
            Font = new Font("Segoe UI", 9.5f);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(20);
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
            root.BackColor = Color.Transparent;

            // Header row
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.BackColor = Color.Transparent;

            Label titleLabel = new Label();
            titleLabel.Text = "Preferences & Session Security";
            titleLabel.Font = new Font("Segoe UI Semibold", 14.5f, FontStyle.Bold);
            titleLabel.Location = new Point(0, 0);
            titleLabel.AutoSize = true;

            Label subtitleLabel = new Label();
            subtitleLabel.Text = "Configure appearance, ATS-safe PDF parsing, matrix highlights, and your session Gemini key.";
            subtitleLabel.Font = new Font("Segoe UI", 9f);
            subtitleLabel.Tag = "muted";
            subtitleLabel.Location = new Point(0, 30);
            subtitleLabel.AutoSize = true;

            badge_Api_Status = new C_Badge_Pill();
            badge_Api_Status.Name = "badge_Api_Status";
            badge_Api_Status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badge_Api_Status.Location = new Point(350, 4);
            badge_Api_Status.SetBadge("Offline Mode", "warning");

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(badge_Api_Status);

            // Card container
            card_Settings = new C_Modern_Card();
            card_Settings.Dock = DockStyle.Fill;
            card_Settings.BorderRadius = 10;
            card_Settings.Padding = new Padding(20, 16, 20, 16);

            TableLayoutPanel formGrid = new TableLayoutPanel();
            formGrid.Dock = DockStyle.Fill;
            formGrid.BackColor = Color.Transparent;
            formGrid.ColumnCount = 2;
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            formGrid.RowCount = 7;
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Row 0: Theme
            Label themeLabel = CreateFieldLabel("Color Theme");
            comboBox_Theme = new ComboBox();
            comboBox_Theme.Name = "comboBox_Theme";
            comboBox_Theme.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Theme.Dock = DockStyle.Top;
            comboBox_Theme.Font = new Font("Segoe UI", 10f);
            comboBox_Theme.Items.Add("Light");
            comboBox_Theme.Items.Add("Dark");
            comboBox_Theme.TabIndex = 1;

            formGrid.Controls.Add(themeLabel, 0, 0);
            formGrid.Controls.Add(comboBox_Theme, 1, 0);

            // Row 1: Default candidate limit
            Label limitLabel = CreateFieldLabel("Default Candidate Limit");
            numericUpDown_Default_Limit = new NumericUpDown();
            numericUpDown_Default_Limit.Name = "numericUpDown_Default_Limit";
            numericUpDown_Default_Limit.Minimum = 1;
            numericUpDown_Default_Limit.Maximum = 500;
            numericUpDown_Default_Limit.Increment = 5;
            numericUpDown_Default_Limit.Dock = DockStyle.Top;
            numericUpDown_Default_Limit.Font = new Font("Segoe UI", 10f);
            numericUpDown_Default_Limit.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown_Default_Limit.TabIndex = 2;

            formGrid.Controls.Add(limitLabel, 0, 1);
            formGrid.Controls.Add(numericUpDown_Default_Limit, 1, 1);

            // Row 2: Highlight matrix differences
            checkBox_Highlight_Diff = new CheckBox();
            checkBox_Highlight_Diff.Name = "checkBox_Highlight_Diff";
            checkBox_Highlight_Diff.Text = "Highlight differences in candidate comparison matrix";
            checkBox_Highlight_Diff.Dock = DockStyle.Fill;
            checkBox_Highlight_Diff.Font = new Font("Segoe UI", 9.5f);
            checkBox_Highlight_Diff.Cursor = Cursors.Hand;
            checkBox_Highlight_Diff.TabIndex = 3;
            formGrid.Controls.Add(checkBox_Highlight_Diff, 0, 2);
            formGrid.SetColumnSpan(checkBox_Highlight_Diff, 2);

            // Row 3: OCR fallback checkbox (default false)
            checkBox_Ocr_Fallback = new CheckBox();
            checkBox_Ocr_Fallback.Name = "checkBox_Ocr_Fallback";
            checkBox_Ocr_Fallback.Text = "Enable image-only PDF OCR fallback (Experimental)";
            checkBox_Ocr_Fallback.Checked = false;
            checkBox_Ocr_Fallback.Dock = DockStyle.Fill;
            checkBox_Ocr_Fallback.Font = new Font("Segoe UI", 9.5f);
            checkBox_Ocr_Fallback.Cursor = Cursors.Hand;
            checkBox_Ocr_Fallback.TabIndex = 4;
            formGrid.Controls.Add(checkBox_Ocr_Fallback, 0, 3);
            formGrid.SetColumnSpan(checkBox_Ocr_Fallback, 2);

            // Row 4: ATS warning for OCR fallback
            label_Ocr_Warning = new Label();
            label_Ocr_Warning.Name = "label_Ocr_Warning";
            label_Ocr_Warning.Text = "ATS Warning: Image-only PDFs lack selectable text and often fail standard ATS parsers. Keep disabled unless evaluating scanned legacy resumes.";
            label_Ocr_Warning.Dock = DockStyle.Fill;
            label_Ocr_Warning.Font = new Font("Segoe UI", 8.5f);
            label_Ocr_Warning.Padding = new Padding(20, 0, 0, 4);
            formGrid.Controls.Add(label_Ocr_Warning, 0, 4);
            formGrid.SetColumnSpan(label_Ocr_Warning, 2);

            // Row 5: Session Gemini API key
            Label apiKeyLabel = CreateFieldLabel("Session Gemini API Key");
            TableLayoutPanel apiKeyPanel = new TableLayoutPanel();
            apiKeyPanel.BackColor = Color.Transparent;
            apiKeyPanel.Dock = DockStyle.Fill;
            apiKeyPanel.ColumnCount = 2;
            apiKeyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            apiKeyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32f));
            apiKeyPanel.RowCount = 1;
            apiKeyPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            textBox_Session_Api_Key = new TextBox();
            textBox_Session_Api_Key.Name = "textBox_Session_Api_Key";
            textBox_Session_Api_Key.UseSystemPasswordChar = true;
            textBox_Session_Api_Key.BorderStyle = BorderStyle.FixedSingle;
            textBox_Session_Api_Key.Dock = DockStyle.Top;
            textBox_Session_Api_Key.Font = new Font("Segoe UI", 10f);
            textBox_Session_Api_Key.TabIndex = 5;
            textBox_Session_Api_Key.TextChanged += OnSessionKeyChanged;

            pictureBox_Api_Key_Eye = new PictureBox();
            pictureBox_Api_Key_Eye.Name = "pictureBox_Api_Key_Eye";
            pictureBox_Api_Key_Eye.Cursor = Cursors.Hand;
            pictureBox_Api_Key_Eye.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_Api_Key_Eye.Dock = DockStyle.Top;
            pictureBox_Api_Key_Eye.Size = new Size(24, 24);
            pictureBox_Api_Key_Eye.Margin = new Padding(6, 2, 0, 0);
            pictureBox_Api_Key_Eye.Padding = new Padding(2);
            pictureBox_Api_Key_Eye.TabStop = false;
            pictureBox_Api_Key_Eye.Click += OnToggleApiKeyVisibility;

            apiKeyPanel.Controls.Add(textBox_Session_Api_Key, 0, 0);
            apiKeyPanel.Controls.Add(pictureBox_Api_Key_Eye, 1, 0);

            formGrid.Controls.Add(apiKeyLabel, 0, 5);
            formGrid.Controls.Add(apiKeyPanel, 1, 5);

            // Row 6: Session key privacy note
            Label sessionNote = new Label();
            sessionNote.Text = "Memory-only: the session API key is never written to settings.json or disk. Leave blank to use GEMINI_API_KEY env var or offline fallback.";
            sessionNote.Dock = DockStyle.Fill;
            sessionNote.Font = new Font("Segoe UI", 8.5f);
            sessionNote.Tag = "muted";
            sessionNote.Padding = new Padding(0, 4, 0, 0);
            formGrid.Controls.Add(sessionNote, 0, 6);
            formGrid.SetColumnSpan(sessionNote, 2);

            card_Settings.Controls.Add(formGrid);

            // Footer buttons
            FlowLayoutPanel footerPanel = new FlowLayoutPanel();
            footerPanel.Dock = DockStyle.Fill;
            footerPanel.FlowDirection = FlowDirection.RightToLeft;
            footerPanel.BackColor = Color.Transparent;
            footerPanel.Padding = new Padding(0, 10, 0, 0);

            button_Save = new Button();
            button_Save.Name = "button_Save";
            button_Save.Text = "Save Settings";
            button_Save.Tag = "primary";
            button_Save.DialogResult = DialogResult.OK;
            button_Save.Size = new Size(128, 36);
            button_Save.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            button_Save.Margin = new Padding(8, 0, 0, 0);
            button_Save.TabIndex = 6;
            button_Save.Click += OnSaveClick;

            button_Cancel = new Button();
            button_Cancel.Name = "button_Cancel";
            button_Cancel.Text = "Cancel";
            button_Cancel.Tag = "secondary";
            button_Cancel.DialogResult = DialogResult.Cancel;
            button_Cancel.Size = new Size(96, 36);
            button_Cancel.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            button_Cancel.Margin = new Padding(0);
            button_Cancel.TabIndex = 7;

            footerPanel.Controls.Add(button_Save);
            footerPanel.Controls.Add(button_Cancel);

            root.Controls.Add(headerPanel, 0, 0);
            root.Controls.Add(card_Settings, 0, 1);
            root.Controls.Add(footerPanel, 0, 2);

            Controls.Add(root);
            AcceptButton = button_Save;
            CancelButton = button_Cancel;

            ResumeLayout(true);
        }

        private static Label CreateFieldLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            label.Tag = "secondary";
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }
        #endregion

        #region DATA BINDING & EVENTS
        private void LoadValues()
        {
            string theme = string.Equals(_settings.ThemeMode, "Dark", StringComparison.OrdinalIgnoreCase)
                ? "Dark"
                : "Light";
            comboBox_Theme.SelectedItem = theme;

            int limit = _settings.DefaultCandidateLimit;
            if (limit < (int)numericUpDown_Default_Limit.Minimum)
            {
                limit = (int)numericUpDown_Default_Limit.Minimum;
            }
            else if (limit > (int)numericUpDown_Default_Limit.Maximum)
            {
                limit = (int)numericUpDown_Default_Limit.Maximum;
            }
            numericUpDown_Default_Limit.Value = limit;

            checkBox_Highlight_Diff.Checked = _settings.HighlightMatrixDifferences;
            checkBox_Ocr_Fallback.Checked = _settings.EnableImagePdfOcrFallback;
            textBox_Session_Api_Key.Text = C_App_Settings.SessionGeminiApiKey ?? string.Empty;

            UpdateApiStatusBadge();
        }

        private void ApplyTheme()
        {
            C_Theme.ApplyFormTheme(this);
            label_Ocr_Warning.ForeColor = C_Theme.WarningFg;
            C_Ui_Helper.F_Apply_Eye_Icon(pictureBox_Api_Key_Eye, _apiKeyVisible);
            UpdateApiStatusBadge();
        }

        private void UpdateApiStatusBadge()
        {
            if (badge_Api_Status == null)
            {
                return;
            }

            string sessionKey = textBox_Session_Api_Key != null
                ? (textBox_Session_Api_Key.Text ?? string.Empty).Trim()
                : string.Empty;
            string envKey = (Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty).Trim();

            if (!string.IsNullOrWhiteSpace(sessionKey))
            {
                badge_Api_Status.SetBadge("Session Key Active", "success");
            }
            else if (!string.IsNullOrWhiteSpace(envKey))
            {
                badge_Api_Status.SetBadge("Env Key Active", "accent");
            }
            else
            {
                badge_Api_Status.SetBadge("Offline Fallback", "warning");
            }

            if (badge_Api_Status.Parent != null)
            {
                badge_Api_Status.Left = Math.Max(0, badge_Api_Status.Parent.ClientSize.Width - badge_Api_Status.Width);
            }
        }

        private void OnSessionKeyChanged(object sender, EventArgs e)
        {
            UpdateApiStatusBadge();
        }

        private void OnToggleApiKeyVisibility(object sender, EventArgs e)
        {
            _apiKeyVisible = !_apiKeyVisible;
            textBox_Session_Api_Key.UseSystemPasswordChar = !_apiKeyVisible;
            C_Ui_Helper.F_Apply_Eye_Icon(pictureBox_Api_Key_Eye, _apiKeyVisible);
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            try
            {
                string selectedTheme = comboBox_Theme.SelectedItem != null
                    ? comboBox_Theme.SelectedItem.ToString()
                    : C_App_Settings.DefaultThemeMode;

                _settings.ThemeMode = selectedTheme;
                _settings.DefaultCandidateLimit = (int)numericUpDown_Default_Limit.Value;
                _settings.HighlightMatrixDifferences = checkBox_Highlight_Diff.Checked;
                _settings.EnableImagePdfOcrFallback = checkBox_Ocr_Fallback.Checked;

                _settings.Save();

                string sessionKey = (textBox_Session_Api_Key.Text ?? string.Empty).Trim();
                C_App_Settings.SessionGeminiApiKey = string.IsNullOrEmpty(sessionKey) ? null : sessionKey;

                C_Theme.SetThemeMode(_settings.ThemeMode);
                UpdatedSettings = _settings;
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("C_Settings_Dialog.OnSaveClick", ex);
                C_App.F_Show_Error("Could not save settings: " + ex.Message);
                DialogResult = DialogResult.None;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && pictureBox_Api_Key_Eye != null && pictureBox_Api_Key_Eye.Image != null)
            {
                pictureBox_Api_Key_Eye.Image.Dispose();
                pictureBox_Api_Key_Eye.Image = null;
            }
            base.Dispose(disposing);
        }
        #endregion
    }
    #endregion
}
