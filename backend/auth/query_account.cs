#region HEADER
// File: query_account.cs
// Project: CV_Analyser
// Description: Account data operations with SQL Server LocalDB and local JSON store fallback
#endregion

#region LIBRARIES
using System;
using System.Data.SqlClient;
using System.IO;
using CV_Analyser.Backend.Core;
#endregion

namespace CV_Analyser.Backend.Auth
{
    #region CLASSES
    // Handles CRUD operations for user accounts in SQL Server LocalDB or C_Local_Account_Store fallback
    public class C_Query_Account
    {
        #region VARIABLES
        private static readonly string Database_Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Analyser_DB.mdf");
        private static readonly string Connection_String =
            string.Format(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={0};Integrated Security=True", Database_Path);
        #endregion

        #region UTILITIES
        private static bool F_Should_Use_Local_Store()
        {
            if (!string.IsNullOrWhiteSpace(C_Local_Account_Store.CustomStorePath))
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CV_ANALYSER_DATA_DIR")))
            {
                return true;
            }

            return !File.Exists(Database_Path);
        }

        // Ensures the added hash field exists on databases created by earlier versions.
        private static void F_Ensure_Password_Hash_Column(SqlConnection p_connection)
        {
            const string query = @"
IF COL_LENGTH('dbo.Account', 'PasswordHash') IS NULL
    ALTER TABLE dbo.Account ADD PasswordHash NVARCHAR(MAX) NULL;";
            using (SqlCommand command = new SqlCommand(query, p_connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void F_Upgrade_Legacy_Password(
            SqlConnection p_connection, string p_username, string p_mail,
            string p_phone, string p_legacy_password, string p_password_hash)
        {
            const string query = @"
UPDATE dbo.Account
SET PasswordHash = @PasswordHash, Password = ''
WHERE Username = @Username AND Mail = @Mail AND Phone = @Phone
  AND PasswordHash IS NULL AND Password = @LegacyPassword;";
            using (SqlCommand command = new SqlCommand(query, p_connection))
            {
                command.Parameters.AddWithValue("@PasswordHash", p_password_hash);
                command.Parameters.AddWithValue("@Username", p_username);
                command.Parameters.AddWithValue("@Mail", p_mail);
                command.Parameters.AddWithValue("@Phone", p_phone);
                command.Parameters.AddWithValue("@LegacyPassword", p_legacy_password);
                command.ExecuteNonQuery();
            }
        }
        #endregion

        #region FUNCTIONS
        // Finds an account and verifies credentials (returns 1 on success, 0 on failure, -1 if locked out)
        public static int F_Select_Find_Account_Basic(string p_user_info, string p_password)
        {
            if (string.IsNullOrWhiteSpace(p_user_info) || string.IsNullOrEmpty(p_password))
            {
                return 0;
            }

            if (F_Should_Use_Local_Store())
            {
                return C_Local_Account_Store.VerifyLogin(p_user_info, p_password);
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection_String))
                {
                    connection.Open();
                    F_Ensure_Password_Hash_Column(connection);
                    const string query = @"
SELECT Username, Mail, Phone, Password, PasswordHash
FROM dbo.Account
WHERE Username = @User_Info OR LOWER(Mail) = LOWER(@User_Info) OR (@NormalizedPhone <> '' AND Phone = @NormalizedPhone);";

                    string normalizedPhone = C_Check.NormalizeDigitsOnly(p_user_info);
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@User_Info", p_user_info.Trim());
                        command.Parameters.AddWithValue("@NormalizedPhone", normalizedPhone);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string password_hash = reader["PasswordHash"] == DBNull.Value
                                    ? null : Convert.ToString(reader["PasswordHash"]);
                                if (!string.IsNullOrEmpty(password_hash))
                                {
                                    if (C_Password_Hasher.F_Verify(p_password, password_hash)) return 1;
                                    continue;
                                }

                                string legacy_password = reader["Password"] == DBNull.Value
                                    ? null : Convert.ToString(reader["Password"]);
                                if (!string.Equals(legacy_password, p_password, StringComparison.Ordinal)) continue;

                                string username = Convert.ToString(reader["Username"]);
                                string mail = Convert.ToString(reader["Mail"]);
                                string phone = Convert.ToString(reader["Phone"]);
                                reader.Close();
                                string upgraded_hash = C_Password_Hasher.F_Hash(p_password);
                                F_Upgrade_Legacy_Password(connection, username, mail, phone,
                                    legacy_password, upgraded_hash);
                                return 1;
                            }
                        }
                    }
                }
                return 0;
            }
            catch (SqlException ex)
            {
                C_App.F_Log_Error("F_Select_Find_Account_Basic", ex);
                return C_Local_Account_Store.VerifyLogin(p_user_info, p_password);
            }
        }

        // Returns remaining lockout duration if the account is currently locked out
        public static TimeSpan F_Get_Lockout_Remaining(string p_user_info)
        {
            TimeSpan remaining;
            if (C_Local_Account_Store.IsAccountLocked(p_user_info, out remaining))
            {
                return remaining;
            }
            return TimeSpan.Zero;
        }

        // Checks if an account exists by username, mail, or non-empty normalized phone
        public static int F_Select_Find_Account(string p_username, string p_mail, string p_phone)
        {
            string normalizedPhone = C_Check.NormalizeDigitsOnly(p_phone);

            if (F_Should_Use_Local_Store())
            {
                return C_Local_Account_Store.CountMatchingAccounts(p_username, p_mail, normalizedPhone);
            }

            try
            {
                int count = 0;
                using (SqlConnection connection = new SqlConnection(Connection_String))
                {
                    connection.Open();
                    const string query = @"
SELECT COUNT(*)
FROM dbo.Account
WHERE Username = @Username
   OR LOWER(Mail) = LOWER(@Mail)
   OR (@Phone <> '' AND Phone = @Phone);";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", (p_username ?? string.Empty).Trim());
                        command.Parameters.AddWithValue("@Mail", (p_mail ?? string.Empty).Trim());
                        command.Parameters.AddWithValue("@Phone", normalizedPhone);
                        count = (int)command.ExecuteScalar();
                    }
                }
                return count;
            }
            catch (SqlException ex)
            {
                C_App.F_Log_Error("F_Select_Find_Account", ex);
                return C_Local_Account_Store.CountMatchingAccounts(p_username, p_mail, normalizedPhone);
            }
        }

        // Checks if an account exists for the supplied email address
        public static bool F_Account_Exists_By_Email(string p_email)
        {
            if (string.IsNullOrWhiteSpace(p_email))
            {
                return false;
            }

            if (F_Should_Use_Local_Store())
            {
                return C_Local_Account_Store.AccountExistsByEmail(p_email);
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection_String))
                {
                    connection.Open();
                    const string query = "SELECT COUNT(*) FROM dbo.Account WHERE LOWER(Mail) = LOWER(@Mail);";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Mail", p_email.Trim());
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                C_App.F_Log_Error("F_Account_Exists_By_Email", ex);
                return C_Local_Account_Store.AccountExistsByEmail(p_email);
            }
        }

        // Inserts a new account record with PBKDF2-SHA256 hashed password and normalized phone
        public static void F_Insert_Account(string p_username, string p_mail, string p_phone, string p_password)
        {
            string normalizedPhone = C_Check.NormalizeDigitsOnly(p_phone);

            if (F_Should_Use_Local_Store())
            {
                C_Local_Account_Store.CreateAccount(p_username, p_mail, normalizedPhone, p_password);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection_String))
                {
                    connection.Open();
                    F_Ensure_Password_Hash_Column(connection);
                    const string query = @"INSERT INTO dbo.Account (Username, Mail, Phone, Password, PasswordHash)
VALUES (@Username, @Mail, @Phone, @Password, @PasswordHash);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", (p_username ?? string.Empty).Trim());
                        command.Parameters.AddWithValue("@Mail", (p_mail ?? string.Empty).Trim().ToLowerInvariant());
                        command.Parameters.AddWithValue("@Phone", normalizedPhone);
                        command.Parameters.AddWithValue("@Password", string.Empty);
                        command.Parameters.AddWithValue("@PasswordHash", C_Password_Hasher.F_Hash(p_password));
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                C_App.F_Log_Error("F_Insert_Account", ex);
                C_Local_Account_Store.CreateAccount(p_username, p_mail, normalizedPhone, p_password);
            }
        }

        // Updates the account password for the given email using a fresh PBKDF2-SHA256 hash
        public static bool F_Update_Password(string p_email, string p_new_plain_password)
        {
            if (string.IsNullOrWhiteSpace(p_email) || string.IsNullOrEmpty(p_new_plain_password))
            {
                return false;
            }

            if (F_Should_Use_Local_Store())
            {
                return C_Local_Account_Store.UpdatePassword(p_email, p_new_plain_password);
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection_String))
                {
                    connection.Open();
                    F_Ensure_Password_Hash_Column(connection);
                    const string query = @"
UPDATE dbo.Account
SET PasswordHash = @PasswordHash, Password = ''
WHERE LOWER(Mail) = LOWER(@Mail);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PasswordHash", C_Password_Hasher.F_Hash(p_new_plain_password));
                        command.Parameters.AddWithValue("@Mail", p_email.Trim());
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                C_App.F_Log_Error("F_Update_Password", ex);
                return C_Local_Account_Store.UpdatePassword(p_email, p_new_plain_password);
            }
        }
        #endregion
    }
    #endregion
}
