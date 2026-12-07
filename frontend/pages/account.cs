#region HEADER
// File: account.cs
// Project: CV_Analyser
// Description: Account registration form with input validation
#endregion

#region LIBRARIES
using CV_Analyser.Backend.Core;
using CV_Analyser.Frontend.Atoms;
using System;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    // Registration form for creating new user accounts
    public partial class C_Account : Form
    {
        #region VARIABLES
        bool Eye1_Active = false;
        bool Eye2_Active = false;
        #endregion

        #region FUNCTIONS
        // Initializes the registration form
        public C_Account()
        {
            InitializeComponent();
            ApplyThemeAndIcons();
        }

        private void ApplyThemeAndIcons()
        {
            C_Theme.ApplyFormTheme(this);
            badge_Brand.SetBadge("NEW ACCOUNT", "accent");
            C_Ui_Helper.F_Set_Vector_Icon(pictureBox_Back, VectorIconKind.Back, 20, C_Theme.TextSecondary);
            C_Ui_Helper.F_Apply_Eye_Icon(pictureBox_Eye, Eye1_Active);
            C_Ui_Helper.F_Apply_Eye_Icon(pictureBox_Eye_Again, Eye2_Active);
        }

        // Validates all input fields and enables create button
        private void F_Text_Control()
        {
            if (
                C_Check.F_Is_Valid_Email(textBox_Mail.Text) &&
                C_Check.F_Is_Valid_Username(textBox_Username.Text) &&
                C_Check.F_Is_Valid_Password(textBox_Password.Text) &&
                textBox_Password.Text == textBox_Password_Again.Text)
            {
                button_Create.Enabled = true;
            }
            else
            {
                button_Create.Enabled = false;
            }
        }

        // Navigates back to login form
        private void F_Picture_Box_Back_Click(object p_sender, EventArgs p_e)
        {
            C_Entry entry = new C_Entry();
            entry.FormClosed += (s, args) => this.Close();
            this.Hide();
            entry.Show();
        }

        // Toggles password visibility for the main password field
        private void F_Picture_Box_Eye_Click(object p_sender, EventArgs p_e)
        {
            Eye1_Active = C_Ui_Helper.F_Toggle_Password_Visibility(textBox_Password, pictureBox_Eye, Eye1_Active);
        }

        // Toggles password visibility for the confirmation field
        private void F_Picture_Box_Eye_Again_Click(object p_sender, EventArgs p_e)
        {
            Eye2_Active = C_Ui_Helper.F_Toggle_Password_Visibility(textBox_Password_Again, pictureBox_Eye_Again, Eye2_Active);
        }

        // Validates and highlights email field on text change
        private void F_Text_Box_Mail_Text_Changed(object p_sender, EventArgs p_e)
        {
            if (!C_Check.F_Is_Valid_Email(textBox_Mail.Text)) { textBox_Mail.BackColor = C_Theme.InputErrorBg; }
            else { textBox_Mail.BackColor = C_Theme.InputValidBg; }
        }

        // Validates and highlights phone field on text change
        private void F_Masked_Text_Box_Phone_Text_Changed(object p_sender, EventArgs p_e)
        {
            int num_length = C_Check.NormalizeDigitsOnly(maskedTextBox_Phone.Text).Length;

            if (num_length == 0) { maskedTextBox_Phone.BackColor = C_Theme.InputBg; }
            else if (num_length > 0 && num_length < 10) { maskedTextBox_Phone.BackColor = C_Theme.InputErrorBg; }
            else { maskedTextBox_Phone.BackColor = C_Theme.InputValidBg; }
        }

        // Validates username and strips non-letter characters on text change
        private void F_Text_Box_Username_Text_Changed(object p_sender, EventArgs p_e)
        {
            string current = textBox_Username.Text ?? string.Empty;
            string sanitized = C_Check.SanitizeLettersOnly(current);
            if (!string.Equals(current, sanitized, StringComparison.Ordinal))
            {
                textBox_Username.Text = sanitized;
                textBox_Username.SelectionStart = sanitized.Length;
            }

            if (textBox_Username.TextLength < 4) { textBox_Username.BackColor = C_Theme.InputErrorBg; }
            else { textBox_Username.BackColor = C_Theme.InputValidBg; }
        }

        // Validates and highlights password field on text change
        private void F_Text_Box_Password_Text_Changed(object p_sender, EventArgs p_e)
        {
            if (!C_Check.F_Is_Valid_Password(textBox_Password.Text)) { textBox_Password.BackColor = C_Theme.InputErrorBg; }
            else { textBox_Password.BackColor = C_Theme.InputValidBg; }
        }

        // Validates password confirmation field on text change
        private void F_Text_Box_Password_Again_Text_Changed(object p_sender, EventArgs p_e)
        {
            if (textBox_Password.Text != textBox_Password_Again.Text || textBox_Password_Again.TextLength < 5)
            {
                textBox_Password_Again.BackColor = C_Theme.InputErrorBg;
            }
            else
            {
                textBox_Password_Again.BackColor = C_Theme.InputValidBg;
            }
        }

        // Checks if required registration fields are empty or invalid
        private bool F_Textbox_Is_Null()
        {
            string warning_message = "";
            int num_length = C_Check.NormalizeDigitsOnly(maskedTextBox_Phone.Text).Length;

            if (!C_Check.F_Is_Valid_Email(textBox_Mail.Text))
            {
                warning_message += "Please enter a valid email address\n";
            }

            if (num_length > 0 && num_length < 10)
            {
                warning_message += "Phone number must contain at least 10 digits\n";
            }

            if (!C_Check.F_Is_Valid_Username(textBox_Username.Text))
            {
                warning_message += "Username must be at least 4 valid characters\n";
            }

            if (!C_Check.F_Is_Valid_Password(textBox_Password.Text))
            {
                warning_message += "Password must be at least 5 characters with a letter and a digit\n";
            }

            if (textBox_Password_Again.TextLength < 5)
            {
                warning_message += "Password confirmation cannot be left empty\n";
            }

            if (!string.IsNullOrEmpty(warning_message))
            {
                MessageBox.Show(
                    warning_message,
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        // Checks if both password fields match
        private bool F_Password_Is_Same()
        {
            if (textBox_Password.Text != textBox_Password_Again.Text)
            {
                MessageBox.Show(
                    "Passwords do not match",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        // Handles account creation with validation and duplicate check
        private void F_Button_Create_Click(object p_sender, EventArgs p_e)
        {
            string username = (textBox_Username.Text ?? string.Empty).Trim();
            string mail = (textBox_Mail.Text ?? string.Empty).Trim();
            string phone = C_Check.NormalizeDigitsOnly(maskedTextBox_Phone.Text);
            string password = textBox_Password.Text;

            if (!F_Textbox_Is_Null())
            {
                if (F_Password_Is_Same())
                {
                    if (Backend.Auth.C_Query_Account.F_Select_Find_Account(username, mail, phone) > 0)
                    {
                        MessageBox.Show(
                            "This user already exists",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                    else
                    {
                        Backend.Auth.C_Query_Account.F_Insert_Account(username, mail, phone, password);
                        MessageBox.Show(
                            "Your User Registration has been Created",
                            "Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        C_Entry entry = new C_Entry();
                        entry.FormClosed += (s, args) => this.Close();
                        this.Hide();
                        entry.Show();
                    }
                }
            }
        }
        #endregion
    }
    #endregion
}
