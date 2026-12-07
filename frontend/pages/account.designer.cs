using System.Drawing;
using System.Windows.Forms;
using CV_Analyser.Frontend.Atoms;

namespace CV_Analyser.Frontend.Pages
{
    partial class C_Account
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
            this.tableLayoutPanel_Top = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox_Back = new System.Windows.Forms.PictureBox();
            this.label_Header = new System.Windows.Forms.Label();
            this.label_Mail = new System.Windows.Forms.Label();
            this.textBox_Mail = new System.Windows.Forms.TextBox();
            this.label_Phone = new System.Windows.Forms.Label();
            this.maskedTextBox_Phone = new System.Windows.Forms.MaskedTextBox();
            this.label_Username = new System.Windows.Forms.Label();
            this.textBox_Username = new System.Windows.Forms.TextBox();
            this.label_Password = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Password = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.pictureBox_Eye = new System.Windows.Forms.PictureBox();
            this.label_Password_Again = new System.Windows.Forms.Label();
            this.tableLayoutPanel_Password_Again = new System.Windows.Forms.TableLayoutPanel();
            this.textBox_Password_Again = new System.Windows.Forms.TextBox();
            this.pictureBox_Eye_Again = new System.Windows.Forms.PictureBox();
            this.button_Create = new System.Windows.Forms.Button();

            this.tableLayoutPanel_Window.SuspendLayout();
            this.panel_Hero.SuspendLayout();
            this.card_Panel.SuspendLayout();
            this.tableLayoutPanel_Panel.SuspendLayout();
            this.tableLayoutPanel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Back)).BeginInit();
            this.tableLayoutPanel_Password.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).BeginInit();
            this.tableLayoutPanel_Password_Again.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye_Again)).BeginInit();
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
            this.badge_Brand.Size = new System.Drawing.Size(140, 24);
            this.badge_Brand.TabIndex = 0;
            this.badge_Brand.Text = "NEW ACCOUNT";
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
            this.label_Tagline.Text = "Talent Search Made Easy.\r\nCreate a secure local account with PBKDF2 password protection.";

            //
            // card_Panel
            //
            this.card_Panel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.card_Panel.BorderRadius = 10;
            this.card_Panel.Controls.Add(this.tableLayoutPanel_Panel);
            this.card_Panel.Location = new System.Drawing.Point(520, 96);
            this.card_Panel.Name = "card_Panel";
            this.card_Panel.Padding = new System.Windows.Forms.Padding(26, 22, 26, 22);
            this.card_Panel.ShowBorder = true;
            this.card_Panel.Size = new System.Drawing.Size(446, 500);
            this.card_Panel.TabIndex = 1;

            //
            // tableLayoutPanel_Panel
            //
            this.tableLayoutPanel_Panel.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Panel.ColumnCount = 1;
            this.tableLayoutPanel_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Top, 0, 0);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Mail, 0, 1);
            this.tableLayoutPanel_Panel.Controls.Add(this.textBox_Mail, 0, 2);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Phone, 0, 3);
            this.tableLayoutPanel_Panel.Controls.Add(this.maskedTextBox_Phone, 0, 4);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Username, 0, 5);
            this.tableLayoutPanel_Panel.Controls.Add(this.textBox_Username, 0, 6);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Password, 0, 7);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Password, 0, 8);
            this.tableLayoutPanel_Panel.Controls.Add(this.label_Password_Again, 0, 9);
            this.tableLayoutPanel_Panel.Controls.Add(this.tableLayoutPanel_Password_Again, 0, 10);
            this.tableLayoutPanel_Panel.Controls.Add(this.button_Create, 0, 11);
            this.tableLayoutPanel_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Panel.Location = new System.Drawing.Point(26, 22);
            this.tableLayoutPanel_Panel.Name = "tableLayoutPanel_Panel";
            this.tableLayoutPanel_Panel.RowCount = 12;
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Panel.Size = new System.Drawing.Size(394, 522);
            this.tableLayoutPanel_Panel.TabIndex = 0;

            //
            // tableLayoutPanel_Top
            //
            this.tableLayoutPanel_Top.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel_Top.ColumnCount = 2;
            this.tableLayoutPanel_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Top.Controls.Add(this.pictureBox_Back, 0, 0);
            this.tableLayoutPanel_Top.Controls.Add(this.label_Header, 1, 0);
            this.tableLayoutPanel_Top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Top.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_Top.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tableLayoutPanel_Top.Name = "tableLayoutPanel_Top";
            this.tableLayoutPanel_Top.RowCount = 1;
            this.tableLayoutPanel_Top.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Top.Size = new System.Drawing.Size(394, 38);
            this.tableLayoutPanel_Top.TabIndex = 0;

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
            this.label_Header.Text = "Create Account";
            this.label_Header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // label_Mail
            //
            this.label_Mail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Mail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Mail.Location = new System.Drawing.Point(0, 46);
            this.label_Mail.Name = "label_Mail";
            this.label_Mail.Size = new System.Drawing.Size(394, 24);
            this.label_Mail.TabIndex = 0;
            this.label_Mail.Tag = "secondary";
            this.label_Mail.Text = "Email Address";
            this.label_Mail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // textBox_Mail
            //
            this.textBox_Mail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Mail.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBox_Mail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Mail.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Mail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Mail.Location = new System.Drawing.Point(0, 74);
            this.textBox_Mail.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.textBox_Mail.Name = "textBox_Mail";
            this.textBox_Mail.Size = new System.Drawing.Size(394, 26);
            this.textBox_Mail.TabIndex = 1;
            this.textBox_Mail.TextChanged += new System.EventHandler(this.F_Text_Box_Mail_Text_Changed);

            //
            // label_Phone
            //
            this.label_Phone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Phone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Phone.Location = new System.Drawing.Point(0, 110);
            this.label_Phone.Name = "label_Phone";
            this.label_Phone.Size = new System.Drawing.Size(394, 24);
            this.label_Phone.TabIndex = 0;
            this.label_Phone.Tag = "secondary";
            this.label_Phone.Text = "Phone Number (Optional)";
            this.label_Phone.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // maskedTextBox_Phone
            //
            this.maskedTextBox_Phone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.maskedTextBox_Phone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.maskedTextBox_Phone.Dock = System.Windows.Forms.DockStyle.Top;
            this.maskedTextBox_Phone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.maskedTextBox_Phone.Location = new System.Drawing.Point(0, 138);
            this.maskedTextBox_Phone.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.maskedTextBox_Phone.Mask = "000-000-0000";
            this.maskedTextBox_Phone.Name = "maskedTextBox_Phone";
            this.maskedTextBox_Phone.Size = new System.Drawing.Size(394, 26);
            this.maskedTextBox_Phone.TabIndex = 2;
            this.maskedTextBox_Phone.TextChanged += new System.EventHandler(this.F_Masked_Text_Box_Phone_Text_Changed);

            //
            // label_Username
            //
            this.label_Username.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Username.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Username.Location = new System.Drawing.Point(0, 174);
            this.label_Username.Name = "label_Username";
            this.label_Username.Size = new System.Drawing.Size(394, 24);
            this.label_Username.TabIndex = 0;
            this.label_Username.Tag = "secondary";
            this.label_Username.Text = "Username";
            this.label_Username.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            //
            // textBox_Username
            //
            this.textBox_Username.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_Username.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBox_Username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox_Username.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Username.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox_Username.Location = new System.Drawing.Point(0, 202);
            this.textBox_Username.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.textBox_Username.Name = "textBox_Username";
            this.textBox_Username.Size = new System.Drawing.Size(394, 26);
            this.textBox_Username.TabIndex = 3;
            this.textBox_Username.TextChanged += new System.EventHandler(this.F_Text_Box_Username_Text_Changed);

            //
            // label_Password
            //
            this.label_Password.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Password.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Password.Location = new System.Drawing.Point(0, 238);
            this.label_Password.Name = "label_Password";
            this.label_Password.Size = new System.Drawing.Size(394, 24);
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
            this.tableLayoutPanel_Password.Location = new System.Drawing.Point(0, 266);
            this.tableLayoutPanel_Password.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableLayoutPanel_Password.Name = "tableLayoutPanel_Password";
            this.tableLayoutPanel_Password.RowCount = 1;
            this.tableLayoutPanel_Password.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password.Size = new System.Drawing.Size(394, 32);
            this.tableLayoutPanel_Password.TabIndex = 4;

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
            this.textBox_Password.TabIndex = 4;
            this.textBox_Password.TextChanged += new System.EventHandler(this.F_Text_Box_Password_Text_Changed);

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
            // label_Password_Again
            //
            this.label_Password_Again.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Password_Again.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.label_Password_Again.Location = new System.Drawing.Point(0, 302);
            this.label_Password_Again.Name = "label_Password_Again";
            this.label_Password_Again.Size = new System.Drawing.Size(394, 24);
            this.label_Password_Again.TabIndex = 0;
            this.label_Password_Again.Tag = "secondary";
            this.label_Password_Again.Text = "Confirm Password";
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
            this.tableLayoutPanel_Password_Again.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Password_Again.Location = new System.Drawing.Point(0, 330);
            this.tableLayoutPanel_Password_Again.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.tableLayoutPanel_Password_Again.Name = "tableLayoutPanel_Password_Again";
            this.tableLayoutPanel_Password_Again.RowCount = 1;
            this.tableLayoutPanel_Password_Again.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Password_Again.Size = new System.Drawing.Size(394, 34);
            this.tableLayoutPanel_Password_Again.TabIndex = 5;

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
            this.textBox_Password_Again.TabIndex = 5;
            this.textBox_Password_Again.TextChanged += new System.EventHandler(this.F_Text_Box_Password_Again_Text_Changed);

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
            // button_Create
            //
            this.button_Create.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.button_Create.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Create.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Create.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.button_Create.Height = 42;
            this.button_Create.Location = new System.Drawing.Point(0, 380);
            this.button_Create.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.button_Create.Name = "button_Create";
            this.button_Create.Size = new System.Drawing.Size(394, 42);
            this.button_Create.TabIndex = 6;
            this.button_Create.Tag = "primary";
            this.button_Create.Text = "Create Account";
            this.button_Create.UseVisualStyleBackColor = false;
            this.button_Create.Click += new System.EventHandler(this.F_Button_Create_Click);

            //
            // C_Account
            //
            this.AcceptButton = this.button_Create;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1060, 720);
            this.Controls.Add(this.tableLayoutPanel_Window);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(940, 660);
            this.Name = "C_Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CV Analyser — Create Account";

            this.tableLayoutPanel_Window.ResumeLayout(false);
            this.panel_Hero.ResumeLayout(false);
            this.panel_Hero.PerformLayout();
            this.card_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.ResumeLayout(false);
            this.tableLayoutPanel_Panel.PerformLayout();
            this.tableLayoutPanel_Top.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Back)).EndInit();
            this.tableLayoutPanel_Password.ResumeLayout(false);
            this.tableLayoutPanel_Password.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye)).EndInit();
            this.tableLayoutPanel_Password_Again.ResumeLayout(false);
            this.tableLayoutPanel_Password_Again.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Eye_Again)).EndInit();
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
        private TableLayoutPanel tableLayoutPanel_Top;
        private PictureBox pictureBox_Back;
        private Label label_Header;
        private Label label_Mail;
        private TextBox textBox_Mail;
        private Label label_Phone;
        private MaskedTextBox maskedTextBox_Phone;
        private Label label_Username;
        private TextBox textBox_Username;
        private Label label_Password;
        private TableLayoutPanel tableLayoutPanel_Password;
        private TextBox textBox_Password;
        private PictureBox pictureBox_Eye;
        private Label label_Password_Again;
        private TableLayoutPanel tableLayoutPanel_Password_Again;
        private TextBox textBox_Password_Again;
        private PictureBox pictureBox_Eye_Again;
        private Button button_Create;
    }
}
