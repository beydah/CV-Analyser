#region HEADER
// File: entry.cs
// Project: CV_Analyser
// Description: Login form handling user authentication
#endregion

#region LIBRARIES
using CV_Analyser.Frontend.Atoms;
using System;
using System.Drawing;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    // Login form for user authentication
    public partial class C_Entry : Form
    {
        #region VARIABLES
        bool Eye_Active = false;
        #endregion

        #region FUNCTIONS
        // Initializes the login form
        public C_Entry()
        {
            InitializeComponent();
            ApplyThemeAndIcons();
        }

        private void ApplyThemeAndIcons()
        {
            C_Theme.ApplyFormTheme(this);
            badge_Brand.SetBadge("RECRUITING WORKSPACE", "accent");
            C_Ui_Helper.F_Apply_Eye_Icon(pictureBox_Eye, Eye_Active);
        }

        // Highlights username field on text change
        private void F_Text_Box_Username_Mail_Phone_Text_Changed(object p_sender, EventArgs p_e)
        {
            textBox_Username_Mail_Phone.BackColor = C_Theme.InputBg;
        }

        // Highlights password field on text change
        private void F_Text_Box_Password_Text_Changed(object p_sender, EventArgs p_e)
        {
            textBox_Password.BackColor = C_Theme.InputBg;
        }

        // Toggles password visibility using shared atom helper
        private void F_Picture_Box_Eye_Click(object p_sender, EventArgs p_e)
        {
            Eye_Active = C_Ui_Helper.F_Toggle_Password_Visibility(textBox_Password, pictureBox_Eye, Eye_Active);
        }

        // Checks if required login fields are empty
        private bool F_Textbox_Is_Null()
        {
            string warning_message = "";
            if (string.IsNullOrEmpty(textBox_Username_Mail_Phone.Text) || string.IsNullOrEmpty(textBox_Password.Text))
            {
                if (string.IsNullOrEmpty(textBox_Username_Mail_Phone.Text))
                {
                    warning_message += "Username / Mail / Phone cannot be left empty\n";
                    textBox_Username_Mail_Phone.BackColor = C_Theme.InputErrorBg;
                }
                if (string.IsNullOrEmpty(textBox_Password.Text))
                {
                    warning_message += "Password cannot be left empty\n";
                    textBox_Password.BackColor = C_Theme.InputErrorBg;
                }
                MessageBox.Show(
                    warning_message,
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        // Handles login button click with credential verification
        private void F_Button_Sign_Click(object p_sender, EventArgs p_e)
        {
            if (!F_Textbox_Is_Null())
            {
                int auth_result = Backend.Auth.C_Query_Account.F_Select_Find_Account_Basic(
                    textBox_Username_Mail_Phone.Text,
                    textBox_Password.Text);
                if (auth_result > 0)
                {
                    C_Analyser analyser = new C_Analyser();
                    analyser.FormClosed += (s, args) => this.Close();
                    this.Hide();
                    analyser.Show();
                }
                else if (auth_result < 0)
                {
                    TimeSpan remaining = Backend.Auth.C_Query_Account.F_Get_Lockout_Remaining(textBox_Username_Mail_Phone.Text);
                    int minutes = Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes));
                    MessageBox.Show(
                        string.Format("Too many failed login attempts. Your account is locked for {0} minute(s). Please try again later.", minutes),
                        "Account Locked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    textBox_Username_Mail_Phone.BackColor = C_Theme.InputErrorBg;
                    textBox_Password.BackColor = C_Theme.InputErrorBg;
                }
                else
                {
                    MessageBox.Show(
                        "Username or Password is wrong",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    textBox_Username_Mail_Phone.BackColor = C_Theme.InputErrorBg;
                    textBox_Password.BackColor = C_Theme.InputErrorBg;
                }
            }
        }

        // Navigates to account creation form
        private void F_Button_Create_Click(object p_sender, EventArgs p_e)
        {
            C_Account account = new C_Account();
            account.FormClosed += (s, args) => this.Close();
            this.Hide();
            account.Show();
        }

        // Navigates to password reset form
        private void F_Link_Label_Password_Link_Clicked(object p_sender, LinkLabelLinkClickedEventArgs p_e)
        {
            C_Password password = new C_Password();
            password.FormClosed += (s, args) => this.Close();
            this.Hide();
            password.Show();
        }
        #endregion
    }
    #endregion
}
