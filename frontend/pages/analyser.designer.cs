using System;
using System.Drawing;
using System.Windows.Forms;
using CV_Analyser.Frontend.Atoms;

namespace CV_Analyser.Frontend.Pages
{
    partial class C_Analyser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(C_Analyser));

            this.panel_CommandBar = new System.Windows.Forms.Panel();
            this.flow_CommandLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox_Brand_Icon = new System.Windows.Forms.PictureBox();
            this.label_Brand_Title = new System.Windows.Forms.Label();
            this.panel_CmdSep1 = new System.Windows.Forms.Panel();
            this.button_Menu_File = new System.Windows.Forms.Button();
            this.button_Menu_Account = new System.Windows.Forms.Button();
            this.button_Menu_Help = new System.Windows.Forms.Button();
            this.panel_CmdSep2 = new System.Windows.Forms.Panel();
            this.button_Top_Open = new System.Windows.Forms.Button();
            this.button_Top_Rank = new System.Windows.Forms.Button();
            this.button_Top_Ai_Audit = new System.Windows.Forms.Button();
            this.button_Top_Compare = new System.Windows.Forms.Button();
            this.button_Top_Settings = new System.Windows.Forms.Button();
            this.flow_CommandRight = new System.Windows.Forms.FlowLayoutPanel();
            this.badge_Ai_Mode = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.badge_Ocr_Policy = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.badge_Skipped_Files = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();

            this.panel_StatusBar = new System.Windows.Forms.Panel();
            this.label_Status_Message = new System.Windows.Forms.Label();
            this.label_Folder_Summary = new System.Windows.Forms.Label();
            this.progressBar_Main = new System.Windows.Forms.ProgressBar();

            this.panel_Body = new System.Windows.Forms.Panel();
            this.toastBanner_Main = new CV_Analyser.Frontend.Atoms.C_Toast_Banner();
            this.panel_WorkspaceHost = new System.Windows.Forms.Panel();
            this.panel_MainSpacer = new System.Windows.Forms.Panel();

            this.card_LeftRail = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_LeftRail = new System.Windows.Forms.TableLayoutPanel();
            this.panel_DropZone = new System.Windows.Forms.Panel();
            this.label_Left_Source_Eyebrow = new System.Windows.Forms.Label();
            this.badge_Pdf_Count = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_Folder_Path = new System.Windows.Forms.Label();
            this.button_Browse_Folder = new System.Windows.Forms.Button();

            this.panel_CriteriaHeader = new System.Windows.Forms.Panel();
            this.label_Left_Criteria_Eyebrow = new System.Windows.Forms.Label();
            this.label_Keywords_Count = new System.Windows.Forms.Label();
            this.tlp_KeywordInput = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Keyword = new System.Windows.Forms.TextBox();
            this.button_Add_Keyword = new System.Windows.Forms.Button();
            this.label_Keyword_Hint = new System.Windows.Forms.Label();
            this.flowLayoutPanel_Presets = new System.Windows.Forms.FlowLayoutPanel();
            this.listBox_Keywords = new System.Windows.Forms.ListBox();
            this.tlp_KeywordActions = new System.Windows.Forms.TableLayoutPanel();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_Clear_Keywords = new System.Windows.Forms.Button();

            this.panel_OptionsSection = new System.Windows.Forms.Panel();
            this.label_University_Eyebrow = new System.Windows.Forms.Label();
            this.tlp_UniversityRadios = new System.Windows.Forms.TableLayoutPanel();
            this.radioButton_False = new System.Windows.Forms.RadioButton();
            this.radioButton_True = new System.Windows.Forms.RadioButton();
            this.panel_LimitHeader = new System.Windows.Forms.Panel();
            this.label_Limit_Eyebrow = new System.Windows.Forms.Label();
            this.label_Limit_Value = new System.Windows.Forms.Label();
            this.trackBar_CV_Rank = new System.Windows.Forms.TrackBar();
            this.button_Sort = new System.Windows.Forms.Button();

            this.tabControl_Workspace = new System.Windows.Forms.TabControl();
            this.tabPage_Ranked = new System.Windows.Forms.TabPage();
            this.tabPage_Agentic = new System.Windows.Forms.TabPage();
            this.tabPage_Matrix = new System.Windows.Forms.TabPage();

            this.card_Welcome = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.panel_WelcomeInner = new System.Windows.Forms.Panel();
            this.pictureBox_Welcome_Icon = new System.Windows.Forms.PictureBox();
            this.label_Welcome_Title = new System.Windows.Forms.Label();
            this.label_Welcome_Subtitle = new System.Windows.Forms.Label();
            this.button_Welcome_Open = new System.Windows.Forms.Button();
            this.label_Welcome_Hint = new System.Windows.Forms.Label();

            this.tlp_Ranked_Workspace = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_KpiRow = new System.Windows.Forms.TableLayoutPanel();
            this.card_Kpi_Scanned = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_Kpi_Scanned_Title = new System.Windows.Forms.Label();
            this.label_Checked_CVs_Num = new System.Windows.Forms.Label();
            this.label_Kpi_Scanned_Sub = new System.Windows.Forms.Label();
            this.card_Kpi_Eliminated = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_Kpi_Eliminated_Title = new System.Windows.Forms.Label();
            this.label_Eliminated_CVs_Num = new System.Windows.Forms.Label();
            this.label_Kpi_Eliminated_Sub = new System.Windows.Forms.Label();
            this.card_Kpi_Missing = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_Kpi_Missing_Title = new System.Windows.Forms.Label();
            this.label_Mismatched_Keywords_Num = new System.Windows.Forms.Label();
            this.label_Kpi_Missing_Sub = new System.Windows.Forms.Label();
            this.card_Kpi_TopScore = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_Kpi_TopScore_Title = new System.Windows.Forms.Label();
            this.label_Top_Score_Num = new System.Windows.Forms.Label();
            this.label_Top_Candidate_Sub = new System.Windows.Forms.Label();

            this.tlp_PodiumRow = new System.Windows.Forms.TableLayoutPanel();
            this.card_Top1 = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.badge_Top1 = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_CV1_Score = new System.Windows.Forms.Label();
            this.label_CV1_Name = new System.Windows.Forms.Label();
            this.button_CV1_Open = new System.Windows.Forms.Button();
            this.card_Top2 = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.badge_Top2 = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_CV2_Score = new System.Windows.Forms.Label();
            this.label_CV2_Name = new System.Windows.Forms.Label();
            this.button_CV2_Open = new System.Windows.Forms.Button();
            this.card_Top3 = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.badge_Top3 = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_CV3_Score = new System.Windows.Forms.Label();
            this.label_CV3_Name = new System.Windows.Forms.Label();
            this.button_CV3_Open = new System.Windows.Forms.Button();

            this.tlp_Ranked_Main = new System.Windows.Forms.TableLayoutPanel();
            this.card_Grid_Container = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_Grid_Inner = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_FilterBar = new System.Windows.Forms.TableLayoutPanel();
            this.label_Grid_Eyebrow = new System.Windows.Forms.Label();
            this.pictureBox_Filter_Icon = new System.Windows.Forms.PictureBox();
            this.textBox_Filter_Candidates = new System.Windows.Forms.TextBox();
            this.button_Clear_Filter = new System.Windows.Forms.Button();
            this.label_Filter_Count = new System.Windows.Forms.Label();
            this.dataGridView_Resumes = new System.Windows.Forms.DataGridView();

            this.tlp_Tab1_Right = new System.Windows.Forms.TableLayoutPanel();
            this.card_Selected_Candidate = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_Selected_Inner = new System.Windows.Forms.TableLayoutPanel();
            this.panel_Selected_Header = new System.Windows.Forms.Panel();
            this.label_Selected_Eyebrow = new System.Windows.Forms.Label();
            this.label_CV_Score = new System.Windows.Forms.Label();
            this.label_CV_Name = new System.Windows.Forms.Label();
            this.label_Matches_Num = new System.Windows.Forms.Label();
            this.label_Matched_Sub = new System.Windows.Forms.Label();
            this.listBox_Mathces_Keywords = new System.Windows.Forms.ListBox();
            this.label_Missing_Sub = new System.Windows.Forms.Label();
            this.listBox_Mismatched_Keywords = new System.Windows.Forms.ListBox();
            this.tlp_Selected_Actions = new System.Windows.Forms.TableLayoutPanel();
            this.button_CV_Open = new System.Windows.Forms.Button();
            this.button_Go_Ai_Audit = new System.Windows.Forms.Button();

            this.card_Save_Shortlist = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_Save_Inner = new System.Windows.Forms.TableLayoutPanel();
            this.label_Save_Eyebrow = new System.Windows.Forms.Label();
            this.textBox_Folder_Name = new System.Windows.Forms.TextBox();
            this.button_Save = new System.Windows.Forms.Button();

            this.tlp_Agentic_Root = new System.Windows.Forms.TableLayoutPanel();
            this.card_Agentic_Toolbar = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_Agentic_Toolbar = new System.Windows.Forms.TableLayoutPanel();
            this.flow_Agentic_Meta = new System.Windows.Forms.FlowLayoutPanel();
            this.label_Audit_Selected_Cv = new System.Windows.Forms.Label();
            this.badge_Audit_Decision = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.badge_Audit_Score = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.badge_Audit_Security = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_Agent_Mode = new System.Windows.Forms.Label();
            this.flow_Agentic_Actions = new System.Windows.Forms.FlowLayoutPanel();
            this.button_Agentic_Evaluate = new System.Windows.Forms.Button();
            this.button_Cancel_Agentic = new System.Windows.Forms.Button();
            this.button_Export_Agent_Report = new System.Windows.Forms.Button();
            this.tlp_Agentic_Body = new System.Windows.Forms.TableLayoutPanel();
            this.card_Job_Description = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_JobDesc_Eyebrow = new System.Windows.Forms.Label();
            this.textBox_Job_Description = new System.Windows.Forms.TextBox();
            this.card_Agent_Report = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_AgentReport_Eyebrow = new System.Windows.Forms.Label();
            this.richTextBox_Agent_Report = new System.Windows.Forms.RichTextBox();

            this.tlp_Matrix_Root = new System.Windows.Forms.TableLayoutPanel();
            this.card_Matrix_Toolbar = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tlp_Matrix_Toolbar = new System.Windows.Forms.TableLayoutPanel();
            this.flow_Matrix_Left = new System.Windows.Forms.FlowLayoutPanel();
            this.label_Compare_Count = new System.Windows.Forms.Label();
            this.numericUpDown_Compare_Count = new System.Windows.Forms.NumericUpDown();
            this.checkBox_Highlight_Diff = new System.Windows.Forms.CheckBox();
            this.label_Matrix_Progress = new System.Windows.Forms.Label();
            this.flow_Matrix_Right = new System.Windows.Forms.FlowLayoutPanel();
            this.button_Build_Matrix = new System.Windows.Forms.Button();
            this.button_Cancel_Matrix = new System.Windows.Forms.Button();
            this.button_Export_Matrix_Html = new System.Windows.Forms.Button();
            this.button_Export_Matrix_Pdf = new System.Windows.Forms.Button();
            this.tlp_Matrix_Body = new System.Windows.Forms.TableLayoutPanel();
            this.card_Matrix_Grid = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.panel_Matrix_Grid_Header = new System.Windows.Forms.Panel();
            this.label_Matrix_Eyebrow = new System.Windows.Forms.Label();
            this.label_Matrix_Summary = new System.Windows.Forms.Label();
            this.dataGridView_Matrix = new System.Windows.Forms.DataGridView();
            this.card_Matrix_Inspector = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.label_Inspector_Eyebrow = new System.Windows.Forms.Label();
            this.richTextBox_Matrix_Inspector = new System.Windows.Forms.RichTextBox();

            this.contextMenuStrip_File = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItem_File_Open = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_File_Close = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_File_Save = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_File_Settings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_File_Clear = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_File_Exit = new System.Windows.Forms.ToolStripMenuItem();

            this.contextMenuStrip_Account = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItem_Account_Settings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Account_SignIn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Account_Create = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Account_ResetPassword = new System.Windows.Forms.ToolStripMenuItem();

            this.contextMenuStrip_Help = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItem_Help_Started = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Help_Tips = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Help_Feedback = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Help_Support = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Help_About = new System.Windows.Forms.ToolStripMenuItem();

            this.folderBrowserDialog_Open = new System.Windows.Forms.FolderBrowserDialog();
            this.saveFileDialog_Agent_Report = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog_Matrix = new System.Windows.Forms.SaveFileDialog();
            this.toolTip_Main = new System.Windows.Forms.ToolTip(this.components);

            this.panel_CommandBar.SuspendLayout();
            this.flow_CommandLeft.SuspendLayout();
            this.flow_CommandRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Brand_Icon)).BeginInit();
            this.panel_StatusBar.SuspendLayout();
            this.panel_Body.SuspendLayout();
            this.panel_WorkspaceHost.SuspendLayout();
            this.card_LeftRail.SuspendLayout();
            this.tlp_LeftRail.SuspendLayout();
            this.panel_DropZone.SuspendLayout();
            this.panel_CriteriaHeader.SuspendLayout();
            this.tlp_KeywordInput.SuspendLayout();
            this.tlp_KeywordActions.SuspendLayout();
            this.panel_OptionsSection.SuspendLayout();
            this.tlp_UniversityRadios.SuspendLayout();
            this.panel_LimitHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_CV_Rank)).BeginInit();
            this.tabControl_Workspace.SuspendLayout();
            this.tabPage_Ranked.SuspendLayout();
            this.tabPage_Agentic.SuspendLayout();
            this.tabPage_Matrix.SuspendLayout();
            this.card_Welcome.SuspendLayout();
            this.panel_WelcomeInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Welcome_Icon)).BeginInit();
            this.tlp_Ranked_Workspace.SuspendLayout();
            this.tlp_KpiRow.SuspendLayout();
            this.card_Kpi_Scanned.SuspendLayout();
            this.card_Kpi_Eliminated.SuspendLayout();
            this.card_Kpi_Missing.SuspendLayout();
            this.card_Kpi_TopScore.SuspendLayout();
            this.tlp_PodiumRow.SuspendLayout();
            this.card_Top1.SuspendLayout();
            this.card_Top2.SuspendLayout();
            this.card_Top3.SuspendLayout();
            this.tlp_Ranked_Main.SuspendLayout();
            this.card_Grid_Container.SuspendLayout();
            this.tlp_Grid_Inner.SuspendLayout();
            this.tlp_FilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Filter_Icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Resumes)).BeginInit();
            this.tlp_Tab1_Right.SuspendLayout();
            this.card_Selected_Candidate.SuspendLayout();
            this.tlp_Selected_Inner.SuspendLayout();
            this.panel_Selected_Header.SuspendLayout();
            this.tlp_Selected_Actions.SuspendLayout();
            this.card_Save_Shortlist.SuspendLayout();
            this.tlp_Save_Inner.SuspendLayout();
            this.tlp_Agentic_Root.SuspendLayout();
            this.card_Agentic_Toolbar.SuspendLayout();
            this.tlp_Agentic_Toolbar.SuspendLayout();
            this.flow_Agentic_Meta.SuspendLayout();
            this.flow_Agentic_Actions.SuspendLayout();
            this.tlp_Agentic_Body.SuspendLayout();
            this.card_Job_Description.SuspendLayout();
            this.card_Agent_Report.SuspendLayout();
            this.tlp_Matrix_Root.SuspendLayout();
            this.card_Matrix_Toolbar.SuspendLayout();
            this.tlp_Matrix_Toolbar.SuspendLayout();
            this.flow_Matrix_Left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Compare_Count)).BeginInit();
            this.flow_Matrix_Right.SuspendLayout();
            this.tlp_Matrix_Body.SuspendLayout();
            this.card_Matrix_Grid.SuspendLayout();
            this.panel_Matrix_Grid_Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Matrix)).BeginInit();
            this.card_Matrix_Inspector.SuspendLayout();
            this.contextMenuStrip_File.SuspendLayout();
            this.contextMenuStrip_Account.SuspendLayout();
            this.contextMenuStrip_Help.SuspendLayout();
            this.SuspendLayout();

            //
            // panel_CommandBar
            //
            this.panel_CommandBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_CommandBar.Height = 56;
            this.panel_CommandBar.Name = "panel_CommandBar";
            this.panel_CommandBar.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.panel_CommandBar.Tag = "card";
            this.panel_CommandBar.Controls.Add(this.flow_CommandRight);
            this.panel_CommandBar.Controls.Add(this.flow_CommandLeft);
            this.panel_CommandBar.Paint += new System.Windows.Forms.PaintEventHandler(this.F_Panel_BottomBorder_Paint);

            //
            // flow_CommandLeft
            //
            this.flow_CommandLeft.AutoSize = true;
            this.flow_CommandLeft.BackColor = System.Drawing.Color.Transparent;
            this.flow_CommandLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.flow_CommandLeft.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flow_CommandLeft.Name = "flow_CommandLeft";
            this.flow_CommandLeft.WrapContents = false;
            this.flow_CommandLeft.Controls.Add(this.pictureBox_Brand_Icon);
            this.flow_CommandLeft.Controls.Add(this.label_Brand_Title);
            this.flow_CommandLeft.Controls.Add(this.panel_CmdSep1);
            this.flow_CommandLeft.Controls.Add(this.button_Menu_File);
            this.flow_CommandLeft.Controls.Add(this.button_Menu_Account);
            this.flow_CommandLeft.Controls.Add(this.button_Menu_Help);
            this.flow_CommandLeft.Controls.Add(this.panel_CmdSep2);
            this.flow_CommandLeft.Controls.Add(this.button_Top_Open);
            this.flow_CommandLeft.Controls.Add(this.button_Top_Rank);
            this.flow_CommandLeft.Controls.Add(this.button_Top_Ai_Audit);
            this.flow_CommandLeft.Controls.Add(this.button_Top_Compare);
            this.flow_CommandLeft.Controls.Add(this.button_Top_Settings);

            //
            // pictureBox_Brand_Icon
            //
            this.pictureBox_Brand_Icon.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Brand_Icon.Margin = new System.Windows.Forms.Padding(0, 7, 8, 0);
            this.pictureBox_Brand_Icon.Name = "pictureBox_Brand_Icon";
            this.pictureBox_Brand_Icon.Size = new System.Drawing.Size(22, 22);
            this.pictureBox_Brand_Icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Brand_Icon.TabStop = false;

            //
            // label_Brand_Title
            //
            this.label_Brand_Title.AutoSize = true;
            this.label_Brand_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this.label_Brand_Title.Margin = new System.Windows.Forms.Padding(0, 6, 10, 0);
            this.label_Brand_Title.Name = "label_Brand_Title";
            this.label_Brand_Title.Text = "CV Analyser";

            //
            // panel_CmdSep1
            //
            this.panel_CmdSep1.Margin = new System.Windows.Forms.Padding(2, 6, 8, 6);
            this.panel_CmdSep1.Name = "panel_CmdSep1";
            this.panel_CmdSep1.Size = new System.Drawing.Size(1, 24);
            this.panel_CmdSep1.Tag = "muted";

            //
            // button_Menu_File
            //
            this.button_Menu_File.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.button_Menu_File.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.button_Menu_File.Name = "button_Menu_File";
            this.button_Menu_File.Size = new System.Drawing.Size(56, 32);
            this.button_Menu_File.TabIndex = 0;
            this.button_Menu_File.Tag = "ghost";
            this.button_Menu_File.Text = "File ▾";
            this.button_Menu_File.Click += new System.EventHandler(this.F_Button_Menu_File_Click);

            //
            // button_Menu_Account
            //
            this.button_Menu_Account.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.button_Menu_Account.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.button_Menu_Account.Name = "button_Menu_Account";
            this.button_Menu_Account.Size = new System.Drawing.Size(78, 32);
            this.button_Menu_Account.TabIndex = 1;
            this.button_Menu_Account.Tag = "ghost";
            this.button_Menu_Account.Text = "Account ▾";
            this.button_Menu_Account.Click += new System.EventHandler(this.F_Button_Menu_Account_Click);

            //
            // button_Menu_Help
            //
            this.button_Menu_Help.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.button_Menu_Help.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.button_Menu_Help.Name = "button_Menu_Help";
            this.button_Menu_Help.Size = new System.Drawing.Size(60, 32);
            this.button_Menu_Help.TabIndex = 2;
            this.button_Menu_Help.Tag = "ghost";
            this.button_Menu_Help.Text = "Help ▾";
            this.button_Menu_Help.Click += new System.EventHandler(this.F_Button_Menu_Help_Click);

            //
            // panel_CmdSep2
            //
            this.panel_CmdSep2.Margin = new System.Windows.Forms.Padding(2, 6, 10, 6);
            this.panel_CmdSep2.Name = "panel_CmdSep2";
            this.panel_CmdSep2.Size = new System.Drawing.Size(1, 24);
            this.panel_CmdSep2.Tag = "muted";

            //
            // button_Top_Open
            //
            this.button_Top_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Top_Open.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Top_Open.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.button_Top_Open.Name = "button_Top_Open";
            this.button_Top_Open.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button_Top_Open.Size = new System.Drawing.Size(116, 32);
            this.button_Top_Open.TabIndex = 3;
            this.button_Top_Open.Tag = "secondary";
            this.button_Top_Open.Text = "Open Folder";
            this.button_Top_Open.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Top_Open.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Open_Click);

            //
            // button_Top_Rank
            //
            this.button_Top_Rank.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Top_Rank.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Top_Rank.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.button_Top_Rank.Name = "button_Top_Rank";
            this.button_Top_Rank.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button_Top_Rank.Size = new System.Drawing.Size(86, 32);
            this.button_Top_Rank.TabIndex = 4;
            this.button_Top_Rank.Tag = "primary";
            this.button_Top_Rank.Text = "Rank";
            this.button_Top_Rank.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Top_Rank.Click += new System.EventHandler(this.F_Button_Sort_Click);

            //
            // button_Top_Ai_Audit
            //
            this.button_Top_Ai_Audit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Top_Ai_Audit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Top_Ai_Audit.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.button_Top_Ai_Audit.Name = "button_Top_Ai_Audit";
            this.button_Top_Ai_Audit.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button_Top_Ai_Audit.Size = new System.Drawing.Size(96, 32);
            this.button_Top_Ai_Audit.TabIndex = 5;
            this.button_Top_Ai_Audit.Tag = "secondary";
            this.button_Top_Ai_Audit.Text = "AI Audit";
            this.button_Top_Ai_Audit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Top_Ai_Audit.Click += new System.EventHandler(this.F_Button_Top_Ai_Audit_Click);

            //
            // button_Top_Compare
            //
            this.button_Top_Compare.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Top_Compare.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Top_Compare.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.button_Top_Compare.Name = "button_Top_Compare";
            this.button_Top_Compare.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button_Top_Compare.Size = new System.Drawing.Size(134, 32);
            this.button_Top_Compare.TabIndex = 6;
            this.button_Top_Compare.Tag = "secondary";
            this.button_Top_Compare.Text = "Compare Matrix";
            this.button_Top_Compare.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Top_Compare.Click += new System.EventHandler(this.F_Button_Top_Compare_Click);

            //
            // button_Top_Settings
            //
            this.button_Top_Settings.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Top_Settings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_Top_Settings.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.button_Top_Settings.Name = "button_Top_Settings";
            this.button_Top_Settings.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button_Top_Settings.Size = new System.Drawing.Size(96, 32);
            this.button_Top_Settings.TabIndex = 7;
            this.button_Top_Settings.Tag = "ghost";
            this.button_Top_Settings.Text = "Settings";
            this.button_Top_Settings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_Top_Settings.Click += new System.EventHandler(this.F_Open_Settings_Click);

            //
            // flow_CommandRight
            //
            this.flow_CommandRight.AutoSize = true;
            this.flow_CommandRight.BackColor = System.Drawing.Color.Transparent;
            this.flow_CommandRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flow_CommandRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow_CommandRight.Name = "flow_CommandRight";
            this.flow_CommandRight.WrapContents = false;
            this.flow_CommandRight.Controls.Add(this.badge_Ai_Mode);
            this.flow_CommandRight.Controls.Add(this.badge_Ocr_Policy);
            this.flow_CommandRight.Controls.Add(this.badge_Skipped_Files);

            //
            // badge_Ai_Mode
            //
            this.badge_Ai_Mode.Margin = new System.Windows.Forms.Padding(6, 5, 0, 0);
            this.badge_Ai_Mode.Name = "badge_Ai_Mode";
            this.badge_Ai_Mode.Text = "AI: Offline Fallback";
            this.badge_Ai_Mode.Tone = "warning";

            //
            // badge_Ocr_Policy
            //
            this.badge_Ocr_Policy.Margin = new System.Windows.Forms.Padding(6, 5, 0, 0);
            this.badge_Ocr_Policy.Name = "badge_Ocr_Policy";
            this.badge_Ocr_Policy.Text = "OCR: Off (Strict ATS)";
            this.badge_Ocr_Policy.Tone = "neutral";

            //
            // badge_Skipped_Files
            //
            this.badge_Skipped_Files.Cursor = System.Windows.Forms.Cursors.Hand;
            this.badge_Skipped_Files.Margin = new System.Windows.Forms.Padding(6, 5, 0, 0);
            this.badge_Skipped_Files.Name = "badge_Skipped_Files";
            this.badge_Skipped_Files.Text = "Skipped: 0";
            this.badge_Skipped_Files.Tone = "warning";
            this.badge_Skipped_Files.Visible = false;
            this.badge_Skipped_Files.Click += new System.EventHandler(this.F_Badge_Skipped_Files_Click);

            //
            // panel_StatusBar
            //
            this.panel_StatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_StatusBar.Height = 32;
            this.panel_StatusBar.Name = "panel_StatusBar";
            this.panel_StatusBar.Padding = new System.Windows.Forms.Padding(16, 4, 16, 4);
            this.panel_StatusBar.Tag = "card";
            this.panel_StatusBar.Controls.Add(this.label_Status_Message);
            this.panel_StatusBar.Controls.Add(this.label_Folder_Summary);
            this.panel_StatusBar.Controls.Add(this.progressBar_Main);
            this.panel_StatusBar.Paint += new System.Windows.Forms.PaintEventHandler(this.F_Panel_TopBorder_Paint);

            //
            // label_Status_Message
            //
            this.label_Status_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Status_Message.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label_Status_Message.Name = "label_Status_Message";
            this.label_Status_Message.Tag = "secondary";
            this.label_Status_Message.Text = "Welcome to CV Analyser. Open or drag a resume folder to start.";
            this.label_Status_Message.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // label_Folder_Summary
            //
            this.label_Folder_Summary.AutoSize = true;
            this.label_Folder_Summary.Dock = System.Windows.Forms.DockStyle.Right;
            this.label_Folder_Summary.Font = new System.Drawing.Font("Consolas", 8.2F);
            this.label_Folder_Summary.Name = "label_Folder_Summary";
            this.label_Folder_Summary.Padding = new System.Windows.Forms.Padding(8, 0, 12, 0);
            this.label_Folder_Summary.Tag = "muted";
            this.label_Folder_Summary.Text = "No folder";
            this.label_Folder_Summary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // progressBar_Main
            //
            this.progressBar_Main.Dock = System.Windows.Forms.DockStyle.Right;
            this.progressBar_Main.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.progressBar_Main.Name = "progressBar_Main";
            this.progressBar_Main.Size = new System.Drawing.Size(150, 24);
            this.progressBar_Main.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // panel_Body
            //
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Padding = new System.Windows.Forms.Padding(16, 10, 16, 12);
            this.panel_Body.Controls.Add(this.panel_WorkspaceHost);
            this.panel_Body.Controls.Add(this.toastBanner_Main);

            //
            // toastBanner_Main
            //
            this.toastBanner_Main.Dock = System.Windows.Forms.DockStyle.Top;
            this.toastBanner_Main.Height = 40;
            this.toastBanner_Main.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.toastBanner_Main.Name = "toastBanner_Main";
            this.toastBanner_Main.Visible = false;

            //
            // panel_WorkspaceHost
            //
            this.panel_WorkspaceHost.BackColor = System.Drawing.Color.Transparent;
            this.panel_WorkspaceHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_WorkspaceHost.Name = "panel_WorkspaceHost";
            this.panel_WorkspaceHost.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.panel_WorkspaceHost.Controls.Add(this.tabControl_Workspace);
            this.panel_WorkspaceHost.Controls.Add(this.panel_MainSpacer);
            this.panel_WorkspaceHost.Controls.Add(this.card_LeftRail);

            //
            // card_LeftRail
            //
            this.card_LeftRail.AllowDrop = true;
            this.card_LeftRail.BorderRadius = 10;
            this.card_LeftRail.Dock = System.Windows.Forms.DockStyle.Left;
            this.card_LeftRail.Name = "card_LeftRail";
            this.card_LeftRail.Padding = new System.Windows.Forms.Padding(14);
            this.card_LeftRail.Width = 318;
            this.card_LeftRail.Controls.Add(this.tlp_LeftRail);

            //
            // tlp_LeftRail
            //
            this.tlp_LeftRail.BackColor = System.Drawing.Color.Transparent;
            this.tlp_LeftRail.ColumnCount = 1;
            this.tlp_LeftRail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_LeftRail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_LeftRail.Name = "tlp_LeftRail";
            this.tlp_LeftRail.RowCount = 7;
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_LeftRail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 186F));
            this.tlp_LeftRail.Controls.Add(this.panel_DropZone, 0, 0);
            this.tlp_LeftRail.Controls.Add(this.panel_CriteriaHeader, 0, 1);
            this.tlp_LeftRail.Controls.Add(this.tlp_KeywordInput, 0, 2);
            this.tlp_LeftRail.Controls.Add(this.label_Keyword_Hint, 0, 3);
            this.tlp_LeftRail.Controls.Add(this.flowLayoutPanel_Presets, 0, 4);
            this.tlp_LeftRail.Controls.Add(this.listBox_Keywords, 0, 5);
            this.tlp_LeftRail.Controls.Add(this.panel_OptionsSection, 0, 6);

            //
            // panel_DropZone
            //
            this.panel_DropZone.AllowDrop = true;
            this.panel_DropZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_DropZone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.panel_DropZone.Name = "panel_DropZone";
            this.panel_DropZone.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.panel_DropZone.Tag = "muted";
            this.panel_DropZone.Controls.Add(this.button_Browse_Folder);
            this.panel_DropZone.Controls.Add(this.label_Folder_Path);
            this.panel_DropZone.Controls.Add(this.badge_Pdf_Count);
            this.panel_DropZone.Controls.Add(this.label_Left_Source_Eyebrow);
            this.panel_DropZone.Paint += new System.Windows.Forms.PaintEventHandler(this.F_Panel_DropZone_Paint);

            //
            // label_Left_Source_Eyebrow
            //
            this.label_Left_Source_Eyebrow.AutoSize = true;
            this.label_Left_Source_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Left_Source_Eyebrow.Location = new System.Drawing.Point(10, 8);
            this.label_Left_Source_Eyebrow.Name = "label_Left_Source_Eyebrow";
            this.label_Left_Source_Eyebrow.Tag = "eyebrow";
            this.label_Left_Source_Eyebrow.Text = "RESUME SOURCE";

            //
            // badge_Pdf_Count
            //
            this.badge_Pdf_Count.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.badge_Pdf_Count.Location = new System.Drawing.Point(198, 5);
            this.badge_Pdf_Count.Name = "badge_Pdf_Count";
            this.badge_Pdf_Count.Size = new System.Drawing.Size(78, 22);
            this.badge_Pdf_Count.Text = "0 PDFs";
            this.badge_Pdf_Count.Tone = "neutral";

            //
            // label_Folder_Path
            //
            this.label_Folder_Path.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_Folder_Path.AutoEllipsis = true;
            this.label_Folder_Path.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label_Folder_Path.Location = new System.Drawing.Point(10, 30);
            this.label_Folder_Path.Name = "label_Folder_Path";
            this.label_Folder_Path.Size = new System.Drawing.Size(268, 20);
            this.label_Folder_Path.Tag = "secondary";
            this.label_Folder_Path.Text = "Drop folder or PDFs here...";

            //
            // button_Browse_Folder
            //
            this.button_Browse_Folder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Browse_Folder.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Browse_Folder.Location = new System.Drawing.Point(10, 56);
            this.button_Browse_Folder.Name = "button_Browse_Folder";
            this.button_Browse_Folder.Size = new System.Drawing.Size(268, 28);
            this.button_Browse_Folder.TabIndex = 10;
            this.button_Browse_Folder.Tag = "secondary";
            this.button_Browse_Folder.Text = "Open Resume Folder (Ctrl+O)";
            this.button_Browse_Folder.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Open_Click);

            //
            // panel_CriteriaHeader
            //
            this.panel_CriteriaHeader.BackColor = System.Drawing.Color.Transparent;
            this.panel_CriteriaHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_CriteriaHeader.Name = "panel_CriteriaHeader";
            this.panel_CriteriaHeader.Controls.Add(this.label_Keywords_Count);
            this.panel_CriteriaHeader.Controls.Add(this.label_Left_Criteria_Eyebrow);

            //
            // label_Left_Criteria_Eyebrow
            //
            this.label_Left_Criteria_Eyebrow.AutoSize = true;
            this.label_Left_Criteria_Eyebrow.Dock = System.Windows.Forms.DockStyle.Left;
            this.label_Left_Criteria_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Left_Criteria_Eyebrow.Name = "label_Left_Criteria_Eyebrow";
            this.label_Left_Criteria_Eyebrow.Tag = "eyebrow";
            this.label_Left_Criteria_Eyebrow.Text = "SCREENING CRITERIA";
            this.label_Left_Criteria_Eyebrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // label_Keywords_Count
            //
            this.label_Keywords_Count.AutoSize = true;
            this.label_Keywords_Count.Dock = System.Windows.Forms.DockStyle.Right;
            this.label_Keywords_Count.Font = new System.Drawing.Font("Consolas", 8F);
            this.label_Keywords_Count.Name = "label_Keywords_Count";
            this.label_Keywords_Count.Tag = "muted";
            this.label_Keywords_Count.Text = "0 added";
            this.label_Keywords_Count.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // tlp_KeywordInput
            //
            this.tlp_KeywordInput.BackColor = System.Drawing.Color.Transparent;
            this.tlp_KeywordInput.ColumnCount = 2;
            this.tlp_KeywordInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_KeywordInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlp_KeywordInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_KeywordInput.Name = "tlp_KeywordInput";
            this.tlp_KeywordInput.RowCount = 1;
            this.tlp_KeywordInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_KeywordInput.Controls.Add(this.textBox_Keyword, 0, 0);
            this.tlp_KeywordInput.Controls.Add(this.button_Add_Keyword, 1, 0);

            //
            // textBox_Keyword
            //
            this.textBox_Keyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Keyword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_Keyword.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.textBox_Keyword.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.textBox_Keyword.Name = "textBox_Keyword";
            this.textBox_Keyword.TabIndex = 11;
            this.textBox_Keyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.F_Text_Box_Keyword_Key_Down);

            //
            // button_Add_Keyword
            //
            this.button_Add_Keyword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Add_Keyword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Add_Keyword.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.button_Add_Keyword.Name = "button_Add_Keyword";
            this.button_Add_Keyword.TabIndex = 12;
            this.button_Add_Keyword.Tag = "primary";
            this.button_Add_Keyword.Text = "+ Add";
            this.button_Add_Keyword.Click += new System.EventHandler(this.F_Keywords_Add);

            //
            // label_Keyword_Hint
            //
            this.label_Keyword_Hint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Keyword_Hint.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.label_Keyword_Hint.Name = "label_Keyword_Hint";
            this.label_Keyword_Hint.Tag = "muted";
            this.label_Keyword_Hint.Text = "Multi-add via comma, semicolon, or new line.";
            this.label_Keyword_Hint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // flowLayoutPanel_Presets
            //
            this.flowLayoutPanel_Presets.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel_Presets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel_Presets.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.flowLayoutPanel_Presets.Name = "flowLayoutPanel_Presets";

            //
            // listBox_Keywords
            //
            this.listBox_Keywords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox_Keywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_Keywords.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.listBox_Keywords.IntegralHeight = false;
            this.listBox_Keywords.ItemHeight = 20;
            this.listBox_Keywords.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.listBox_Keywords.Name = "listBox_Keywords";
            this.listBox_Keywords.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox_Keywords.TabIndex = 13;
            this.listBox_Keywords.KeyDown += new System.Windows.Forms.KeyEventHandler(this.F_ListBox_Keywords_Key_Down);
            this.listBox_Keywords.SelectedIndexChanged += new System.EventHandler(this.F_ListBox_Keywords_Selection_Changed);

            //
            // panel_OptionsSection
            //
            this.panel_OptionsSection.BackColor = System.Drawing.Color.Transparent;
            this.panel_OptionsSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_OptionsSection.Name = "panel_OptionsSection";
            this.panel_OptionsSection.Controls.Add(this.button_Sort);
            this.panel_OptionsSection.Controls.Add(this.trackBar_CV_Rank);
            this.panel_OptionsSection.Controls.Add(this.panel_LimitHeader);
            this.panel_OptionsSection.Controls.Add(this.tlp_UniversityRadios);
            this.panel_OptionsSection.Controls.Add(this.label_University_Eyebrow);
            this.panel_OptionsSection.Controls.Add(this.tlp_KeywordActions);

            //
            // tlp_KeywordActions
            //
            this.tlp_KeywordActions.BackColor = System.Drawing.Color.Transparent;
            this.tlp_KeywordActions.ColumnCount = 2;
            this.tlp_KeywordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_KeywordActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_KeywordActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_KeywordActions.Height = 32;
            this.tlp_KeywordActions.Name = "tlp_KeywordActions";
            this.tlp_KeywordActions.RowCount = 1;
            this.tlp_KeywordActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_KeywordActions.Controls.Add(this.button_Delete, 0, 0);
            this.tlp_KeywordActions.Controls.Add(this.button_Clear_Keywords, 1, 0);

            //
            // button_Delete
            //
            this.button_Delete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Delete.Enabled = false;
            this.button_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Delete.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.TabIndex = 14;
            this.button_Delete.Tag = "danger";
            this.button_Delete.Text = "Remove (Del)";
            this.button_Delete.Click += new System.EventHandler(this.F_Button_Delete_Click);

            //
            // button_Clear_Keywords
            //
            this.button_Clear_Keywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Clear_Keywords.Enabled = false;
            this.button_Clear_Keywords.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Clear_Keywords.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.button_Clear_Keywords.Name = "button_Clear_Keywords";
            this.button_Clear_Keywords.TabIndex = 15;
            this.button_Clear_Keywords.Tag = "secondary";
            this.button_Clear_Keywords.Text = "Clear All";
            this.button_Clear_Keywords.Click += new System.EventHandler(this.F_Button_Clear_Keywords_Click);

            //
            // label_University_Eyebrow
            //
            this.label_University_Eyebrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_University_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_University_Eyebrow.Height = 22;
            this.label_University_Eyebrow.Name = "label_University_Eyebrow";
            this.label_University_Eyebrow.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.label_University_Eyebrow.Tag = "eyebrow";
            this.label_University_Eyebrow.Text = "UNIVERSITY CRITERION";

            //
            // tlp_UniversityRadios
            //
            this.tlp_UniversityRadios.BackColor = System.Drawing.Color.Transparent;
            this.tlp_UniversityRadios.ColumnCount = 2;
            this.tlp_UniversityRadios.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlp_UniversityRadios.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlp_UniversityRadios.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_UniversityRadios.Height = 28;
            this.tlp_UniversityRadios.Name = "tlp_UniversityRadios";
            this.tlp_UniversityRadios.RowCount = 1;
            this.tlp_UniversityRadios.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_UniversityRadios.Controls.Add(this.radioButton_False, 0, 0);
            this.tlp_UniversityRadios.Controls.Add(this.radioButton_True, 1, 0);

            //
            // radioButton_False
            //
            this.radioButton_False.Checked = true;
            this.radioButton_False.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioButton_False.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButton_False.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton_False.Name = "radioButton_False";
            this.radioButton_False.TabIndex = 16;
            this.radioButton_False.TabStop = true;
            this.radioButton_False.Text = "Optional";

            //
            // radioButton_True
            //
            this.radioButton_True.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioButton_True.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButton_True.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButton_True.Name = "radioButton_True";
            this.radioButton_True.TabIndex = 17;
            this.radioButton_True.Text = "Require University";

            //
            // panel_LimitHeader
            //
            this.panel_LimitHeader.BackColor = System.Drawing.Color.Transparent;
            this.panel_LimitHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_LimitHeader.Height = 24;
            this.panel_LimitHeader.Name = "panel_LimitHeader";
            this.panel_LimitHeader.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.panel_LimitHeader.Controls.Add(this.label_Limit_Value);
            this.panel_LimitHeader.Controls.Add(this.label_Limit_Eyebrow);

            //
            // label_Limit_Eyebrow
            //
            this.label_Limit_Eyebrow.AutoSize = true;
            this.label_Limit_Eyebrow.Dock = System.Windows.Forms.DockStyle.Left;
            this.label_Limit_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Limit_Eyebrow.Name = "label_Limit_Eyebrow";
            this.label_Limit_Eyebrow.Tag = "eyebrow";
            this.label_Limit_Eyebrow.Text = "TOP-N LIMIT";

            //
            // label_Limit_Value
            //
            this.label_Limit_Value.AutoSize = true;
            this.label_Limit_Value.Dock = System.Windows.Forms.DockStyle.Right;
            this.label_Limit_Value.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.label_Limit_Value.Name = "label_Limit_Value";
            this.label_Limit_Value.Tag = "accent";
            this.label_Limit_Value.Text = "Top 10 CVs";

            //
            // trackBar_CV_Rank
            //
            this.trackBar_CV_Rank.AutoSize = false;
            this.trackBar_CV_Rank.Cursor = System.Windows.Forms.Cursors.Hand;
            this.trackBar_CV_Rank.Dock = System.Windows.Forms.DockStyle.Top;
            this.trackBar_CV_Rank.Height = 32;
            this.trackBar_CV_Rank.LargeChange = 25;
            this.trackBar_CV_Rank.Maximum = 500;
            this.trackBar_CV_Rank.Minimum = 5;
            this.trackBar_CV_Rank.Name = "trackBar_CV_Rank";
            this.trackBar_CV_Rank.SmallChange = 5;
            this.trackBar_CV_Rank.TabIndex = 18;
            this.trackBar_CV_Rank.TickFrequency = 50;
            this.trackBar_CV_Rank.Value = 10;
            this.trackBar_CV_Rank.ValueChanged += new System.EventHandler(this.F_TrackBar_Limit_Value_Changed);

            //
            // button_Sort
            //
            this.button_Sort.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.button_Sort.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Sort.Height = 40;
            this.button_Sort.Name = "button_Sort";
            this.button_Sort.TabIndex = 19;
            this.button_Sort.Tag = "primary";
            this.button_Sort.Text = "Rank Candidates (F5)";
            this.button_Sort.Click += new System.EventHandler(this.F_Button_Sort_Click);

            // Ensure Dock Top order inside panel_OptionsSection (last added docks topmost, except Bottom)
            this.panel_OptionsSection.Controls.Clear();
            this.panel_OptionsSection.Controls.Add(this.button_Sort);
            this.panel_OptionsSection.Controls.Add(this.trackBar_CV_Rank);
            this.panel_OptionsSection.Controls.Add(this.panel_LimitHeader);
            this.panel_OptionsSection.Controls.Add(this.tlp_UniversityRadios);
            this.panel_OptionsSection.Controls.Add(this.label_University_Eyebrow);
            this.panel_OptionsSection.Controls.Add(this.tlp_KeywordActions);

            //
            // panel_MainSpacer
            //
            this.panel_MainSpacer.BackColor = System.Drawing.Color.Transparent;
            this.panel_MainSpacer.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_MainSpacer.Name = "panel_MainSpacer";
            this.panel_MainSpacer.Width = 14;

            //
            // tabControl_Workspace
            //
            this.tabControl_Workspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Workspace.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControl_Workspace.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabControl_Workspace.ItemSize = new System.Drawing.Size(220, 36);
            this.tabControl_Workspace.Name = "tabControl_Workspace";
            this.tabControl_Workspace.Padding = new System.Drawing.Point(12, 6);
            this.tabControl_Workspace.SelectedIndex = 0;
            this.tabControl_Workspace.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl_Workspace.TabIndex = 20;
            this.tabControl_Workspace.Controls.Add(this.tabPage_Ranked);
            this.tabControl_Workspace.Controls.Add(this.tabPage_Agentic);
            this.tabControl_Workspace.Controls.Add(this.tabPage_Matrix);
            this.tabControl_Workspace.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.F_TabControl_Workspace_DrawItem);

            //
            // tabPage_Ranked
            //
            this.tabPage_Ranked.Name = "tabPage_Ranked";
            this.tabPage_Ranked.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tabPage_Ranked.Text = "Ranked Candidates";
            this.tabPage_Ranked.Controls.Add(this.tlp_Ranked_Workspace);
            this.tabPage_Ranked.Controls.Add(this.card_Welcome);

            //
            // card_Welcome
            //
            this.card_Welcome.AllowDrop = true;
            this.card_Welcome.BorderRadius = 10;
            this.card_Welcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Welcome.Name = "card_Welcome";
            this.card_Welcome.Padding = new System.Windows.Forms.Padding(32);
            this.card_Welcome.Controls.Add(this.panel_WelcomeInner);

            //
            // panel_WelcomeInner
            //
            this.panel_WelcomeInner.AllowDrop = true;
            this.panel_WelcomeInner.BackColor = System.Drawing.Color.Transparent;
            this.panel_WelcomeInner.Name = "panel_WelcomeInner";
            this.panel_WelcomeInner.Size = new System.Drawing.Size(540, 280);
            this.panel_WelcomeInner.Controls.Add(this.pictureBox_Welcome_Icon);
            this.panel_WelcomeInner.Controls.Add(this.label_Welcome_Title);
            this.panel_WelcomeInner.Controls.Add(this.label_Welcome_Subtitle);
            this.panel_WelcomeInner.Controls.Add(this.button_Welcome_Open);
            this.panel_WelcomeInner.Controls.Add(this.label_Welcome_Hint);

            //
            // pictureBox_Welcome_Icon
            //
            this.pictureBox_Welcome_Icon.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Welcome_Icon.Location = new System.Drawing.Point(242, 16);
            this.pictureBox_Welcome_Icon.Name = "pictureBox_Welcome_Icon";
            this.pictureBox_Welcome_Icon.Size = new System.Drawing.Size(56, 56);
            this.pictureBox_Welcome_Icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Welcome_Icon.TabStop = false;

            //
            // label_Welcome_Title
            //
            this.label_Welcome_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.label_Welcome_Title.Location = new System.Drawing.Point(20, 84);
            this.label_Welcome_Title.Name = "label_Welcome_Title";
            this.label_Welcome_Title.Size = new System.Drawing.Size(500, 34);
            this.label_Welcome_Title.Text = "Drop a Resume Folder to Begin";
            this.label_Welcome_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // label_Welcome_Subtitle
            //
            this.label_Welcome_Subtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label_Welcome_Subtitle.Location = new System.Drawing.Point(30, 122);
            this.label_Welcome_Subtitle.Name = "label_Welcome_Subtitle";
            this.label_Welcome_Subtitle.Size = new System.Drawing.Size(480, 44);
            this.label_Welcome_Subtitle.Tag = "secondary";
            this.label_Welcome_Subtitle.Text = "Drag and drop a folder or PDF resumes anywhere here, then add screening criteria and press F5 to rank candidates.";
            this.label_Welcome_Subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // button_Welcome_Open
            //
            this.button_Welcome_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Welcome_Open.Location = new System.Drawing.Point(160, 180);
            this.button_Welcome_Open.Name = "button_Welcome_Open";
            this.button_Welcome_Open.Size = new System.Drawing.Size(220, 40);
            this.button_Welcome_Open.TabIndex = 21;
            this.button_Welcome_Open.Tag = "primary";
            this.button_Welcome_Open.Text = "Open Resume Folder (Ctrl+O)";
            this.button_Welcome_Open.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Open_Click);

            //
            // label_Welcome_Hint
            //
            this.label_Welcome_Hint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label_Welcome_Hint.Location = new System.Drawing.Point(30, 232);
            this.label_Welcome_Hint.Name = "label_Welcome_Hint";
            this.label_Welcome_Hint.Size = new System.Drawing.Size(480, 28);
            this.label_Welcome_Hint.Tag = "muted";
            this.label_Welcome_Hint.Text = "Strict ATS mode is active by default. Image-only PDFs are flagged cleanly without blocking.";
            this.label_Welcome_Hint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // tlp_Ranked_Workspace
            //
            this.tlp_Ranked_Workspace.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Ranked_Workspace.ColumnCount = 1;
            this.tlp_Ranked_Workspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Ranked_Workspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Ranked_Workspace.Name = "tlp_Ranked_Workspace";
            this.tlp_Ranked_Workspace.RowCount = 3;
            this.tlp_Ranked_Workspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tlp_Ranked_Workspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tlp_Ranked_Workspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Ranked_Workspace.Visible = false;
            this.tlp_Ranked_Workspace.Controls.Add(this.tlp_KpiRow, 0, 0);
            this.tlp_Ranked_Workspace.Controls.Add(this.tlp_PodiumRow, 0, 1);
            this.tlp_Ranked_Workspace.Controls.Add(this.tlp_Ranked_Main, 0, 2);

            //
            // tlp_KpiRow
            //
            this.tlp_KpiRow.BackColor = System.Drawing.Color.Transparent;
            this.tlp_KpiRow.ColumnCount = 4;
            this.tlp_KpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_KpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_KpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_KpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_KpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_KpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlp_KpiRow.Name = "tlp_KpiRow";
            this.tlp_KpiRow.RowCount = 1;
            this.tlp_KpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_KpiRow.Controls.Add(this.card_Kpi_Scanned, 0, 0);
            this.tlp_KpiRow.Controls.Add(this.card_Kpi_Eliminated, 1, 0);
            this.tlp_KpiRow.Controls.Add(this.card_Kpi_Missing, 2, 0);
            this.tlp_KpiRow.Controls.Add(this.card_Kpi_TopScore, 3, 0);

            // KPI Card 1
            this.card_Kpi_Scanned.BorderRadius = 10;
            this.card_Kpi_Scanned.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Kpi_Scanned.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.card_Kpi_Scanned.Name = "card_Kpi_Scanned";
            this.card_Kpi_Scanned.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.card_Kpi_Scanned.Controls.Add(this.label_Kpi_Scanned_Sub);
            this.card_Kpi_Scanned.Controls.Add(this.label_Checked_CVs_Num);
            this.card_Kpi_Scanned.Controls.Add(this.label_Kpi_Scanned_Title);

            this.label_Kpi_Scanned_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Kpi_Scanned_Title.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Kpi_Scanned_Title.Height = 16;
            this.label_Kpi_Scanned_Title.Name = "label_Kpi_Scanned_Title";
            this.label_Kpi_Scanned_Title.Tag = "eyebrow";
            this.label_Kpi_Scanned_Title.Text = "CHECKED RESUMES";

            this.label_Checked_CVs_Num.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Checked_CVs_Num.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Checked_CVs_Num.Name = "label_Checked_CVs_Num";
            this.label_Checked_CVs_Num.Text = "0";
            this.label_Checked_CVs_Num.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.label_Kpi_Scanned_Sub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label_Kpi_Scanned_Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label_Kpi_Scanned_Sub.Height = 16;
            this.label_Kpi_Scanned_Sub.Name = "label_Kpi_Scanned_Sub";
            this.label_Kpi_Scanned_Sub.Tag = "muted";
            this.label_Kpi_Scanned_Sub.Text = "Text-verified PDFs";

            // KPI Card 2
            this.card_Kpi_Eliminated.BorderRadius = 10;
            this.card_Kpi_Eliminated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Kpi_Eliminated.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.card_Kpi_Eliminated.Name = "card_Kpi_Eliminated";
            this.card_Kpi_Eliminated.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.card_Kpi_Eliminated.Controls.Add(this.label_Kpi_Eliminated_Sub);
            this.card_Kpi_Eliminated.Controls.Add(this.label_Eliminated_CVs_Num);
            this.card_Kpi_Eliminated.Controls.Add(this.label_Kpi_Eliminated_Title);

            this.label_Kpi_Eliminated_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Kpi_Eliminated_Title.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Kpi_Eliminated_Title.Height = 16;
            this.label_Kpi_Eliminated_Title.Name = "label_Kpi_Eliminated_Title";
            this.label_Kpi_Eliminated_Title.Tag = "eyebrow";
            this.label_Kpi_Eliminated_Title.Text = "CUTOFF FILTERED";

            this.label_Eliminated_CVs_Num.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Eliminated_CVs_Num.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Eliminated_CVs_Num.Name = "label_Eliminated_CVs_Num";
            this.label_Eliminated_CVs_Num.Text = "0";
            this.label_Eliminated_CVs_Num.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.label_Kpi_Eliminated_Sub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label_Kpi_Eliminated_Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label_Kpi_Eliminated_Sub.Height = 16;
            this.label_Kpi_Eliminated_Sub.Name = "label_Kpi_Eliminated_Sub";
            this.label_Kpi_Eliminated_Sub.Tag = "muted";
            this.label_Kpi_Eliminated_Sub.Text = "Beyond Top-N limit";

            // KPI Card 3
            this.card_Kpi_Missing.BorderRadius = 10;
            this.card_Kpi_Missing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Kpi_Missing.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.card_Kpi_Missing.Name = "card_Kpi_Missing";
            this.card_Kpi_Missing.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.card_Kpi_Missing.Controls.Add(this.label_Kpi_Missing_Sub);
            this.card_Kpi_Missing.Controls.Add(this.label_Mismatched_Keywords_Num);
            this.card_Kpi_Missing.Controls.Add(this.label_Kpi_Missing_Title);

            this.label_Kpi_Missing_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Kpi_Missing_Title.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Kpi_Missing_Title.Height = 16;
            this.label_Kpi_Missing_Title.Name = "label_Kpi_Missing_Title";
            this.label_Kpi_Missing_Title.Tag = "eyebrow";
            this.label_Kpi_Missing_Title.Text = "UNMATCHED CRITERIA";

            this.label_Mismatched_Keywords_Num.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Mismatched_Keywords_Num.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Mismatched_Keywords_Num.Name = "label_Mismatched_Keywords_Num";
            this.label_Mismatched_Keywords_Num.Text = "0";
            this.label_Mismatched_Keywords_Num.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.label_Kpi_Missing_Sub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label_Kpi_Missing_Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label_Kpi_Missing_Sub.Height = 16;
            this.label_Kpi_Missing_Sub.Name = "label_Kpi_Missing_Sub";
            this.label_Kpi_Missing_Sub.Tag = "muted";
            this.label_Kpi_Missing_Sub.Text = "Missing across batch";

            // KPI Card 4
            this.card_Kpi_TopScore.BorderRadius = 10;
            this.card_Kpi_TopScore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Kpi_TopScore.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.card_Kpi_TopScore.Name = "card_Kpi_TopScore";
            this.card_Kpi_TopScore.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.card_Kpi_TopScore.Controls.Add(this.label_Top_Candidate_Sub);
            this.card_Kpi_TopScore.Controls.Add(this.label_Top_Score_Num);
            this.card_Kpi_TopScore.Controls.Add(this.label_Kpi_TopScore_Title);

            this.label_Kpi_TopScore_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Kpi_TopScore_Title.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Kpi_TopScore_Title.Height = 16;
            this.label_Kpi_TopScore_Title.Name = "label_Kpi_TopScore_Title";
            this.label_Kpi_TopScore_Title.Tag = "eyebrow";
            this.label_Kpi_TopScore_Title.Text = "TOP MATCH SCORE";

            this.label_Top_Score_Num.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Top_Score_Num.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Top_Score_Num.Name = "label_Top_Score_Num";
            this.label_Top_Score_Num.Tag = "accent";
            this.label_Top_Score_Num.Text = "—";
            this.label_Top_Score_Num.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.label_Top_Candidate_Sub.AutoEllipsis = true;
            this.label_Top_Candidate_Sub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label_Top_Candidate_Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label_Top_Candidate_Sub.Height = 16;
            this.label_Top_Candidate_Sub.Name = "label_Top_Candidate_Sub";
            this.label_Top_Candidate_Sub.Tag = "muted";
            this.label_Top_Candidate_Sub.Text = "Run ranking to score";

            //
            // tlp_PodiumRow
            //
            this.tlp_PodiumRow.BackColor = System.Drawing.Color.Transparent;
            this.tlp_PodiumRow.ColumnCount = 3;
            this.tlp_PodiumRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_PodiumRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_PodiumRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlp_PodiumRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_PodiumRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlp_PodiumRow.Name = "tlp_PodiumRow";
            this.tlp_PodiumRow.RowCount = 1;
            this.tlp_PodiumRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_PodiumRow.Controls.Add(this.card_Top1, 0, 0);
            this.tlp_PodiumRow.Controls.Add(this.card_Top2, 1, 0);
            this.tlp_PodiumRow.Controls.Add(this.card_Top3, 2, 0);

            // Podium #1
            this.card_Top1.BorderRadius = 10;
            this.card_Top1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Top1.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.card_Top1.Name = "card_Top1";
            this.card_Top1.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.card_Top1.Controls.Add(this.button_CV1_Open);
            this.card_Top1.Controls.Add(this.label_CV1_Name);
            this.card_Top1.Controls.Add(this.label_CV1_Score);
            this.card_Top1.Controls.Add(this.badge_Top1);

            this.badge_Top1.Location = new System.Drawing.Point(12, 10);
            this.badge_Top1.Name = "badge_Top1";
            this.badge_Top1.Size = new System.Drawing.Size(92, 22);
            this.badge_Top1.Text = "#1 TOP FIT";
            this.badge_Top1.Tone = "success";

            this.label_CV1_Score.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV1_Score.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.label_CV1_Score.Location = new System.Drawing.Point(120, 8);
            this.label_CV1_Score.Name = "label_CV1_Score";
            this.label_CV1_Score.Size = new System.Drawing.Size(120, 24);
            this.label_CV1_Score.Tag = "accent";
            this.label_CV1_Score.Text = "Score: —";
            this.label_CV1_Score.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.label_CV1_Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV1_Name.AutoEllipsis = true;
            this.label_CV1_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_CV1_Name.Location = new System.Drawing.Point(12, 38);
            this.label_CV1_Name.Name = "label_CV1_Name";
            this.label_CV1_Name.Size = new System.Drawing.Size(228, 22);
            this.label_CV1_Name.Text = "—";

            this.button_CV1_Open.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_CV1_Open.Enabled = false;
            this.button_CV1_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_CV1_Open.Location = new System.Drawing.Point(12, 66);
            this.button_CV1_Open.Name = "button_CV1_Open";
            this.button_CV1_Open.Size = new System.Drawing.Size(228, 28);
            this.button_CV1_Open.TabIndex = 22;
            this.button_CV1_Open.Tag = "secondary";
            this.button_CV1_Open.Text = "Open Top #1 PDF";
            this.button_CV1_Open.Click += new System.EventHandler(this.F_Button_Cv1_Open_Click);

            // Podium #2
            this.card_Top2.BorderRadius = 10;
            this.card_Top2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Top2.Margin = new System.Windows.Forms.Padding(4, 0, 8, 0);
            this.card_Top2.Name = "card_Top2";
            this.card_Top2.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.card_Top2.Controls.Add(this.button_CV2_Open);
            this.card_Top2.Controls.Add(this.label_CV2_Name);
            this.card_Top2.Controls.Add(this.label_CV2_Score);
            this.card_Top2.Controls.Add(this.badge_Top2);

            this.badge_Top2.Location = new System.Drawing.Point(12, 10);
            this.badge_Top2.Name = "badge_Top2";
            this.badge_Top2.Size = new System.Drawing.Size(96, 22);
            this.badge_Top2.Text = "#2 RUNNER";
            this.badge_Top2.Tone = "accent";

            this.label_CV2_Score.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV2_Score.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.label_CV2_Score.Location = new System.Drawing.Point(120, 8);
            this.label_CV2_Score.Name = "label_CV2_Score";
            this.label_CV2_Score.Size = new System.Drawing.Size(120, 24);
            this.label_CV2_Score.Tag = "accent";
            this.label_CV2_Score.Text = "Score: —";
            this.label_CV2_Score.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.label_CV2_Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV2_Name.AutoEllipsis = true;
            this.label_CV2_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_CV2_Name.Location = new System.Drawing.Point(12, 38);
            this.label_CV2_Name.Name = "label_CV2_Name";
            this.label_CV2_Name.Size = new System.Drawing.Size(228, 22);
            this.label_CV2_Name.Text = "—";

            this.button_CV2_Open.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_CV2_Open.Enabled = false;
            this.button_CV2_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_CV2_Open.Location = new System.Drawing.Point(12, 66);
            this.button_CV2_Open.Name = "button_CV2_Open";
            this.button_CV2_Open.Size = new System.Drawing.Size(228, 28);
            this.button_CV2_Open.TabIndex = 23;
            this.button_CV2_Open.Tag = "secondary";
            this.button_CV2_Open.Text = "Open Top #2 PDF";
            this.button_CV2_Open.Click += new System.EventHandler(this.F_Button_Cv2_Open_Click);

            // Podium #3
            this.card_Top3.BorderRadius = 10;
            this.card_Top3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Top3.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.card_Top3.Name = "card_Top3";
            this.card_Top3.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.card_Top3.Controls.Add(this.button_CV3_Open);
            this.card_Top3.Controls.Add(this.label_CV3_Name);
            this.card_Top3.Controls.Add(this.label_CV3_Score);
            this.card_Top3.Controls.Add(this.badge_Top3);

            this.badge_Top3.Location = new System.Drawing.Point(12, 10);
            this.badge_Top3.Name = "badge_Top3";
            this.badge_Top3.Size = new System.Drawing.Size(104, 22);
            this.badge_Top3.Text = "#3 SHORTLIST";
            this.badge_Top3.Tone = "neutral";

            this.label_CV3_Score.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV3_Score.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.label_CV3_Score.Location = new System.Drawing.Point(120, 8);
            this.label_CV3_Score.Name = "label_CV3_Score";
            this.label_CV3_Score.Size = new System.Drawing.Size(120, 24);
            this.label_CV3_Score.Tag = "accent";
            this.label_CV3_Score.Text = "Score: —";
            this.label_CV3_Score.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.label_CV3_Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV3_Name.AutoEllipsis = true;
            this.label_CV3_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_CV3_Name.Location = new System.Drawing.Point(12, 38);
            this.label_CV3_Name.Name = "label_CV3_Name";
            this.label_CV3_Name.Size = new System.Drawing.Size(228, 22);
            this.label_CV3_Name.Text = "—";

            this.button_CV3_Open.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_CV3_Open.Enabled = false;
            this.button_CV3_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_CV3_Open.Location = new System.Drawing.Point(12, 66);
            this.button_CV3_Open.Name = "button_CV3_Open";
            this.button_CV3_Open.Size = new System.Drawing.Size(228, 28);
            this.button_CV3_Open.TabIndex = 24;
            this.button_CV3_Open.Tag = "secondary";
            this.button_CV3_Open.Text = "Open Top #3 PDF";
            this.button_CV3_Open.Click += new System.EventHandler(this.F_Button_Cv3_Open_Click);

            //
            // tlp_Ranked_Main
            //
            this.tlp_Ranked_Main.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Ranked_Main.ColumnCount = 2;
            this.tlp_Ranked_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.tlp_Ranked_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39F));
            this.tlp_Ranked_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Ranked_Main.Name = "tlp_Ranked_Main";
            this.tlp_Ranked_Main.RowCount = 1;
            this.tlp_Ranked_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Ranked_Main.Controls.Add(this.card_Grid_Container, 0, 0);
            this.tlp_Ranked_Main.Controls.Add(this.tlp_Tab1_Right, 1, 0);

            //
            // card_Grid_Container
            //
            this.card_Grid_Container.BorderRadius = 10;
            this.card_Grid_Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Grid_Container.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.card_Grid_Container.Name = "card_Grid_Container";
            this.card_Grid_Container.Padding = new System.Windows.Forms.Padding(14);
            this.card_Grid_Container.Controls.Add(this.tlp_Grid_Inner);

            //
            // tlp_Grid_Inner
            //
            this.tlp_Grid_Inner.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Grid_Inner.ColumnCount = 1;
            this.tlp_Grid_Inner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Grid_Inner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Grid_Inner.Name = "tlp_Grid_Inner";
            this.tlp_Grid_Inner.RowCount = 3;
            this.tlp_Grid_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Grid_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlp_Grid_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Grid_Inner.Controls.Add(this.label_Grid_Eyebrow, 0, 0);
            this.tlp_Grid_Inner.Controls.Add(this.tlp_FilterBar, 0, 1);
            this.tlp_Grid_Inner.Controls.Add(this.dataGridView_Resumes, 0, 2);

            //
            // label_Grid_Eyebrow
            //
            this.label_Grid_Eyebrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Grid_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Grid_Eyebrow.Name = "label_Grid_Eyebrow";
            this.label_Grid_Eyebrow.Tag = "eyebrow";
            this.label_Grid_Eyebrow.Text = "CANDIDATE LEADERBOARD";

            //
            // tlp_FilterBar
            //
            this.tlp_FilterBar.BackColor = System.Drawing.Color.Transparent;
            this.tlp_FilterBar.ColumnCount = 4;
            this.tlp_FilterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlp_FilterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_FilterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlp_FilterBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlp_FilterBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_FilterBar.Name = "tlp_FilterBar";
            this.tlp_FilterBar.RowCount = 1;
            this.tlp_FilterBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_FilterBar.Controls.Add(this.pictureBox_Filter_Icon, 0, 0);
            this.tlp_FilterBar.Controls.Add(this.textBox_Filter_Candidates, 1, 0);
            this.tlp_FilterBar.Controls.Add(this.button_Clear_Filter, 2, 0);
            this.tlp_FilterBar.Controls.Add(this.label_Filter_Count, 3, 0);

            //
            // pictureBox_Filter_Icon
            //
            this.pictureBox_Filter_Icon.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Filter_Icon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox_Filter_Icon.Name = "pictureBox_Filter_Icon";
            this.pictureBox_Filter_Icon.Padding = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.pictureBox_Filter_Icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Filter_Icon.TabStop = false;

            //
            // textBox_Filter_Candidates
            //
            this.textBox_Filter_Candidates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Filter_Candidates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_Filter_Candidates.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBox_Filter_Candidates.Margin = new System.Windows.Forms.Padding(2, 4, 6, 4);
            this.textBox_Filter_Candidates.Name = "textBox_Filter_Candidates";
            this.textBox_Filter_Candidates.TabIndex = 25;
            this.textBox_Filter_Candidates.TextChanged += new System.EventHandler(this.F_TextBox_Filter_Candidates_Text_Changed);

            //
            // button_Clear_Filter
            //
            this.button_Clear_Filter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Clear_Filter.Enabled = false;
            this.button_Clear_Filter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.button_Clear_Filter.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.button_Clear_Filter.Name = "button_Clear_Filter";
            this.button_Clear_Filter.TabIndex = 26;
            this.button_Clear_Filter.Tag = "ghost";
            this.button_Clear_Filter.Text = "Clear";
            this.button_Clear_Filter.Click += new System.EventHandler(this.F_Button_Clear_Filter_Click);

            //
            // label_Filter_Count
            //
            this.label_Filter_Count.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Filter_Count.Font = new System.Drawing.Font("Consolas", 8.2F);
            this.label_Filter_Count.Name = "label_Filter_Count";
            this.label_Filter_Count.Tag = "muted";
            this.label_Filter_Count.Text = "0 shown";
            this.label_Filter_Count.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // dataGridView_Resumes
            //
            this.dataGridView_Resumes.AllowUserToAddRows = false;
            this.dataGridView_Resumes.AllowUserToDeleteRows = false;
            this.dataGridView_Resumes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Resumes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Resumes.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.dataGridView_Resumes.MultiSelect = false;
            this.dataGridView_Resumes.Name = "dataGridView_Resumes";
            this.dataGridView_Resumes.ReadOnly = true;
            this.dataGridView_Resumes.RowHeadersVisible = false;
            this.dataGridView_Resumes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Resumes.TabIndex = 27;
            this.dataGridView_Resumes.SelectionChanged += new System.EventHandler(this.F_Data_Grid_View_Resumes_Selection_Changed);
            this.dataGridView_Resumes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.F_DataGridView_Resumes_CellDoubleClick);
            this.dataGridView_Resumes.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.F_DataGridView_Resumes_DataBindingComplete);

            //
            // tlp_Tab1_Right
            //
            this.tlp_Tab1_Right.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Tab1_Right.ColumnCount = 1;
            this.tlp_Tab1_Right.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Tab1_Right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Tab1_Right.Name = "tlp_Tab1_Right";
            this.tlp_Tab1_Right.RowCount = 2;
            this.tlp_Tab1_Right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Tab1_Right.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tlp_Tab1_Right.Controls.Add(this.card_Selected_Candidate, 0, 0);
            this.tlp_Tab1_Right.Controls.Add(this.card_Save_Shortlist, 0, 1);

            //
            // card_Selected_Candidate
            //
            this.card_Selected_Candidate.BorderRadius = 10;
            this.card_Selected_Candidate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Selected_Candidate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.card_Selected_Candidate.Name = "card_Selected_Candidate";
            this.card_Selected_Candidate.Padding = new System.Windows.Forms.Padding(14);
            this.card_Selected_Candidate.Controls.Add(this.tlp_Selected_Inner);

            //
            // tlp_Selected_Inner
            //
            this.tlp_Selected_Inner.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Selected_Inner.ColumnCount = 1;
            this.tlp_Selected_Inner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Selected_Inner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Selected_Inner.Name = "tlp_Selected_Inner";
            this.tlp_Selected_Inner.RowCount = 7;
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 6F));
            this.tlp_Selected_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlp_Selected_Inner.Controls.Add(this.panel_Selected_Header, 0, 0);
            this.tlp_Selected_Inner.Controls.Add(this.label_Matched_Sub, 0, 1);
            this.tlp_Selected_Inner.Controls.Add(this.listBox_Mathces_Keywords, 0, 2);
            this.tlp_Selected_Inner.Controls.Add(this.label_Missing_Sub, 0, 3);
            this.tlp_Selected_Inner.Controls.Add(this.listBox_Mismatched_Keywords, 0, 4);
            this.tlp_Selected_Inner.Controls.Add(this.tlp_Selected_Actions, 0, 6);

            //
            // panel_Selected_Header
            //
            this.panel_Selected_Header.BackColor = System.Drawing.Color.Transparent;
            this.panel_Selected_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Selected_Header.Name = "panel_Selected_Header";
            this.panel_Selected_Header.Controls.Add(this.label_Matches_Num);
            this.panel_Selected_Header.Controls.Add(this.label_CV_Score);
            this.panel_Selected_Header.Controls.Add(this.label_CV_Name);
            this.panel_Selected_Header.Controls.Add(this.label_Selected_Eyebrow);

            this.label_Selected_Eyebrow.AutoSize = true;
            this.label_Selected_Eyebrow.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Selected_Eyebrow.Location = new System.Drawing.Point(0, 0);
            this.label_Selected_Eyebrow.Name = "label_Selected_Eyebrow";
            this.label_Selected_Eyebrow.Tag = "eyebrow";
            this.label_Selected_Eyebrow.Text = "SELECTED CANDIDATE";

            this.label_CV_Score.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV_Score.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_CV_Score.Location = new System.Drawing.Point(160, 0);
            this.label_CV_Score.Name = "label_CV_Score";
            this.label_CV_Score.Size = new System.Drawing.Size(110, 18);
            this.label_CV_Score.Tag = "accent";
            this.label_CV_Score.Text = "Score: —";
            this.label_CV_Score.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.label_CV_Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_CV_Name.AutoEllipsis = true;
            this.label_CV_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label_CV_Name.Location = new System.Drawing.Point(0, 20);
            this.label_CV_Name.Name = "label_CV_Name";
            this.label_CV_Name.Size = new System.Drawing.Size(210, 22);
            this.label_CV_Name.Text = "Select a candidate row";

            this.label_Matches_Num.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_Matches_Num.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Bold);
            this.label_Matches_Num.Location = new System.Drawing.Point(214, 21);
            this.label_Matches_Num.Name = "label_Matches_Num";
            this.label_Matches_Num.Size = new System.Drawing.Size(56, 20);
            this.label_Matches_Num.Tag = "muted";
            this.label_Matches_Num.Text = "0";
            this.label_Matches_Num.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // label_Matched_Sub
            //
            this.label_Matched_Sub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Matched_Sub.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.label_Matched_Sub.Name = "label_Matched_Sub";
            this.label_Matched_Sub.Tag = "secondary";
            this.label_Matched_Sub.Text = "Matched Keywords";
            this.label_Matched_Sub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // listBox_Mathces_Keywords
            //
            this.listBox_Mathces_Keywords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox_Mathces_Keywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_Mathces_Keywords.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listBox_Mathces_Keywords.IntegralHeight = false;
            this.listBox_Mathces_Keywords.ItemHeight = 19;
            this.listBox_Mathces_Keywords.Name = "listBox_Mathces_Keywords";
            this.listBox_Mathces_Keywords.TabIndex = 28;

            //
            // label_Missing_Sub
            //
            this.label_Missing_Sub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Missing_Sub.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.label_Missing_Sub.Name = "label_Missing_Sub";
            this.label_Missing_Sub.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label_Missing_Sub.Tag = "secondary";
            this.label_Missing_Sub.Text = "Unmatched Batch Criteria";
            this.label_Missing_Sub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // listBox_Mismatched_Keywords
            //
            this.listBox_Mismatched_Keywords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox_Mismatched_Keywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_Mismatched_Keywords.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listBox_Mismatched_Keywords.IntegralHeight = false;
            this.listBox_Mismatched_Keywords.ItemHeight = 19;
            this.listBox_Mismatched_Keywords.Name = "listBox_Mismatched_Keywords";
            this.listBox_Mismatched_Keywords.TabIndex = 29;

            //
            // tlp_Selected_Actions
            //
            this.tlp_Selected_Actions.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Selected_Actions.ColumnCount = 2;
            this.tlp_Selected_Actions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlp_Selected_Actions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlp_Selected_Actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Selected_Actions.Name = "tlp_Selected_Actions";
            this.tlp_Selected_Actions.RowCount = 1;
            this.tlp_Selected_Actions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Selected_Actions.Controls.Add(this.button_CV_Open, 0, 0);
            this.tlp_Selected_Actions.Controls.Add(this.button_Go_Ai_Audit, 1, 0);

            this.button_CV_Open.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_CV_Open.Enabled = false;
            this.button_CV_Open.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_CV_Open.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.button_CV_Open.Name = "button_CV_Open";
            this.button_CV_Open.TabIndex = 30;
            this.button_CV_Open.Tag = "secondary";
            this.button_CV_Open.Text = "Open PDF";
            this.button_CV_Open.Click += new System.EventHandler(this.F_Button_Cv_Open_Click);

            this.button_Go_Ai_Audit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Go_Ai_Audit.Enabled = false;
            this.button_Go_Ai_Audit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Go_Ai_Audit.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.button_Go_Ai_Audit.Name = "button_Go_Ai_Audit";
            this.button_Go_Ai_Audit.TabIndex = 31;
            this.button_Go_Ai_Audit.Tag = "primary";
            this.button_Go_Ai_Audit.Text = "AI Audit →";
            this.button_Go_Ai_Audit.Click += new System.EventHandler(this.F_Button_Top_Ai_Audit_Click);

            //
            // card_Save_Shortlist
            //
            this.card_Save_Shortlist.BorderRadius = 10;
            this.card_Save_Shortlist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Save_Shortlist.Name = "card_Save_Shortlist";
            this.card_Save_Shortlist.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.card_Save_Shortlist.Controls.Add(this.tlp_Save_Inner);

            this.tlp_Save_Inner.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Save_Inner.ColumnCount = 1;
            this.tlp_Save_Inner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Save_Inner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Save_Inner.Name = "tlp_Save_Inner";
            this.tlp_Save_Inner.RowCount = 3;
            this.tlp_Save_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Save_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlp_Save_Inner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Save_Inner.Controls.Add(this.label_Save_Eyebrow, 0, 0);
            this.tlp_Save_Inner.Controls.Add(this.textBox_Folder_Name, 0, 1);
            this.tlp_Save_Inner.Controls.Add(this.button_Save, 0, 2);

            this.label_Save_Eyebrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Save_Eyebrow.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Bold);
            this.label_Save_Eyebrow.Name = "label_Save_Eyebrow";
            this.label_Save_Eyebrow.Tag = "eyebrow";
            this.label_Save_Eyebrow.Text = "EXPORT SHORTLIST FOLDER";

            this.textBox_Folder_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Folder_Name.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBox_Folder_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_Folder_Name.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBox_Folder_Name.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.textBox_Folder_Name.Name = "textBox_Folder_Name";
            this.textBox_Folder_Name.TabIndex = 32;
            this.textBox_Folder_Name.TextChanged += new System.EventHandler(this.F_Text_Box_Folder_Name_Text_Changed);

            this.button_Save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Save.Enabled = false;
            this.button_Save.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Save.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.button_Save.Name = "button_Save";
            this.button_Save.TabIndex = 33;
            this.button_Save.Tag = "primary";
            this.button_Save.Text = "Save Ranked PDFs";
            this.button_Save.Click += new System.EventHandler(this.F_Button_Save_Click);

            //
            // tabPage_Agentic
            //
            this.tabPage_Agentic.Name = "tabPage_Agentic";
            this.tabPage_Agentic.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tabPage_Agentic.Text = "Agentic Gemini 3.8 Audit";
            this.tabPage_Agentic.Controls.Add(this.tlp_Agentic_Root);

            //
            // tlp_Agentic_Root
            //
            this.tlp_Agentic_Root.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Agentic_Root.ColumnCount = 1;
            this.tlp_Agentic_Root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Agentic_Root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Agentic_Root.Name = "tlp_Agentic_Root";
            this.tlp_Agentic_Root.RowCount = 2;
            this.tlp_Agentic_Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tlp_Agentic_Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Agentic_Root.Controls.Add(this.card_Agentic_Toolbar, 0, 0);
            this.tlp_Agentic_Root.Controls.Add(this.tlp_Agentic_Body, 0, 1);

            //
            // card_Agentic_Toolbar
            //
            this.card_Agentic_Toolbar.BorderRadius = 10;
            this.card_Agentic_Toolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Agentic_Toolbar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.card_Agentic_Toolbar.Name = "card_Agentic_Toolbar";
            this.card_Agentic_Toolbar.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.card_Agentic_Toolbar.Controls.Add(this.tlp_Agentic_Toolbar);

            this.tlp_Agentic_Toolbar.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Agentic_Toolbar.ColumnCount = 2;
            this.tlp_Agentic_Toolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Agentic_Toolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tlp_Agentic_Toolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Agentic_Toolbar.Name = "tlp_Agentic_Toolbar";
            this.tlp_Agentic_Toolbar.RowCount = 1;
            this.tlp_Agentic_Toolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Agentic_Toolbar.Controls.Add(this.flow_Agentic_Meta, 0, 0);
            this.tlp_Agentic_Toolbar.Controls.Add(this.flow_Agentic_Actions, 1, 0);

            this.flow_Agentic_Meta.BackColor = System.Drawing.Color.Transparent;
            this.flow_Agentic_Meta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow_Agentic_Meta.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flow_Agentic_Meta.Name = "flow_Agentic_Meta";
            this.flow_Agentic_Meta.WrapContents = false;
            this.flow_Agentic_Meta.Controls.Add(this.label_Audit_Selected_Cv);
            this.flow_Agentic_Meta.Controls.Add(this.badge_Audit_Decision);
            this.flow_Agentic_Meta.Controls.Add(this.badge_Audit_Score);
            this.flow_Agentic_Meta.Controls.Add(this.badge_Audit_Security);
            this.flow_Agentic_Meta.Controls.Add(this.label_Agent_Mode);

            this.label_Audit_Selected_Cv.AutoSize = true;
            this.label_Audit_Selected_Cv.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label_Audit_Selected_Cv.Margin = new System.Windows.Forms.Padding(0, 7, 10, 0);
            this.label_Audit_Selected_Cv.Name = "label_Audit_Selected_Cv";
            this.label_Audit_Selected_Cv.Text = "Candidate: —";

            this.badge_Audit_Decision.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
            this.badge_Audit_Decision.Name = "badge_Audit_Decision";
            this.badge_Audit_Decision.Text = "Not Evaluated";
            this.badge_Audit_Decision.Tone = "neutral";

            this.badge_Audit_Score.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
            this.badge_Audit_Score.Name = "badge_Audit_Score";
            this.badge_Audit_Score.Text = "— / 100";
            this.badge_Audit_Score.Tone = "neutral";

            this.badge_Audit_Security.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
            this.badge_Audit_Security.Name = "badge_Audit_Security";
            this.badge_Audit_Security.Text = "Audit OK";
            this.badge_Audit_Security.Tone = "success";
            this.badge_Audit_Security.Visible = false;

            this.label_Agent_Mode.AutoSize = true;
            this.label_Agent_Mode.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label_Agent_Mode.Margin = new System.Windows.Forms.Padding(4, 9, 0, 0);
            this.label_Agent_Mode.Name = "label_Agent_Mode";
            this.label_Agent_Mode.Tag = "muted";
            this.label_Agent_Mode.Text = "Mode: Offline Fallback";

            this.flow_Agentic_Actions.BackColor = System.Drawing.Color.Transparent;
            this.flow_Agentic_Actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow_Agentic_Actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow_Agentic_Actions.Name = "flow_Agentic_Actions";
            this.flow_Agentic_Actions.WrapContents = false;
            this.flow_Agentic_Actions.Controls.Add(this.button_Export_Agent_Report);
            this.flow_Agentic_Actions.Controls.Add(this.button_Cancel_Agentic);
            this.flow_Agentic_Actions.Controls.Add(this.button_Agentic_Evaluate);

            this.button_Export_Agent_Report.Enabled = false;
            this.button_Export_Agent_Report.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Export_Agent_Report.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.button_Export_Agent_Report.Name = "button_Export_Agent_Report";
            this.button_Export_Agent_Report.Size = new System.Drawing.Size(112, 32);
            this.button_Export_Agent_Report.TabIndex = 42;
            this.button_Export_Agent_Report.Tag = "secondary";
            this.button_Export_Agent_Report.Text = "Export Report";
            this.button_Export_Agent_Report.Click += new System.EventHandler(this.F_Button_Export_Agent_Report_Click);

            this.button_Cancel_Agentic.Enabled = false;
            this.button_Cancel_Agentic.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Cancel_Agentic.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.button_Cancel_Agentic.Name = "button_Cancel_Agentic";
            this.button_Cancel_Agentic.Size = new System.Drawing.Size(78, 32);
            this.button_Cancel_Agentic.TabIndex = 41;
            this.button_Cancel_Agentic.Tag = "danger";
            this.button_Cancel_Agentic.Text = "Cancel";
            this.button_Cancel_Agentic.Click += new System.EventHandler(this.F_Button_Cancel_Agentic_Click);

            this.button_Agentic_Evaluate.Enabled = false;
            this.button_Agentic_Evaluate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.button_Agentic_Evaluate.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.button_Agentic_Evaluate.Name = "button_Agentic_Evaluate";
            this.button_Agentic_Evaluate.Size = new System.Drawing.Size(148, 32);
            this.button_Agentic_Evaluate.TabIndex = 40;
            this.button_Agentic_Evaluate.Tag = "primary";
            this.button_Agentic_Evaluate.Text = "Evaluate CV (Ctrl+E)";
            this.button_Agentic_Evaluate.Click += new System.EventHandler(this.F_Button_Agentic_Evaluate_Click);

            //
            // tlp_Agentic_Body
            //
            this.tlp_Agentic_Body.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Agentic_Body.ColumnCount = 2;
            this.tlp_Agentic_Body.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlp_Agentic_Body.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlp_Agentic_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Agentic_Body.Name = "tlp_Agentic_Body";
            this.tlp_Agentic_Body.RowCount = 1;
            this.tlp_Agentic_Body.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Agentic_Body.Controls.Add(this.card_Job_Description, 0, 0);
            this.tlp_Agentic_Body.Controls.Add(this.card_Agent_Report, 1, 0);

            //
            // card_Job_Description
            //
            this.card_Job_Description.BorderRadius = 10;
            this.card_Job_Description.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Job_Description.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.card_Job_Description.Name = "card_Job_Description";
            this.card_Job_Description.Padding = new System.Windows.Forms.Padding(14);
            this.card_Job_Description.Controls.Add(this.textBox_Job_Description);
            this.card_Job_Description.Controls.Add(this.label_JobDesc_Eyebrow);

            this.label_JobDesc_Eyebrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_JobDesc_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_JobDesc_Eyebrow.Height = 24;
            this.label_JobDesc_Eyebrow.Name = "label_JobDesc_Eyebrow";
            this.label_JobDesc_Eyebrow.Tag = "eyebrow";
            this.label_JobDesc_Eyebrow.Text = "JOB DESCRIPTION & ROLE RUBRIC";

            this.textBox_Job_Description.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Job_Description.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_Job_Description.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.textBox_Job_Description.Multiline = true;
            this.textBox_Job_Description.Name = "textBox_Job_Description";
            this.textBox_Job_Description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_Job_Description.TabIndex = 43;

            //
            // card_Agent_Report
            //
            this.card_Agent_Report.BorderRadius = 10;
            this.card_Agent_Report.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Agent_Report.Name = "card_Agent_Report";
            this.card_Agent_Report.Padding = new System.Windows.Forms.Padding(14);
            this.card_Agent_Report.Controls.Add(this.richTextBox_Agent_Report);
            this.card_Agent_Report.Controls.Add(this.label_AgentReport_Eyebrow);

            this.label_AgentReport_Eyebrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_AgentReport_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_AgentReport_Eyebrow.Height = 24;
            this.label_AgentReport_Eyebrow.Name = "label_AgentReport_Eyebrow";
            this.label_AgentReport_Eyebrow.Tag = "eyebrow";
            this.label_AgentReport_Eyebrow.Text = "EVIDENCE-GROUNDED AUDIT REPORT";

            this.richTextBox_Agent_Report.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox_Agent_Report.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox_Agent_Report.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.richTextBox_Agent_Report.Name = "richTextBox_Agent_Report";
            this.richTextBox_Agent_Report.ReadOnly = true;
            this.richTextBox_Agent_Report.TabIndex = 44;
            this.richTextBox_Agent_Report.Text = "";

            //
            // tabPage_Matrix
            //
            this.tabPage_Matrix.Name = "tabPage_Matrix";
            this.tabPage_Matrix.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tabPage_Matrix.Text = "Comparison Matrix & Scorecard";
            this.tabPage_Matrix.Controls.Add(this.tlp_Matrix_Root);

            //
            // tlp_Matrix_Root
            //
            this.tlp_Matrix_Root.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Matrix_Root.ColumnCount = 1;
            this.tlp_Matrix_Root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Matrix_Root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Matrix_Root.Name = "tlp_Matrix_Root";
            this.tlp_Matrix_Root.RowCount = 2;
            this.tlp_Matrix_Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tlp_Matrix_Root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Matrix_Root.Controls.Add(this.card_Matrix_Toolbar, 0, 0);
            this.tlp_Matrix_Root.Controls.Add(this.tlp_Matrix_Body, 0, 1);

            //
            // card_Matrix_Toolbar
            //
            this.card_Matrix_Toolbar.BorderRadius = 10;
            this.card_Matrix_Toolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Matrix_Toolbar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.card_Matrix_Toolbar.Name = "card_Matrix_Toolbar";
            this.card_Matrix_Toolbar.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.card_Matrix_Toolbar.Controls.Add(this.tlp_Matrix_Toolbar);

            this.tlp_Matrix_Toolbar.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Matrix_Toolbar.ColumnCount = 2;
            this.tlp_Matrix_Toolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Matrix_Toolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 430F));
            this.tlp_Matrix_Toolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Matrix_Toolbar.Name = "tlp_Matrix_Toolbar";
            this.tlp_Matrix_Toolbar.RowCount = 1;
            this.tlp_Matrix_Toolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Matrix_Toolbar.Controls.Add(this.flow_Matrix_Left, 0, 0);
            this.tlp_Matrix_Toolbar.Controls.Add(this.flow_Matrix_Right, 1, 0);

            this.flow_Matrix_Left.BackColor = System.Drawing.Color.Transparent;
            this.flow_Matrix_Left.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow_Matrix_Left.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flow_Matrix_Left.Name = "flow_Matrix_Left";
            this.flow_Matrix_Left.WrapContents = false;
            this.flow_Matrix_Left.Controls.Add(this.label_Compare_Count);
            this.flow_Matrix_Left.Controls.Add(this.numericUpDown_Compare_Count);
            this.flow_Matrix_Left.Controls.Add(this.checkBox_Highlight_Diff);
            this.flow_Matrix_Left.Controls.Add(this.label_Matrix_Progress);

            this.label_Compare_Count.AutoSize = true;
            this.label_Compare_Count.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label_Compare_Count.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.label_Compare_Count.Name = "label_Compare_Count";
            this.label_Compare_Count.Tag = "secondary";
            this.label_Compare_Count.Text = "Candidates:";

            this.numericUpDown_Compare_Count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown_Compare_Count.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDown_Compare_Count.Margin = new System.Windows.Forms.Padding(0, 5, 14, 0);
            this.numericUpDown_Compare_Count.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numericUpDown_Compare_Count.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numericUpDown_Compare_Count.Name = "numericUpDown_Compare_Count";
            this.numericUpDown_Compare_Count.Size = new System.Drawing.Size(58, 25);
            this.numericUpDown_Compare_Count.TabIndex = 50;
            this.numericUpDown_Compare_Count.Value = new decimal(new int[] { 4, 0, 0, 0 });

            this.checkBox_Highlight_Diff.AutoSize = true;
            this.checkBox_Highlight_Diff.Checked = true;
            this.checkBox_Highlight_Diff.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_Highlight_Diff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox_Highlight_Diff.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBox_Highlight_Diff.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
            this.checkBox_Highlight_Diff.Name = "checkBox_Highlight_Diff";
            this.checkBox_Highlight_Diff.TabIndex = 51;
            this.checkBox_Highlight_Diff.Text = "Highlight Differences";
            this.checkBox_Highlight_Diff.CheckedChanged += new System.EventHandler(this.F_CheckBox_Highlight_Diff_CheckedChanged);

            this.label_Matrix_Progress.AutoSize = true;
            this.label_Matrix_Progress.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label_Matrix_Progress.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.label_Matrix_Progress.Name = "label_Matrix_Progress";
            this.label_Matrix_Progress.Tag = "muted";
            this.label_Matrix_Progress.Text = "Ready";

            this.flow_Matrix_Right.BackColor = System.Drawing.Color.Transparent;
            this.flow_Matrix_Right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow_Matrix_Right.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow_Matrix_Right.Name = "flow_Matrix_Right";
            this.flow_Matrix_Right.WrapContents = false;
            this.flow_Matrix_Right.Controls.Add(this.button_Export_Matrix_Pdf);
            this.flow_Matrix_Right.Controls.Add(this.button_Export_Matrix_Html);
            this.flow_Matrix_Right.Controls.Add(this.button_Cancel_Matrix);
            this.flow_Matrix_Right.Controls.Add(this.button_Build_Matrix);

            this.button_Export_Matrix_Pdf.Enabled = false;
            this.button_Export_Matrix_Pdf.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Export_Matrix_Pdf.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.button_Export_Matrix_Pdf.Name = "button_Export_Matrix_Pdf";
            this.button_Export_Matrix_Pdf.Size = new System.Drawing.Size(92, 32);
            this.button_Export_Matrix_Pdf.TabIndex = 55;
            this.button_Export_Matrix_Pdf.Tag = "secondary";
            this.button_Export_Matrix_Pdf.Text = "Export PDF";
            this.button_Export_Matrix_Pdf.Click += new System.EventHandler(this.F_Button_Export_Matrix_Pdf_Click);

            this.button_Export_Matrix_Html.Enabled = false;
            this.button_Export_Matrix_Html.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Export_Matrix_Html.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.button_Export_Matrix_Html.Name = "button_Export_Matrix_Html";
            this.button_Export_Matrix_Html.Size = new System.Drawing.Size(98, 32);
            this.button_Export_Matrix_Html.TabIndex = 54;
            this.button_Export_Matrix_Html.Tag = "secondary";
            this.button_Export_Matrix_Html.Text = "Export HTML";
            this.button_Export_Matrix_Html.Click += new System.EventHandler(this.F_Button_Export_Matrix_Html_Click);

            this.button_Cancel_Matrix.Enabled = false;
            this.button_Cancel_Matrix.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Cancel_Matrix.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.button_Cancel_Matrix.Name = "button_Cancel_Matrix";
            this.button_Cancel_Matrix.Size = new System.Drawing.Size(74, 32);
            this.button_Cancel_Matrix.TabIndex = 53;
            this.button_Cancel_Matrix.Tag = "danger";
            this.button_Cancel_Matrix.Text = "Cancel";
            this.button_Cancel_Matrix.Click += new System.EventHandler(this.F_Button_Cancel_Matrix_Click);

            this.button_Build_Matrix.Enabled = false;
            this.button_Build_Matrix.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this.button_Build_Matrix.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.button_Build_Matrix.Name = "button_Build_Matrix";
            this.button_Build_Matrix.Size = new System.Drawing.Size(136, 32);
            this.button_Build_Matrix.TabIndex = 52;
            this.button_Build_Matrix.Tag = "primary";
            this.button_Build_Matrix.Text = "Build Matrix (Ctrl+M)";
            this.button_Build_Matrix.Click += new System.EventHandler(this.F_Button_Build_Matrix_Click);

            //
            // tlp_Matrix_Body
            //
            this.tlp_Matrix_Body.BackColor = System.Drawing.Color.Transparent;
            this.tlp_Matrix_Body.ColumnCount = 1;
            this.tlp_Matrix_Body.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Matrix_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Matrix_Body.Name = "tlp_Matrix_Body";
            this.tlp_Matrix_Body.RowCount = 2;
            this.tlp_Matrix_Body.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlp_Matrix_Body.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlp_Matrix_Body.Controls.Add(this.card_Matrix_Grid, 0, 0);
            this.tlp_Matrix_Body.Controls.Add(this.card_Matrix_Inspector, 0, 1);

            //
            // card_Matrix_Grid
            //
            this.card_Matrix_Grid.BorderRadius = 10;
            this.card_Matrix_Grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Matrix_Grid.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.card_Matrix_Grid.Name = "card_Matrix_Grid";
            this.card_Matrix_Grid.Padding = new System.Windows.Forms.Padding(14);
            this.card_Matrix_Grid.Controls.Add(this.dataGridView_Matrix);
            this.card_Matrix_Grid.Controls.Add(this.panel_Matrix_Grid_Header);

            this.panel_Matrix_Grid_Header.BackColor = System.Drawing.Color.Transparent;
            this.panel_Matrix_Grid_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Matrix_Grid_Header.Height = 24;
            this.panel_Matrix_Grid_Header.Name = "panel_Matrix_Grid_Header";
            this.panel_Matrix_Grid_Header.Controls.Add(this.label_Matrix_Summary);
            this.panel_Matrix_Grid_Header.Controls.Add(this.label_Matrix_Eyebrow);

            this.label_Matrix_Eyebrow.AutoSize = true;
            this.label_Matrix_Eyebrow.Dock = System.Windows.Forms.DockStyle.Left;
            this.label_Matrix_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Matrix_Eyebrow.Name = "label_Matrix_Eyebrow";
            this.label_Matrix_Eyebrow.Tag = "eyebrow";
            this.label_Matrix_Eyebrow.Text = "SIDE-BY-SIDE RUBRIC MATRIX";

            this.label_Matrix_Summary.AutoSize = true;
            this.label_Matrix_Summary.Dock = System.Windows.Forms.DockStyle.Right;
            this.label_Matrix_Summary.Font = new System.Drawing.Font("Consolas", 8.2F);
            this.label_Matrix_Summary.Name = "label_Matrix_Summary";
            this.label_Matrix_Summary.Tag = "muted";
            this.label_Matrix_Summary.Text = "Click Build Matrix to compare top candidates";

            this.dataGridView_Matrix.AllowUserToAddRows = false;
            this.dataGridView_Matrix.AllowUserToDeleteRows = false;
            this.dataGridView_Matrix.AllowUserToOrderColumns = false;
            this.dataGridView_Matrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Matrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Matrix.MultiSelect = false;
            this.dataGridView_Matrix.Name = "dataGridView_Matrix";
            this.dataGridView_Matrix.ReadOnly = true;
            this.dataGridView_Matrix.RowHeadersVisible = false;
            this.dataGridView_Matrix.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView_Matrix.TabIndex = 56;
            this.dataGridView_Matrix.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.F_DataGridView_Matrix_CellClick);
            this.dataGridView_Matrix.SelectionChanged += new System.EventHandler(this.F_DataGridView_Matrix_SelectionChanged);

            //
            // card_Matrix_Inspector
            //
            this.card_Matrix_Inspector.BorderRadius = 10;
            this.card_Matrix_Inspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_Matrix_Inspector.Name = "card_Matrix_Inspector";
            this.card_Matrix_Inspector.Padding = new System.Windows.Forms.Padding(14);
            this.card_Matrix_Inspector.Controls.Add(this.richTextBox_Matrix_Inspector);
            this.card_Matrix_Inspector.Controls.Add(this.label_Inspector_Eyebrow);

            this.label_Inspector_Eyebrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Inspector_Eyebrow.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Bold);
            this.label_Inspector_Eyebrow.Height = 24;
            this.label_Inspector_Eyebrow.Name = "label_Inspector_Eyebrow";
            this.label_Inspector_Eyebrow.Tag = "eyebrow";
            this.label_Inspector_Eyebrow.Text = "CELL INSPECTOR — VERIFIED QUOTE & TARGETED INTERVIEW QUESTION";

            this.richTextBox_Matrix_Inspector.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox_Matrix_Inspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox_Matrix_Inspector.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.richTextBox_Matrix_Inspector.Name = "richTextBox_Matrix_Inspector";
            this.richTextBox_Matrix_Inspector.ReadOnly = true;
            this.richTextBox_Matrix_Inspector.TabIndex = 57;
            this.richTextBox_Matrix_Inspector.Text = "Select any cell in the comparison matrix above to inspect the verified verbatim CV quote, rationale, and targeted interview question.";

            //
            // Context Menus (File / Account / Help)
            //
            this.contextMenuStrip_File.Name = "contextMenuStrip_File";
            this.contextMenuStrip_File.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItem_File_Open,
                this.menuItem_File_Close,
                this.menuItem_File_Save,
                new System.Windows.Forms.ToolStripSeparator(),
                this.menuItem_File_Settings,
                this.menuItem_File_Clear,
                new System.Windows.Forms.ToolStripSeparator(),
                this.menuItem_File_Exit
            });

            this.menuItem_File_Open.Name = "menuItem_File_Open";
            this.menuItem_File_Open.ShortcutKeyDisplayString = "Ctrl+O";
            this.menuItem_File_Open.Text = "Open Resume Folder...";
            this.menuItem_File_Open.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Open_Click);

            this.menuItem_File_Close.Name = "menuItem_File_Close";
            this.menuItem_File_Close.Text = "Close Folder";
            this.menuItem_File_Close.Click += new System.EventHandler(this.F_Form_Clear);

            this.menuItem_File_Save.Name = "menuItem_File_Save";
            this.menuItem_File_Save.Text = "Save Shortlisted CVs...";
            this.menuItem_File_Save.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Save_Click);

            this.menuItem_File_Settings.Name = "menuItem_File_Settings";
            this.menuItem_File_Settings.ShortcutKeyDisplayString = "Ctrl+,";
            this.menuItem_File_Settings.Text = "Settings & API Key...";
            this.menuItem_File_Settings.Click += new System.EventHandler(this.F_Open_Settings_Click);

            this.menuItem_File_Clear.Name = "menuItem_File_Clear";
            this.menuItem_File_Clear.Text = "Reset Workspace";
            this.menuItem_File_Clear.Click += new System.EventHandler(this.F_Form_Clear);

            this.menuItem_File_Exit.Name = "menuItem_File_Exit";
            this.menuItem_File_Exit.Text = "Exit";
            this.menuItem_File_Exit.Click += new System.EventHandler(this.F_Form_Exit);

            this.contextMenuStrip_Account.Name = "contextMenuStrip_Account";
            this.contextMenuStrip_Account.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItem_Account_Settings,
                new System.Windows.Forms.ToolStripSeparator(),
                this.menuItem_Account_SignIn,
                this.menuItem_Account_Create,
                this.menuItem_Account_ResetPassword
            });

            this.menuItem_Account_Settings.Name = "menuItem_Account_Settings";
            this.menuItem_Account_Settings.Text = "Session Gemini API Key & Preferences...";
            this.menuItem_Account_Settings.Click += new System.EventHandler(this.F_Open_Settings_Click);

            this.menuItem_Account_SignIn.Name = "menuItem_Account_SignIn";
            this.menuItem_Account_SignIn.Text = "Sign In / Switch Account...";
            this.menuItem_Account_SignIn.Click += new System.EventHandler(this.F_MenuItem_Account_SignIn_Click);

            this.menuItem_Account_Create.Name = "menuItem_Account_Create";
            this.menuItem_Account_Create.Text = "Create New Account...";
            this.menuItem_Account_Create.Click += new System.EventHandler(this.F_MenuItem_Account_Create_Click);

            this.menuItem_Account_ResetPassword.Name = "menuItem_Account_ResetPassword";
            this.menuItem_Account_ResetPassword.Text = "Reset Password...";
            this.menuItem_Account_ResetPassword.Click += new System.EventHandler(this.F_MenuItem_Account_ResetPassword_Click);

            this.contextMenuStrip_Help.Name = "contextMenuStrip_Help";
            this.contextMenuStrip_Help.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuItem_Help_Started,
                this.menuItem_Help_Tips,
                new System.Windows.Forms.ToolStripSeparator(),
                this.menuItem_Help_Feedback,
                this.menuItem_Help_Support,
                new System.Windows.Forms.ToolStripSeparator(),
                this.menuItem_Help_About
            });

            this.menuItem_Help_Started.Name = "menuItem_Help_Started";
            this.menuItem_Help_Started.Text = "Getting Started";
            this.menuItem_Help_Started.Click += new System.EventHandler(this.F_MenuItem_Help_Started_Click);

            this.menuItem_Help_Tips.Name = "menuItem_Help_Tips";
            this.menuItem_Help_Tips.Text = "Keyboard Shortcuts & ATS Tips";
            this.menuItem_Help_Tips.Click += new System.EventHandler(this.F_MenuItem_Help_Tips_Click);

            this.menuItem_Help_Feedback.Name = "menuItem_Help_Feedback";
            this.menuItem_Help_Feedback.Text = "Send Feedback";
            this.menuItem_Help_Feedback.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Feedback_Click);

            this.menuItem_Help_Support.Name = "menuItem_Help_Support";
            this.menuItem_Help_Support.Text = "Support (GitHub)";
            this.menuItem_Help_Support.Click += new System.EventHandler(this.F_Tool_Strip_Menu_Item_Support_Click);

            this.menuItem_Help_About.Name = "menuItem_Help_About";
            this.menuItem_Help_About.Text = "About CV Analyser";
            this.menuItem_Help_About.Click += new System.EventHandler(this.F_MenuItem_Help_About_Click);

            //
            // Dialogs
            //
            this.folderBrowserDialog_Open.Description = "Select the folder containing candidate PDF resumes";
            this.folderBrowserDialog_Open.RootFolder = System.Environment.SpecialFolder.MyComputer;
            this.folderBrowserDialog_Open.ShowNewFolderButton = false;

            this.saveFileDialog_Agent_Report.Filter = "HTML5 Scorecard (*.html)|*.html|PDF Hiring Report (*.pdf)|*.pdf|Markdown Report (*.md)|*.md|JSON Report (*.json)|*.json";
            this.saveFileDialog_Agent_Report.Title = "Export Agentic Evaluation Report";

            this.saveFileDialog_Matrix.Title = "Export Candidate Comparison Scorecard";

            //
            // C_Analyser
            //
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1360, 860);
            this.Controls.Add(this.panel_Body);
            this.Controls.Add(this.panel_StatusBar);
            this.Controls.Add(this.panel_CommandBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1160, 740);
            this.Name = "C_Analyser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CV Analyser — AI & ATS Recruiting Workspace";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.F_Analyser_Form_Closing);
            this.Load += new System.EventHandler(this.F_Analyser_Load);
            this.Resize += new System.EventHandler(this.F_Analyser_Resize);

            this.panel_CommandBar.ResumeLayout(false);
            this.panel_CommandBar.PerformLayout();
            this.flow_CommandLeft.ResumeLayout(false);
            this.flow_CommandLeft.PerformLayout();
            this.flow_CommandRight.ResumeLayout(false);
            this.flow_CommandRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Brand_Icon)).EndInit();
            this.panel_StatusBar.ResumeLayout(false);
            this.panel_StatusBar.PerformLayout();
            this.panel_Body.ResumeLayout(false);
            this.panel_WorkspaceHost.ResumeLayout(false);
            this.card_LeftRail.ResumeLayout(false);
            this.tlp_LeftRail.ResumeLayout(false);
            this.tlp_LeftRail.PerformLayout();
            this.panel_DropZone.ResumeLayout(false);
            this.panel_DropZone.PerformLayout();
            this.panel_CriteriaHeader.ResumeLayout(false);
            this.panel_CriteriaHeader.PerformLayout();
            this.tlp_KeywordInput.ResumeLayout(false);
            this.tlp_KeywordInput.PerformLayout();
            this.tlp_KeywordActions.ResumeLayout(false);
            this.panel_OptionsSection.ResumeLayout(false);
            this.tlp_UniversityRadios.ResumeLayout(false);
            this.panel_LimitHeader.ResumeLayout(false);
            this.panel_LimitHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_CV_Rank)).EndInit();
            this.tabControl_Workspace.ResumeLayout(false);
            this.tabPage_Ranked.ResumeLayout(false);
            this.tabPage_Agentic.ResumeLayout(false);
            this.tabPage_Matrix.ResumeLayout(false);
            this.card_Welcome.ResumeLayout(false);
            this.panel_WelcomeInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Welcome_Icon)).EndInit();
            this.tlp_Ranked_Workspace.ResumeLayout(false);
            this.tlp_KpiRow.ResumeLayout(false);
            this.card_Kpi_Scanned.ResumeLayout(false);
            this.card_Kpi_Eliminated.ResumeLayout(false);
            this.card_Kpi_Missing.ResumeLayout(false);
            this.card_Kpi_TopScore.ResumeLayout(false);
            this.tlp_PodiumRow.ResumeLayout(false);
            this.card_Top1.ResumeLayout(false);
            this.card_Top2.ResumeLayout(false);
            this.card_Top3.ResumeLayout(false);
            this.tlp_Ranked_Main.ResumeLayout(false);
            this.card_Grid_Container.ResumeLayout(false);
            this.tlp_Grid_Inner.ResumeLayout(false);
            this.tlp_FilterBar.ResumeLayout(false);
            this.tlp_FilterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Filter_Icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Resumes)).EndInit();
            this.tlp_Tab1_Right.ResumeLayout(false);
            this.card_Selected_Candidate.ResumeLayout(false);
            this.tlp_Selected_Inner.ResumeLayout(false);
            this.panel_Selected_Header.ResumeLayout(false);
            this.panel_Selected_Header.PerformLayout();
            this.tlp_Selected_Actions.ResumeLayout(false);
            this.card_Save_Shortlist.ResumeLayout(false);
            this.tlp_Save_Inner.ResumeLayout(false);
            this.tlp_Save_Inner.PerformLayout();
            this.tlp_Agentic_Root.ResumeLayout(false);
            this.card_Agentic_Toolbar.ResumeLayout(false);
            this.tlp_Agentic_Toolbar.ResumeLayout(false);
            this.flow_Agentic_Meta.ResumeLayout(false);
            this.flow_Agentic_Meta.PerformLayout();
            this.flow_Agentic_Actions.ResumeLayout(false);
            this.tlp_Agentic_Body.ResumeLayout(false);
            this.card_Job_Description.ResumeLayout(false);
            this.card_Job_Description.PerformLayout();
            this.card_Agent_Report.ResumeLayout(false);
            this.tlp_Matrix_Root.ResumeLayout(false);
            this.card_Matrix_Toolbar.ResumeLayout(false);
            this.tlp_Matrix_Toolbar.ResumeLayout(false);
            this.flow_Matrix_Left.ResumeLayout(false);
            this.flow_Matrix_Left.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Compare_Count)).EndInit();
            this.flow_Matrix_Right.ResumeLayout(false);
            this.tlp_Matrix_Body.ResumeLayout(false);
            this.card_Matrix_Grid.ResumeLayout(false);
            this.panel_Matrix_Grid_Header.ResumeLayout(false);
            this.panel_Matrix_Grid_Header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Matrix)).EndInit();
            this.card_Matrix_Inspector.ResumeLayout(false);
            this.contextMenuStrip_File.ResumeLayout(false);
            this.contextMenuStrip_Account.ResumeLayout(false);
            this.contextMenuStrip_Help.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panel_CommandBar;
        private FlowLayoutPanel flow_CommandLeft;
        private PictureBox pictureBox_Brand_Icon;
        private Label label_Brand_Title;
        private Panel panel_CmdSep1;
        private Button button_Menu_File;
        private Button button_Menu_Account;
        private Button button_Menu_Help;
        private Panel panel_CmdSep2;
        private Button button_Top_Open;
        private Button button_Top_Rank;
        private Button button_Top_Ai_Audit;
        private Button button_Top_Compare;
        private Button button_Top_Settings;
        private FlowLayoutPanel flow_CommandRight;
        private C_Badge_Pill badge_Ai_Mode;
        private C_Badge_Pill badge_Ocr_Policy;
        private C_Badge_Pill badge_Skipped_Files;

        private Panel panel_StatusBar;
        private Label label_Status_Message;
        private Label label_Folder_Summary;
        private ProgressBar progressBar_Main;

        private Panel panel_Body;
        private C_Toast_Banner toastBanner_Main;
        private Panel panel_WorkspaceHost;
        private Panel panel_MainSpacer;

        private C_Modern_Card card_LeftRail;
        private TableLayoutPanel tlp_LeftRail;
        private Panel panel_DropZone;
        private Label label_Left_Source_Eyebrow;
        private C_Badge_Pill badge_Pdf_Count;
        private Label label_Folder_Path;
        private Button button_Browse_Folder;
        private Panel panel_CriteriaHeader;
        private Label label_Left_Criteria_Eyebrow;
        private Label label_Keywords_Count;
        private TableLayoutPanel tlp_KeywordInput;
        private TextBox textBox_Keyword;
        private Button button_Add_Keyword;
        private Label label_Keyword_Hint;
        private FlowLayoutPanel flowLayoutPanel_Presets;
        private ListBox listBox_Keywords;
        private TableLayoutPanel tlp_KeywordActions;
        private Button button_Delete;
        private Button button_Clear_Keywords;
        private Panel panel_OptionsSection;
        private Label label_University_Eyebrow;
        private TableLayoutPanel tlp_UniversityRadios;
        private RadioButton radioButton_False;
        private RadioButton radioButton_True;
        private Panel panel_LimitHeader;
        private Label label_Limit_Eyebrow;
        private Label label_Limit_Value;
        private TrackBar trackBar_CV_Rank;
        private Button button_Sort;

        private TabControl tabControl_Workspace;
        private TabPage tabPage_Ranked;
        private TabPage tabPage_Agentic;
        private TabPage tabPage_Matrix;

        private C_Modern_Card card_Welcome;
        private Panel panel_WelcomeInner;
        private PictureBox pictureBox_Welcome_Icon;
        private Label label_Welcome_Title;
        private Label label_Welcome_Subtitle;
        private Button button_Welcome_Open;
        private Label label_Welcome_Hint;

        private TableLayoutPanel tlp_Ranked_Workspace;
        private TableLayoutPanel tlp_KpiRow;
        private C_Modern_Card card_Kpi_Scanned;
        private Label label_Kpi_Scanned_Title;
        private Label label_Checked_CVs_Num;
        private Label label_Kpi_Scanned_Sub;
        private C_Modern_Card card_Kpi_Eliminated;
        private Label label_Kpi_Eliminated_Title;
        private Label label_Eliminated_CVs_Num;
        private Label label_Kpi_Eliminated_Sub;
        private C_Modern_Card card_Kpi_Missing;
        private Label label_Kpi_Missing_Title;
        private Label label_Mismatched_Keywords_Num;
        private Label label_Kpi_Missing_Sub;
        private C_Modern_Card card_Kpi_TopScore;
        private Label label_Kpi_TopScore_Title;
        private Label label_Top_Score_Num;
        private Label label_Top_Candidate_Sub;

        private TableLayoutPanel tlp_PodiumRow;
        private C_Modern_Card card_Top1;
        private C_Badge_Pill badge_Top1;
        private Label label_CV1_Score;
        private Label label_CV1_Name;
        private Button button_CV1_Open;
        private C_Modern_Card card_Top2;
        private C_Badge_Pill badge_Top2;
        private Label label_CV2_Score;
        private Label label_CV2_Name;
        private Button button_CV2_Open;
        private C_Modern_Card card_Top3;
        private C_Badge_Pill badge_Top3;
        private Label label_CV3_Score;
        private Label label_CV3_Name;
        private Button button_CV3_Open;

        private TableLayoutPanel tlp_Ranked_Main;
        private C_Modern_Card card_Grid_Container;
        private TableLayoutPanel tlp_Grid_Inner;
        private Label label_Grid_Eyebrow;
        private TableLayoutPanel tlp_FilterBar;
        private PictureBox pictureBox_Filter_Icon;
        private TextBox textBox_Filter_Candidates;
        private Button button_Clear_Filter;
        private Label label_Filter_Count;
        private DataGridView dataGridView_Resumes;

        private TableLayoutPanel tlp_Tab1_Right;
        private C_Modern_Card card_Selected_Candidate;
        private TableLayoutPanel tlp_Selected_Inner;
        private Panel panel_Selected_Header;
        private Label label_Selected_Eyebrow;
        private Label label_CV_Score;
        private Label label_CV_Name;
        private Label label_Matches_Num;
        private Label label_Matched_Sub;
        private ListBox listBox_Mathces_Keywords;
        private Label label_Missing_Sub;
        private ListBox listBox_Mismatched_Keywords;
        private TableLayoutPanel tlp_Selected_Actions;
        private Button button_CV_Open;
        private Button button_Go_Ai_Audit;

        private C_Modern_Card card_Save_Shortlist;
        private TableLayoutPanel tlp_Save_Inner;
        private Label label_Save_Eyebrow;
        private TextBox textBox_Folder_Name;
        private Button button_Save;

        private TableLayoutPanel tlp_Agentic_Root;
        private C_Modern_Card card_Agentic_Toolbar;
        private TableLayoutPanel tlp_Agentic_Toolbar;
        private FlowLayoutPanel flow_Agentic_Meta;
        private Label label_Audit_Selected_Cv;
        private C_Badge_Pill badge_Audit_Decision;
        private C_Badge_Pill badge_Audit_Score;
        private C_Badge_Pill badge_Audit_Security;
        private Label label_Agent_Mode;
        private FlowLayoutPanel flow_Agentic_Actions;
        private Button button_Agentic_Evaluate;
        private Button button_Cancel_Agentic;
        private Button button_Export_Agent_Report;
        private TableLayoutPanel tlp_Agentic_Body;
        private C_Modern_Card card_Job_Description;
        private Label label_JobDesc_Eyebrow;
        private TextBox textBox_Job_Description;
        private C_Modern_Card card_Agent_Report;
        private Label label_AgentReport_Eyebrow;
        private RichTextBox richTextBox_Agent_Report;

        private TableLayoutPanel tlp_Matrix_Root;
        private C_Modern_Card card_Matrix_Toolbar;
        private TableLayoutPanel tlp_Matrix_Toolbar;
        private FlowLayoutPanel flow_Matrix_Left;
        private Label label_Compare_Count;
        private NumericUpDown numericUpDown_Compare_Count;
        private CheckBox checkBox_Highlight_Diff;
        private Label label_Matrix_Progress;
        private FlowLayoutPanel flow_Matrix_Right;
        private Button button_Build_Matrix;
        private Button button_Cancel_Matrix;
        private Button button_Export_Matrix_Html;
        private Button button_Export_Matrix_Pdf;
        private TableLayoutPanel tlp_Matrix_Body;
        private C_Modern_Card card_Matrix_Grid;
        private Panel panel_Matrix_Grid_Header;
        private Label label_Matrix_Eyebrow;
        private Label label_Matrix_Summary;
        private DataGridView dataGridView_Matrix;
        private C_Modern_Card card_Matrix_Inspector;
        private Label label_Inspector_Eyebrow;
        private RichTextBox richTextBox_Matrix_Inspector;

        private ContextMenuStrip contextMenuStrip_File;
        private ToolStripMenuItem menuItem_File_Open;
        private ToolStripMenuItem menuItem_File_Close;
        private ToolStripMenuItem menuItem_File_Save;
        private ToolStripMenuItem menuItem_File_Settings;
        private ToolStripMenuItem menuItem_File_Clear;
        private ToolStripMenuItem menuItem_File_Exit;

        private ContextMenuStrip contextMenuStrip_Account;
        private ToolStripMenuItem menuItem_Account_Settings;
        private ToolStripMenuItem menuItem_Account_SignIn;
        private ToolStripMenuItem menuItem_Account_Create;
        private ToolStripMenuItem menuItem_Account_ResetPassword;

        private ContextMenuStrip contextMenuStrip_Help;
        private ToolStripMenuItem menuItem_Help_Started;
        private ToolStripMenuItem menuItem_Help_Tips;
        private ToolStripMenuItem menuItem_Help_Feedback;
        private ToolStripMenuItem menuItem_Help_Support;
        private ToolStripMenuItem menuItem_Help_About;

        private FolderBrowserDialog folderBrowserDialog_Open;
        private SaveFileDialog saveFileDialog_Agent_Report;
        private SaveFileDialog saveFileDialog_Matrix;
        private ToolTip toolTip_Main;
    }
}
