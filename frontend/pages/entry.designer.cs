using System.Drawing;
using System.Windows.Forms;
using CV_Analyser.Frontend.Atoms;

namespace CV_Analyser.Frontend.Pages
{
    partial class C_Entry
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
            if (disposing)
            {
                if (this.pictureBox_Eye != null && this.pictureBox_Eye.Image != null)
                {
                    this.pictureBox_Eye.Image.Dispose();
                    this.pictureBox_Eye.Image = null;
                }
                if (components != null)
                {
                    components.Dispose();
                }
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
            this.tableLayoutPanel_Window = new System.Windows.Forms.TableLayoutPanel();
            this.panel_Hero = new System.Windows.Forms.Panel();
            this.badge_Brand = new CV_Analyser.Frontend.Atoms.C_Badge_Pill();
            this.label_Welcome = new System.Windows.Forms.Label();
            this.label_Tagline = new System.Windows.Forms.Label();
            this.card_Panel = new CV_Analyser.Frontend.Atoms.C_Modern_Card();
            this.tableLayoutPanel_Panel = new System.Windows.Forms.TableLayoutPanel();
            this.label_Head = new System.Windows.Forms.Label();
            this.label_Subhead = new System.Windows.Forms.Label();
            this.label_Username_Mail_Phone = new System.Windows.Forms.Label();
            this.textBox_Username_Mail_Phone = new System.Windows.Forms.TextBox();
            this.label_Password = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Password = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.pictureBox_Eye = new System.Windows.Forms.PictureBox();
            this.checkBox_Remember = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel_Buttons = new System.Windows.Forms.TableLayoutPanel();
            this.button_Sign = new System.Windows.Forms.Button();
            this.button_Create = new System.Windows.Forms.Button();
            this.linkLabel_Password = new System.Windows.Forms.LinkLabel();

            this.tableLayoutPanel_Window.SuspendLayout();
            this.panel_Hero.SuspendLayout();
            this.card_Panel.SuspendLayout();
            this.tableLayoutPanel_Panel.SuspendLayout();
            this.tableLayoutPanel_Password.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).BeginInit();
            this.tableLayoutPanel_Buttons.SuspendLayout();
            this.SuspendLayout();

            //
            // tableLayoutPanel_Window
            //
            this.tableLayoutPanel_Window.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Window.ColumnCount = 4;
            this.tableLayoutPanel_Window.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6F));
            this.tableLayoutPanel_Window.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableLayoutPanel_Window.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tableLayoutPanel_Window.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6F));
            this.tableLayoutPanel_Window.Controls.Add(this.panel_Hero, 1, 1);
            this.tableLayoutPanel_Window.Controls.Add(this.card_Panel, 2, 1);
            this.tableLayoutPanel_Window.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Window.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_Window.Name = "tableLayoutPanel_Window";
            this.tableLayoutPanel_Window.RowCount = 3;
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel_Window.Size = new System.Drawing.Size(1060, 680);
            this.tableLayoutPanel_Window.TabIndex = 0;

            //
            // panel_Hero
            //
            this.panel_Hero.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panel_Hero.BackColor = System.Drawing.Color.Transparent;
            this.panel_Hero.Controls.Add(this.label_Tagline);
            this.panel_Hero.Controls.Add(this.label_Welcome);
            this.panel_Hero.Controls.Add(this.badge_Brand);
            this.panel_Hero.Location = new System.Drawing.Point(72, 200);
            this.panel_Hero.Name = "panel_Hero";
            this.panel_Hero.Padding = new System.Windows.Forms.Padding(8, 12, 24, 12);
            this.panel_Hero.Size = new System.Drawing.Size(420, 260);
            this.panel_Hero.TabIndex = 0;

            //
            // badge_Brand
            //
            this.badge_Brand.Location = new System.Drawing.Point(10, 14);
            this.badge_Brand.Name = "badge_Brand";
            this.badge_Brand.Size = new System.Drawing.Size(180, 24);
            this.badge_Brand.TabIndex = 0;
            this.badge_Brand.Text = "RECRUITING WORKSPACE";
            this.badge_Brand.Tone = "accent";

            //
            // label_Welcome
            //
            this.label_Welcome.AutoSize = true;
            this.label_Welcome.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.label_Welcome.Location = new System.Drawing.Point(6, 48);
            this.label_Welcome.Name = "label_Welcome";
            this.label_Welcome.Size = new System.Drawing.Size(260, 48);
            this.label_Welcome.TabIndex = 0;
            this.label_Welcome.Text = "CV Analyser";

            //
            // label_Tagline
            //
            this.label_Tagline.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.label_Tagline.Location = new System.Drawing.Point(10, 106);
            this.label_Tagline.Name = "label_Tagline";
            this.label_Tagline.Size = new System.Drawing.Size(380, 96);
            this.label_Tagline.TabIndex = 0;
            this.label_Tagline.Tag = "secondary";
            this.label_Tagline.Text = "Hire Smart. Hire Fast.\r\nRank resumes, audit evidence, and compare candidates in a focused workspace.";

            //
            // card_Panel
            //
            this.card_Panel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.card_Panel.BorderRadius = 10;
            this.card_Panel.Controls.Add(this.tableLayoutPanel_Panel);
            this.card_Panel.Location = new System.Drawing.Point(530, 140);
            this.card_Panel.Name = "card_Panel";
            this.card_Panel.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.card_Panel.ShowBorder = true;
            this.card_Panel.Size = new System.Drawing.Size(436, 390);
            this.card_Panel.TabIndex = 1;

            //
            // tableLayoutPanel_Panel
            //
            this.tableLayoutPanel_Panel.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Panel.ColumnCount = 1;
            this.tableLayoutPanel_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Head, 0, 0);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Subhead, 0, 1);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Username_Mail_Phone, 0, 2);
            this.tableLayoutPanel_Panel.Controls.Add(this.textBox_Username_Mail_Phone, 0, 3);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Password, 0, 4);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Password, 0, 5);
            this.tableLayoutPanel_Panel.Controls.Add(this.checkBox_Remember, 0, 6);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Buttons, 0, 7);
            this.tableLayoutPanel_Panel.Controls.Add(this.linkLabel_Password, 0, 8);
            this.tableLayoutPanel_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Panel.Location = new System.Drawing.Point(28, 24);
            this.tableLayoutPanel_Panel.Name = "tableLayoutPanel_Panel";
            this.tableLayoutPanel_Panel.RowCount = 9;
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Size = new System.Drawing.Size(380, 412);
            this.tableLayoutPanel_Panel.TabIndex = 0;

            //
            // label_Head
            //
            this.label_Head.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Head.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Head.Location = new System.Drawing.Point(0, 0);
            this.label_Head.Name = "label_Head";
            this.label_Head.Size = new System.Drawing.Size(380, 36);
            this.label_Head.TabIndex = 0;
            this.label_Head.Text = "Sign In";
            this.label_Head.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // label_Subhead
            //
            this.label_Subhead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Subhead.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.label_Subhead.Location = new System.Drawing.Point(0, 36);
            this.label_Subhead.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.label_Subhead.Name = "label_Subhead";
            this.label_Subhead.Size = new System.Drawing.Size(380, 24);
            this.label_Subhead.TabIndex = 0;
            this.label_Subhead.Tag = "muted";
            this.label_Subhead.Text = "Sign in with your username, email, or phone number.";
            this.label_Subhead.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            //
            // label_Username_Mail_Phone
            //
            this.label_Username_Mail_Phone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Username_Mail_Phone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Username_Mail_Phone.Location = new System.Drawing.Point(0, 68);
            this.label_Username_Mail_Phone.Name = "label_Username_Mail_Phone";
            this.label_Username_Mail_Phone.Size = new System.Drawing.Size(380, 24);
            this.label_Username_Mail_Phone.TabIndex = 0;
            this.label_Username_Mail_Phone.Tag = "secondary";
            this.label_Username_Mail_Phone.Text = "Username, Email, or Phone";
            this.label_Username_Mail_Phone.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // textBox_Username_Mail_Phone
            //
            this.textBox_Username_Mail_Phone.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.textBox_Username_Mail_Phone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Username_Mail_Phone.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBox_Username_Mail_Phone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Username_Mail_Phone.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Username_Mail_Phone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Username_Mail_Phone.Location = new System.Drawing.Point(0, 96);
            this.textBox_Username_Mail_Phone.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.textBox_Username_Mail_Phone.Name = "textBox_Username_Mail_Phone";
            this.textBox_Username_Mail_Phone.Size = new System.Drawing.Size(380, 26);
            this.textBox_Username_Mail_Phone.TabIndex = 1;
            this.textBox_Username_Mail_Phone.TextChanged += new System.EventHandler(this.F_Text_Box_Username_Mail_Phone_Text_Changed);

            //
            // label_Password
            //
            this.label_Password.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Password.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Password.Location = new System.Drawing.Point(0, 134);
            this.label_Password.Name = "label_Password";
            this.label_Password.Size = new System.Drawing.Size(380, 24);
            this.label_Password.TabIndex = 0;
            this.label_Password.Tag = "secondary";
            this.label_Password.Text = "Password";
            this.label_Password.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // tableLayoutPanel_Password
            //
            this.tableLayoutPanel_Password.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Password.ColumnCount = 2;
            this.tableLayoutPanel_Password.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Password.Controls.Add(this.textBox_Password, 0, 0);
            this.tableLayoutPanel_Password.Controls.Add(this.pictureBox_Eye, 1, 0);
            this.tableLayoutPanel_Password.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Password.Location = new System.Drawing.Point(0, 162);
            this.tableLayoutPanel_Password.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableLayoutPanel_Password.Name = "tableLayoutPanel_Password";
            this.tableLayoutPanel_Password.RowCount = 1;
            this.tableLayoutPanel_Password.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password.Size = new System.Drawing.Size(380, 34);
            this.tableLayoutPanel_Password.TabIndex = 2;

            //
            // textBox_Password
            //
            this.textBox_Password.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.textBox_Password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Password.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Password.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Password.Location = new System.Drawing.Point(0, 0);
            this.textBox_Password.Margin = new System.Windows.Forms.Padding(0);
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.PasswordChar = '*';
            this.textBox_Password.Size = new System.Drawing.Size(344, 26);
            this.textBox_Password.TabIndex = 2;
            this.textBox_Password.TextChanged += new System.EventHandler(this.F_Text_Box_Password_Text_Changed);

            //
            // pictureBox_Eye
            //
            this.pictureBox_Eye.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.pictureBox_Eye.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Eye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_Eye.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox_Eye.Location = new System.Drawing.Point(348, 0);
            this.pictureBox_Eye.Margin = new System.Windows.Forms.Padding(6, 2, 0, 0);
            this.pictureBox_Eye.Name = "pictureBox_Eye";
            this.pictureBox_Eye.Padding = new System.Windows.Forms.Padding(3);
            this.pictureBox_Eye.Size = new System.Drawing.Size(26, 26);
            this.pictureBox_Eye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Eye.TabIndex = 0;
            this.pictureBox_Eye.TabStop = false;
            this.pictureBox_Eye.Click += new System.EventHandler(this.F_Picture_Box_Eye_Click);

            //
            // checkBox_Remember
            //
            this.checkBox_Remember.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton;
            this.checkBox_Remember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox_Remember.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox_Remember.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.checkBox_Remember.Location = new System.Drawing.Point(0, 204);
            this.checkBox_Remember.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.checkBox_Remember.Name = "checkBox_Remember";
            this.checkBox_Remember.Size = new System.Drawing.Size(380, 28);
            this.checkBox_Remember.TabIndex = 3;
            this.checkBox_Remember.Text = "Remember me";
            this.checkBox_Remember.UseVisualStyleBackColor = true;

            //
            // tableLayoutPanel_Buttons
            //
            this.tableLayoutPanel_Buttons.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Buttons.ColumnCount = 2;
            this.tableLayoutPanel_Buttons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Buttons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Buttons.Controls.Add(this.button_Sign, 0, 0);
            this.tableLayoutPanel_Buttons.Controls.Add(this.button_Create, 1, 0);
            this.tableLayoutPanel_Buttons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Buttons.Location = new System.Drawing.Point(0, 240);
            this.tableLayoutPanel_Buttons.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableLayoutPanel_Buttons.Name = "tableLayoutPanel_Buttons";
            this.tableLayoutPanel_Buttons.RowCount = 1;
            this.tableLayoutPanel_Buttons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Buttons.Size = new System.Drawing.Size(380, 44);
            this.tableLayoutPanel_Buttons.TabIndex = 4;

            //
            // button_Sign
            //
            this.button_Sign.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.button_Sign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Sign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Sign.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Sign.Location = new System.Drawing.Point(0, 2);
            this.button_Sign.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.button_Sign.Name = "button_Sign";
            this.button_Sign.Size = new System.Drawing.Size(184, 40);
            this.button_Sign.TabIndex = 4;
            this.button_Sign.Tag = "primary";
            this.button_Sign.Text = "Sign In";
            this.button_Sign.UseVisualStyleBackColor = false;
            this.button_Sign.Click += new System.EventHandler(this.F_Button_Sign_Click);

            //
            // button_Create
            //
            this.button_Create.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.button_Create.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Create.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_Create.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Create.Location = new System.Drawing.Point(196, 2);
            this.button_Create.Margin = new System.Windows.Forms.Padding(6, 2, 0, 2);
            this.button_Create.Name = "button_Create";
            this.button_Create.Size = new System.Drawing.Size(184, 40);
            this.button_Create.TabIndex = 5;
            this.button_Create.Tag = "secondary";
            this.button_Create.Text = "Create Account";
            this.button_Create.UseVisualStyleBackColor = false;
            this.button_Create.Click += new System.EventHandler(this.F_Button_Create_Click);

            //
            // linkLabel_Password
            //
            this.linkLabel_Password.AccessibleRole = System.Windows.Forms.AccessibleRole.Link;
            this.linkLabel_Password.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkLabel_Password.Dock = System.Windows.Forms.DockStyle.Fill;
            this.linkLabel_Password.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.linkLabel_Password.Location = new System.Drawing.Point(0, 292);
            this.linkLabel_Password.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.linkLabel_Password.Name = "linkLabel_Password";
            this.linkLabel_Password.Size = new System.Drawing.Size(380, 120);
            this.linkLabel_Password.TabIndex = 6;
            this.linkLabel_Password.TabStop = true;
            this.linkLabel_Password.Text = "Forgot your password?";
            this.linkLabel_Password.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkLabel_Password.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.F_Link_Label_Password_Link_Clicked);

            //
            // C_Entry
            //
            this.AcceptButton = this.button_Sign;
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.Window;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1060, 680);
            this.Controls.Add(this.tableLayoutPanel_Window);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(920, 620);
            this.Name = "C_Entry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CV Analyser — Sign In";

            this.tableLayoutPanel_Window.ResumeLayout(false);
            this.panel_Hero.ResumeLayout(false);
            this.panel_Hero.PerformLayout();
            this.card_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.PerformLayout();
            this.tableLayoutPanel_Password.ResumeLayout(false);
            this.tableLayoutPanel_Password.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).EndInit();
            this.tableLayoutPanel_Buttons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_Window;
        private Panel panel_Hero;
        private C_Badge_Pill badge_Brand;
        private Label label_Welcome;
        private Label label_Tagline;
        private C_Modern_Card card_Panel;
        private TableLayoutPanel tableLayoutPanel_Panel;
        private Label label_Head;
        private Label label_Subhead;
        private Label label_Username_Mail_Phone;
        private TextBox textBox_Username_Mail_Phone;
        private Label label_Password;
        private TableLayoutPanel tableLayoutPanel_Password;
        private TextBox textBox_Password;
        private PictureBox pictureBox_Eye;
        private CheckBox checkBox_Remember;
        private TableLayoutPanel tableLayoutPanel_Buttons;
        private Button button_Sign;
        private Button button_Create;
        private LinkLabel linkLabel_Password;
    }
}
