#region HEADER
// File: password.cs
// Project: CV_Analyser
// Description: Password reset form with CSPRNG verification code flow
#endregion

#region LIBRARIES
using CV_Analyser.Backend.Auth;
using CV_Analyser.Backend.Core;
using CV_Analyser.Frontend.Atoms;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Pages
{
    #region CLASSES
    // Password reset form with multi-step verification workflow
    public partial class C_Password : Form
    {
        #region VARIABLES
        bool Eye1_Active = false;
        bool Eye2_Active = false;
        string Pending_Email = null;
        string Verified_Email = null;
        bool Is_Code_Verified = false;
        #endregion

        #region FUNCTIONS
        // Initializes the password reset form and binds change button handler
        public C_Password()
        {
            InitializeComponent();
            this.button_Change.Click += new System.EventHandler(this.F_Button_Change_Click);
        }

        // Hides verification and password sections on initial load
        private void F_Password_Load(object p_sender, EventArgs p_e)
        {
            groupBox_Verification_Code.Visible = false;
            groupBox_Password.Visible = false;
            groupBox_Password_Again.Visible = false;
            tableLayoutPanel_Change.Visible = false;
        }

        // Navigates back to login form
        private void F_Picture_Box_Back_Click(object p_sender, EventArgs p_e)
        {
            C_Entry entry = new C_Entry();
            entry.FormClosed += (s, args) => this.Close();
            this.Hide();
            entry.Show();
        }

        // Validates email input and invalidates any previous verification state on text change
        private void F_Text_Box_Mail_Phone_Text_Changed(object p_sender, EventArgs p_e)
        {
            Is_Code_Verified = false;
            Verified_Email = null;
            Pending_Email = null;
            groupBox_Verification_Code.Visible = false;
            groupBox_Password.Visible = false;
            groupBox_Password_Again.Visible = false;
            tableLayoutPanel_Change.Visible = false;

            if (!C_Check.F_Is_Valid_Email(textBox_Mail_Phone.Text))
            {
                textBox_Mail_Phone.BackColor = Color.MistyRose;
            }
            else
            {
                textBox_Mail_Phone.BackColor = Color.Honeydew;
            }
        }

        // Checks if the email field is empty or invalid
        private bool F_Mail_Phone_Is_Null()
        {
            if (!C_Check.F_Is_Valid_Email(textBox_Mail_Phone.Text))
            {
                MessageBox.Show
                        ("Please enter a valid registered email address.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        // Issues a 6-digit CSPRNG recovery code to a registered email address
        private void F_Button_Send_Code_Click(object p_sender, EventArgs p_e)
        {
            if (F_Mail_Phone_Is_Null())
            {
                return;
            }

            string email = (textBox_Mail_Phone.Text ?? string.Empty).Trim();
            if (!C_Query_Account.F_Account_Exists_By_Email(email))
            {
                Pending_Email = null;
                Verified_Email = null;
                Is_Code_Verified = false;
                groupBox_Verification_Code.Visible = false;
                groupBox_Password.Visible = false;
                groupBox_Password_Again.Visible = false;
                tableLayoutPanel_Change.Visible = false;

                MessageBox.Show
                    ("No account found for this email address.", "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                C_Mail.GenerateRecoveryCode(email);
                Pending_Email = email;
                Verified_Email = null;
                Is_Code_Verified = false;
                maskedTextBox_Code.Text = string.Empty;
                groupBox_Password.Visible = false;
                groupBox_Password_Again.Visible = false;
                tableLayoutPanel_Change.Visible = false;
                groupBox_Verification_Code.Visible = true;

                MessageBox.Show(
                    "A 6-digit recovery code has been sent. Please check your email or local recovery outbox.",
                    "Verification Code Sent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                C_App.F_Log_Error("F_Button_Send_Code_Click", ex);
                MessageBox.Show(
                    "Could not generate recovery code. Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Verifies the 6-digit recovery code using C_Mail.VerifyRecoveryCode before revealing password fields
        private void F_Button_Verification_Code_Click(object p_sender, EventArgs p_e)
        {
            if (string.IsNullOrWhiteSpace(Pending_Email))
            {
                MessageBox.Show(
                    "Please request a verification code first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string code = (maskedTextBox_Code.Text ?? string.Empty).Trim();
            if (code.Length != 6 || !code.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Please enter the 6-digit verification code.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!C_Mail.VerifyRecoveryCode(Pending_Email, code))
            {
                Is_Code_Verified = false;
                Verified_Email = null;
                groupBox_Password.Visible = false;
                groupBox_Password_Again.Visible = false;
                tableLayoutPanel_Change.Visible = false;

                MessageBox.Show(
                    "Invalid, expired, or exhausted verification code. Please request a new code.",
                    "Verification Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Is_Code_Verified = true;
            Verified_Email = Pending_Email;
            groupBox_Password.Visible = true;
            groupBox_Password_Again.Visible = true;
            tableLayoutPanel_Change.Visible = true;
        }

        // Saves the new PBKDF2-SHA256 hashed password after verified code confirmation
        private void F_Button_Change_Click(object p_sender, EventArgs p_e)
        {
            if (!Is_Code_Verified || string.IsNullOrWhiteSpace(Verified_Email))
            {
                MessageBox.Show(
                    "Please verify your recovery code first.",
                    "Authorization Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            string newPassword = textBox_Password.Text ?? string.Empty;
            string confirmPassword = textBox_Password_Again.Text ?? string.Empty;

            if (!C_Check.F_Is_Valid_Password(newPassword))
            {
                MessageBox.Show(
                    "Password must be at least 5 characters long and contain both a letter and a digit.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!C_Query_Account.F_Update_Password(Verified_Email, newPassword))
            {
                MessageBox.Show(
                    "Failed to update password. Account was not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Is_Code_Verified = false;
            Pending_Email = null;
            Verified_Email = null;
            textBox_Password.Clear();
            textBox_Password_Again.Clear();

            MessageBox.Show(
                "Your password has been updated successfully.",
                "Password Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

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
        #endregion
    }
    #endregion
}
