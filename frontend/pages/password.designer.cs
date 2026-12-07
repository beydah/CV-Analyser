using System.Drawing;
using System.Windows.Forms;
using CV_Analyser.Frontend.Atoms;

namespace CV_Analyser.Frontend.Pages
{
    partial class C_Password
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
                DisposePictureBoxImage(this.pictureBox_Back);
                DisposePictureBoxImage(this.pictureBox_Eye);
                DisposePictureBoxImage(this.pictureBox_Eye_Again);
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private static void DisposePictureBoxImage(PictureBox box)
        {
            if (box != null && box.Image != null)
            {
                box.Image.Dispose();
                box.Image = null;
            }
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
            this.tableLayoutPanel_Header = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox_Back = new System.Windows.Forms.PictureBox();
            this.label_Header = new System.Windows.Forms.Label();
            this.label_Mail_Phone = new System.Windows.Forms.Label();
            this.textBox_Mail_Phone = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel_Send_Code = new System.Windows.Forms.TableLayoutPanel();
            this.button_Send_Code = new System.Windows.Forms.Button();
            this.panel_Verification_Code = new System.Windows.Forms.Panel();
            this.label_Verification_Code = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Verification_Code = new System.Windows.Forms.TableLayoutPanel();
            this.maskedTextBox_Code = new System.Windows.Forms.MaskedTextBox();
            this.button_Verification_Code = new System.Windows.Forms.Button();
            this.panel_Password = new System.Windows.Forms.Panel();
            this.label_Password = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Password = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.pictureBox_Eye = new System.Windows.Forms.PictureBox();
            this.panel_Password_Again = new System.Windows.Forms.Panel();
            this.label_Password_Again = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Password_Again = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Password_Again = new System.Windows.Forms.TextBox();
            this.pictureBox_Eye_Again = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel_Change = new System.Windows.Forms.TableLayoutPanel();
            this.button_Change = new System.Windows.Forms.Button();

            this.tableLayoutPanel_Window.SuspendLayout();
            this.panel_Hero.SuspendLayout();
            this.card_Panel.SuspendLayout();
            this.tableLayoutPanel_Panel.SuspendLayout();
            this.tableLayoutPanel_Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Back)).BeginInit();
            this.tableLayoutPanel_Send_Code.SuspendLayout();
            this.panel_Verification_Code.SuspendLayout();
            this.tableLayoutPanel_Verification_Code.SuspendLayout();
            this.panel_Password.SuspendLayout();
            this.tableLayoutPanel_Password.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).BeginInit();
            this.panel_Password_Again.SuspendLayout();
            this.tableLayoutPanel_Password_Again.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye_Again)).BeginInit();
            this.tableLayoutPanel_Change.SuspendLayout();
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
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6F));
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88F));
            this.tableLayoutPanel_Window.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6F));
            this.tableLayoutPanel_Window.Size = new System.Drawing.Size(1060, 720);
            this.tableLayoutPanel_Window.TabIndex = 0;

            //
            // panel_Hero
            //
            this.panel_Hero.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panel_Hero.BackColor = System.Drawing.Color.Transparent;
            this.panel_Hero.Controls.Add(this.label_Tagline);
            this.panel_Hero.Controls.Add(this.label_Welcome);
            this.panel_Hero.Controls.Add(this.badge_Brand);
            this.panel_Hero.Location = new System.Drawing.Point(72, 220);
            this.panel_Hero.Name = "panel_Hero";
            this.panel_Hero.Padding = new System.Windows.Forms.Padding(8, 12, 24, 12);
            this.panel_Hero.Size = new System.Drawing.Size(420, 260);
            this.panel_Hero.TabIndex = 0;

            //
            // badge_Brand
            //
            this.badge_Brand.Location = new System.Drawing.Point(10, 14);
            this.badge_Brand.Name = "badge_Brand";
            this.badge_Brand.Size = new System.Drawing.Size(165, 24);
            this.badge_Brand.TabIndex = 0;
            this.badge_Brand.Text = "ACCOUNT RECOVERY";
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
            this.label_Tagline.Text = "Your Shortcut to Top Talent.\r\nVerify your registered email with a 6-digit recovery code to reset your password.";

            //
            // card_Panel
            //
            this.card_Panel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.card_Panel.BorderRadius = 10;
            this.card_Panel.Controls.Add(this.tableLayoutPanel_Panel);
            this.card_Panel.Location = new System.Drawing.Point(520, 90);
            this.card_Panel.Name = "card_Panel";
            this.card_Panel.Padding = new System.Windows.Forms.Padding(26, 22, 26, 22);
            this.card_Panel.ShowBorder = true;
            this.card_Panel.Size = new System.Drawing.Size(446, 510);
            this.card_Panel.TabIndex = 1;

            //
            // tableLayoutPanel_Panel
            //
            this.tableLayoutPanel_Panel.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Panel.ColumnCount = 1;
            this.tableLayoutPanel_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Header, 0, 0);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Mail_Phone, 0, 1);
            this.tableLayoutPanel_Panel.Controls.Add(this.textBox_Mail_Phone, 0, 2);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Send_Code, 0, 3);
            this.tableLayoutPanel_Panel.Controls.Add(this.panel_Verification_Code, 0, 4);
            this.tableLayoutPanel_Panel.Controls.Add(this.panel_Password, 0, 5);
            this.tableLayoutPanel_Panel.Controls.Add(this.panel_Password_Again, 0, 6);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Change, 0, 7);
            this.tableLayoutPanel_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Panel.Location = new System.Drawing.Point(26, 22);
            this.tableLayoutPanel_Panel.Name = "tableLayoutPanel_Panel";
            this.tableLayoutPanel_Panel.RowCount = 8;
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Size = new System.Drawing.Size(394, 522);
            this.tableLayoutPanel_Panel.TabIndex = 0;

            //
            // tableLayoutPanel_Header
            //
            this.tableLayoutPanel_Header.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Header.ColumnCount = 2;
            this.tableLayoutPanel_Header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Header.Controls.Add(this.pictureBox_Back, 0, 0);
            this.tableLayoutPanel_Header.Controls.Add(this.label_Header, 1, 0);
            this.tableLayoutPanel_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Header.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_Header.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tableLayoutPanel_Header.Name = "tableLayoutPanel_Header";
            this.tableLayoutPanel_Header.RowCount = 1;
            this.tableLayoutPanel_Header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Header.Size = new System.Drawing.Size(394, 38);
            this.tableLayoutPanel_Header.TabIndex = 0;

            //
            // pictureBox_Back
            //
            this.pictureBox_Back.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.pictureBox_Back.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Back.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_Back.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox_Back.Location = new System.Drawing.Point(0, 4);
            this.pictureBox_Back.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.pictureBox_Back.Name = "pictureBox_Back";
            this.pictureBox_Back.Padding = new System.Windows.Forms.Padding(3);
            this.pictureBox_Back.Size = new System.Drawing.Size(30, 30);
            this.pictureBox_Back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Back.TabIndex = 0;
            this.pictureBox_Back.TabStop = false;
            this.pictureBox_Back.Click += new System.EventHandler(this.F_Picture_Box_Back_Click);

            //
            // label_Header
            //
            this.label_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Header.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.label_Header.Location = new System.Drawing.Point(40, 0);
            this.label_Header.Name = "label_Header";
            this.label_Header.Size = new System.Drawing.Size(350, 38);
            this.label_Header.TabIndex = 0;
            this.label_Header.Text = "Reset Password";
            this.label_Header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // label_Mail_Phone
            //
            this.label_Mail_Phone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Mail_Phone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Mail_Phone.Location = new System.Drawing.Point(0, 48);
            this.label_Mail_Phone.Name = "label_Mail_Phone";
            this.label_Mail_Phone.Size = new System.Drawing.Size(394, 24);
            this.label_Mail_Phone.TabIndex = 0;
            this.label_Mail_Phone.Tag = "secondary";
            this.label_Mail_Phone.Text = "Registered Email Address";
            this.label_Mail_Phone.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // textBox_Mail_Phone
            //
            this.textBox_Mail_Phone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Mail_Phone.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBox_Mail_Phone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Mail_Phone.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Mail_Phone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Mail_Phone.Location = new System.Drawing.Point(0, 76);
            this.textBox_Mail_Phone.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.textBox_Mail_Phone.Name = "textBox_Mail_Phone";
            this.textBox_Mail_Phone.Size = new System.Drawing.Size(394, 26);
            this.textBox_Mail_Phone.TabIndex = 1;
            this.textBox_Mail_Phone.TextChanged += new System.EventHandler(this.F_Text_Box_Mail_Phone_Text_Changed);

            //
            // tableLayoutPanel_Send_Code
            //
            this.tableLayoutPanel_Send_Code.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Send_Code.ColumnCount = 1;
            this.tableLayoutPanel_Send_Code.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Send_Code.Controls.Add(this.button_Send_Code, 0, 0);
            this.tableLayoutPanel_Send_Code.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Send_Code.Location = new System.Drawing.Point(0, 110);
            this.tableLayoutPanel_Send_Code.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.tableLayoutPanel_Send_Code.Name = "tableLayoutPanel_Send_Code";
            this.tableLayoutPanel_Send_Code.RowCount = 1;
            this.tableLayoutPanel_Send_Code.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Send_Code.Size = new System.Drawing.Size(394, 40);
            this.tableLayoutPanel_Send_Code.TabIndex = 2;

            //
            // button_Send_Code
            //
            this.button_Send_Code.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Send_Code.Dock = System.Windows.Forms.DockStyle.Left;
            this.button_Send_Code.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.button_Send_Code.Location = new System.Drawing.Point(0, 0);
            this.button_Send_Code.Margin = new System.Windows.Forms.Padding(0);
            this.button_Send_Code.Name = "button_Send_Code";
            this.button_Send_Code.Size = new System.Drawing.Size(176, 38);
            this.button_Send_Code.TabIndex = 2;
            this.button_Send_Code.Tag = "primary";
            this.button_Send_Code.Text = "Send Recovery Code";
            this.button_Send_Code.UseVisualStyleBackColor = false;
            this.button_Send_Code.Click += new System.EventHandler(this.F_Button_Send_Code_Click);

            //
            // panel_Verification_Code
            //
            this.panel_Verification_Code.BackColor = System.Drawing.Color.Transparent;
            this.panel_Verification_Code.Controls.Add(this.tableLayoutPanel_Verification_Code);
            this.panel_Verification_Code.Controls.Add(this.label_Verification_Code);
            this.panel_Verification_Code.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Verification_Code.Location = new System.Drawing.Point(0, 162);
            this.panel_Verification_Code.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.panel_Verification_Code.Name = "panel_Verification_Code";
            this.panel_Verification_Code.Size = new System.Drawing.Size(394, 70);
            this.panel_Verification_Code.TabIndex = 3;

            //
            // label_Verification_Code
            //
            this.label_Verification_Code.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Verification_Code.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Verification_Code.Location = new System.Drawing.Point(0, 0);
            this.label_Verification_Code.Name = "label_Verification_Code";
            this.label_Verification_Code.Size = new System.Drawing.Size(394, 24);
            this.label_Verification_Code.TabIndex = 0;
            this.label_Verification_Code.Tag = "secondary";
            this.label_Verification_Code.Text = "6-Digit Verification Code";
            this.label_Verification_Code.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // tableLayoutPanel_Verification_Code
            //
            this.tableLayoutPanel_Verification_Code.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Verification_Code.ColumnCount = 2;
            this.tableLayoutPanel_Verification_Code.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel_Verification_Code.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Verification_Code.Controls.Add(this.maskedTextBox_Code, 0, 0);
            this.tableLayoutPanel_Verification_Code.Controls.Add(this.button_Verification_Code, 1, 0);
            this.tableLayoutPanel_Verification_Code.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel_Verification_Code.Location = new System.Drawing.Point(0, 28);
            this.tableLayoutPanel_Verification_Code.Name = "tableLayoutPanel_Verification_Code";
            this.tableLayoutPanel_Verification_Code.RowCount = 1;
            this.tableLayoutPanel_Verification_Code.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Verification_Code.Size = new System.Drawing.Size(394, 38);
            this.tableLayoutPanel_Verification_Code.TabIndex = 3;

            //
            // maskedTextBox_Code
            //
            this.maskedTextBox_Code.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskedTextBox_Code.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.maskedTextBox_Code.Dock = System.Windows.Forms.DockStyle.Top;
            this.maskedTextBox_Code.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.maskedTextBox_Code.Location = new System.Drawing.Point(0, 4);
            this.maskedTextBox_Code.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.maskedTextBox_Code.Mask = "000000";
            this.maskedTextBox_Code.Name = "maskedTextBox_Code";
            this.maskedTextBox_Code.Size = new System.Drawing.Size(152, 26);
            this.maskedTextBox_Code.TabIndex = 3;
            this.maskedTextBox_Code.ValidatingType = typeof(int);

            //
            // button_Verification_Code
            //
            this.button_Verification_Code.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Verification_Code.Dock = System.Windows.Forms.DockStyle.Left;
            this.button_Verification_Code.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.button_Verification_Code.Location = new System.Drawing.Point(168, 0);
            this.button_Verification_Code.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.button_Verification_Code.Name = "button_Verification_Code";
            this.button_Verification_Code.Size = new System.Drawing.Size(140, 34);
            this.button_Verification_Code.TabIndex = 4;
            this.button_Verification_Code.Tag = "secondary";
            this.button_Verification_Code.Text = "Verify Code";
            this.button_Verification_Code.UseVisualStyleBackColor = false;
            this.button_Verification_Code.Click += new System.EventHandler(this.F_Button_Verification_Code_Click);

            //
            // panel_Password
            //
            this.panel_Password.BackColor = System.Drawing.Color.Transparent;
            this.panel_Password.Controls.Add(this.tableLayoutPanel_Password);
            this.panel_Password.Controls.Add(this.label_Password);
            this.panel_Password.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Password.Location = new System.Drawing.Point(0, 240);
            this.panel_Password.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.panel_Password.Name = "panel_Password";
            this.panel_Password.Size = new System.Drawing.Size(394, 64);
            this.panel_Password.TabIndex = 5;

            //
            // label_Password
            //
            this.label_Password.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Password.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Password.Location = new System.Drawing.Point(0, 0);
            this.label_Password.Name = "label_Password";
            this.label_Password.Size = new System.Drawing.Size(394, 24);
            this.label_Password.TabIndex = 0;
            this.label_Password.Tag = "secondary";
            this.label_Password.Text = "New Password";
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
            this.tableLayoutPanel_Password.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel_Password.Location = new System.Drawing.Point(0, 28);
            this.tableLayoutPanel_Password.Name = "tableLayoutPanel_Password";
            this.tableLayoutPanel_Password.RowCount = 1;
            this.tableLayoutPanel_Password.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password.Size = new System.Drawing.Size(394, 34);
            this.tableLayoutPanel_Password.TabIndex = 5;

            //
            // textBox_Password
            //
            this.textBox_Password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Password.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Password.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Password.Location = new System.Drawing.Point(0, 0);
            this.textBox_Password.Margin = new System.Windows.Forms.Padding(0);
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.PasswordChar = '*';
            this.textBox_Password.Size = new System.Drawing.Size(358, 26);
            this.textBox_Password.TabIndex = 5;

            //
            // pictureBox_Eye
            //
            this.pictureBox_Eye.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.pictureBox_Eye.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Eye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_Eye.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox_Eye.Location = new System.Drawing.Point(362, 0);
            this.pictureBox_Eye.Margin = new System.Windows.Forms.Padding(6, 2, 0, 0);
            this.pictureBox_Eye.Name = "pictureBox_Eye";
            this.pictureBox_Eye.Padding = new System.Windows.Forms.Padding(3);
            this.pictureBox_Eye.Size = new System.Drawing.Size(26, 26);
            this.pictureBox_Eye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Eye.TabIndex = 0;
            this.pictureBox_Eye.TabStop = false;
            this.pictureBox_Eye.Click += new System.EventHandler(this.F_Picture_Box_Eye_Click);

            //
            // panel_Password_Again
            //
            this.panel_Password_Again.BackColor = System.Drawing.Color.Transparent;
            this.panel_Password_Again.Controls.Add(this.tableLayoutPanel_Password_Again);
            this.panel_Password_Again.Controls.Add(this.label_Password_Again);
            this.panel_Password_Again.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Password_Again.Location = new System.Drawing.Point(0, 312);
            this.panel_Password_Again.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.panel_Password_Again.Name = "panel_Password_Again";
            this.panel_Password_Again.Size = new System.Drawing.Size(394, 64);
            this.panel_Password_Again.TabIndex = 6;

            //
            // label_Password_Again
            //
            this.label_Password_Again.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_Password_Again.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Password_Again.Location = new System.Drawing.Point(0, 0);
            this.label_Password_Again.Name = "label_Password_Again";
            this.label_Password_Again.Size = new System.Drawing.Size(394, 24);
            this.label_Password_Again.TabIndex = 0;
            this.label_Password_Again.Tag = "secondary";
            this.label_Password_Again.Text = "Confirm New Password";
            this.label_Password_Again.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // tableLayoutPanel_Password_Again
            //
            this.tableLayoutPanel_Password_Again.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Password_Again.ColumnCount = 2;
            this.tableLayoutPanel_Password_Again.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password_Again.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Password_Again.Controls.Add(this.textBox_Password_Again, 0, 0);
            this.tableLayoutPanel_Password_Again.Controls.Add(this.pictureBox_Eye_Again, 1, 0);
            this.tableLayoutPanel_Password_Again.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel_Password_Again.Location = new System.Drawing.Point(0, 28);
            this.tableLayoutPanel_Password_Again.Name = "tableLayoutPanel_Password_Again";
            this.tableLayoutPanel_Password_Again.RowCount = 1;
            this.tableLayoutPanel_Password_Again.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password_Again.Size = new System.Drawing.Size(394, 34);
            this.tableLayoutPanel_Password_Again.TabIndex = 6;

            //
            // textBox_Password_Again
            //
            this.textBox_Password_Again.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Password_Again.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Password_Again.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Password_Again.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Password_Again.Location = new System.Drawing.Point(0, 0);
            this.textBox_Password_Again.Margin = new System.Windows.Forms.Padding(0);
            this.textBox_Password_Again.Name = "textBox_Password_Again";
            this.textBox_Password_Again.PasswordChar = '*';
            this.textBox_Password_Again.Size = new System.Drawing.Size(358, 26);
            this.textBox_Password_Again.TabIndex = 6;

            //
            // pictureBox_Eye_Again
            //
            this.pictureBox_Eye_Again.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.pictureBox_Eye_Again.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Eye_Again.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_Eye_Again.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox_Eye_Again.Location = new System.Drawing.Point(362, 0);
            this.pictureBox_Eye_Again.Margin = new System.Windows.Forms.Padding(6, 2, 0, 0);
            this.pictureBox_Eye_Again.Name = "pictureBox_Eye_Again";
            this.pictureBox_Eye_Again.Padding = new System.Windows.Forms.Padding(3);
            this.pictureBox_Eye_Again.Size = new System.Drawing.Size(26, 26);
            this.pictureBox_Eye_Again.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Eye_Again.TabIndex = 0;
            this.pictureBox_Eye_Again.TabStop = false;
            this.pictureBox_Eye_Again.Click += new System.EventHandler(this.F_Picture_Box_Eye_Again_Click);

            //
            // tableLayoutPanel_Change
            //
            this.tableLayoutPanel_Change.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Change.ColumnCount = 1;
            this.tableLayoutPanel_Change.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Change.Controls.Add(this.button_Change, 0, 0);
            this.tableLayoutPanel_Change.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Change.Location = new System.Drawing.Point(0, 384);
            this.tableLayoutPanel_Change.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tableLayoutPanel_Change.Name = "tableLayoutPanel_Change";
            this.tableLayoutPanel_Change.RowCount = 1;
            this.tableLayoutPanel_Change.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Change.Size = new System.Drawing.Size(394, 46);
            this.tableLayoutPanel_Change.TabIndex = 7;

            //
            // button_Change
            //
            this.button_Change.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Change.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Change.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Change.Height = 42;
            this.button_Change.Location = new System.Drawing.Point(0, 0);
            this.button_Change.Margin = new System.Windows.Forms.Padding(0);
            this.button_Change.Name = "button_Change";
            this.button_Change.Size = new System.Drawing.Size(394, 42);
            this.button_Change.TabIndex = 7;
            this.button_Change.Tag = "primary";
            this.button_Change.Text = "Update Password";
            this.button_Change.UseVisualStyleBackColor = false;

            //
            // C_Password
            //
            this.AcceptButton = this.button_Send_Code;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1060, 720);
            this.Controls.Add(this.tableLayoutPanel_Window);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(940, 660);
            this.Name = "C_Password";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CV Analyser — Reset Password";
            this.Load += new System.EventHandler(this.F_Password_Load);

            this.tableLayoutPanel_Window.ResumeLayout(false);
            this.panel_Hero.ResumeLayout(false);
            this.panel_Hero.PerformLayout();
            this.card_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.PerformLayout();
            this.tableLayoutPanel_Header.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Back)).EndInit();
            this.tableLayoutPanel_Send_Code.ResumeLayout(false);
            this.panel_Verification_Code.ResumeLayout(false);
            this.tableLayoutPanel_Verification_Code.ResumeLayout(false);
            this.tableLayoutPanel_Verification_Code.PerformLayout();
            this.panel_Password.ResumeLayout(false);
            this.tableLayoutPanel_Password.ResumeLayout(false);
            this.tableLayoutPanel_Password.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).EndInit();
            this.panel_Password_Again.ResumeLayout(false);
            this.tableLayoutPanel_Password_Again.ResumeLayout(false);
            this.tableLayoutPanel_Password_Again.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye_Again)).EndInit();
            this.tableLayoutPanel_Change.ResumeLayout(false);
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
        private TableLayoutPanel tableLayoutPanel_Header;
        private PictureBox pictureBox_Back;
        private Label label_Header;
        private Label label_Mail_Phone;
        private TextBox textBox_Mail_Phone;
        private TableLayoutPanel tableLayoutPanel_Send_Code;
        private Button button_Send_Code;
        private Panel panel_Verification_Code;
        private Label label_Verification_Code;
        private TableLayoutPanel tableLayoutPanel_Verification_Code;
        private MaskedTextBox maskedTextBox_Code;
        private Button button_Verification_Code;
        private Panel panel_Password;
        private Label label_Password;
        private TableLayoutPanel tableLayoutPanel_Password;
        private TextBox textBox_Password;
        private PictureBox pictureBox_Eye;
        private Panel panel_Password_Again;
        private Label label_Password_Again;
        private TableLayoutPanel tableLayoutPanel_Password_Again;
        private TextBox textBox_Password_Again;
        private PictureBox pictureBox_Eye_Again;
        private TableLayoutPanel tableLayoutPanel_Change;
        private Button button_Change;
    }
}
