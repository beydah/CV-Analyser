#region HEADER
// File: local_account_store.cs
// Project: CV_Analyser
// Description: Atomic JSON-backed local account store with PBKDF2-SHA256 and brute-force lockout
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CV_Analyser.Backend.Core;
using Newtonsoft.Json;
#endregion

namespace CV_Analyser.Backend.Auth
{
    #region CLASSES
    // Serializable account record persisted in the local JSON store
    public sealed class C_Local_Account_Record
    {
        public string Username { get; set; }
        public string Mail { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime? LockoutUntilUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }

    // Provides thread-safe, atomic local account persistence and lockout enforcement
    public static class C_Local_Account_Store
    {
        #region CONSTANTS
        public const int MaxFailedAttempts = 5;
        public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
        #endregion

        #region VARIABLES
        private static readonly object SyncRoot = new object();

        // Optional path override for isolated automated tests
        public static string CustomStorePath { get; set; }
        #endregion

        #region UTILITIES
        // Resolves the active accounts.json path using CustomStorePath, CV_ANALYSER_DATA_DIR, or %LocalAppData%
        public static string GetStorePath()
        {
            if (!string.IsNullOrWhiteSpace(CustomStorePath))
            {
                return Path.GetFullPath(CustomStorePath.Trim());
            }

            string dataDir = Environment.GetEnvironmentVariable("CV_ANALYSER_DATA_DIR");
            if (!string.IsNullOrWhiteSpace(dataDir))
            {
                return Path.Combine(Path.GetFullPath(dataDir.Trim()), "accounts.json");
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "CV_Analyser", "accounts.json");
        }

        private static List<C_Local_Account_Record> LoadAccountsUnsafe()
        {
            string path = GetStorePath();
            if (!File.Exists(path))
            {
                return new List<C_Local_Account_Record>();
            }

            string json = File.ReadAllText(path, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<C_Local_Account_Record>();
            }

            List<C_Local_Account_Record> records = JsonConvert.DeserializeObject<List<C_Local_Account_Record>>(json);
            return records ?? new List<C_Local_Account_Record>();
        }

        private static void SaveAccountsUnsafe(List<C_Local_Account_Record> p_accounts)
        {
            string path = GetStorePath();
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = Path.Combine(
                string.IsNullOrEmpty(directory) ? "." : directory,
                "accounts.json." + Guid.NewGuid().ToString("N") + ".tmp");

            string json = JsonConvert.SerializeObject(p_accounts ?? new List<C_Local_Account_Record>(), Formatting.Indented);

            try
            {
                using (FileStream stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    writer.Write(json);
                    writer.Flush();
                    stream.Flush(true);
                }

                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, null, true);
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try
                    {
                        File.Delete(tempPath);
                    }
                    catch
                    {
                        // Best-effort cleanup of temp file
                    }
                }
            }
        }

        private static C_Local_Account_Record FindByUserInfo(List<C_Local_Account_Record> p_accounts, string p_user_info)
        {
            string trimmed = (p_user_info ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return null;
            }

            string normalizedDigits = C_Check.NormalizeDigitsOnly(trimmed);
            bool canMatchPhone = !string.IsNullOrEmpty(normalizedDigits) && !trimmed.Any(char.IsLetter);

            return p_accounts.FirstOrDefault(r =>
                string.Equals(r.Username, trimmed, StringComparison.OrdinalIgnoreCase)
                || string.Equals(r.Mail, trimmed, StringComparison.OrdinalIgnoreCase)
                || (canMatchPhone && !string.IsNullOrEmpty(r.Phone) && string.Equals(r.Phone, normalizedDigits, StringComparison.Ordinal)));
        }
        #endregion

        #region FUNCTIONS
        // Verifies login credentials and enforces 5-attempt, 5-minute brute-force lockout
        // Returns: 1 = authenticated, 0 = invalid credentials, -1 = account locked
        public static int VerifyLogin(string p_user_info, string p_password, out TimeSpan p_remaining_lockout)
        {
            p_remaining_lockout = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(p_user_info) || string.IsNullOrEmpty(p_password))
            {
                return 0;
            }

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                C_Local_Account_Record record = FindByUserInfo(accounts, p_user_info);
                if (record == null)
                {
                    return 0;
                }

                DateTime now = DateTime.UtcNow;
                bool dirty = false;

                if (record.LockoutUntilUtc.HasValue)
                {
                    if (now < record.LockoutUntilUtc.Value)
                    {
                        p_remaining_lockout = record.LockoutUntilUtc.Value - now;
                        return -1;
                    }

                    record.LockoutUntilUtc = null;
                    record.FailedAttempts = 0;
                    dirty = true;
                }

                if (C_Password_Hasher.F_Verify(p_password, record.PasswordHash))
                {
                    if (record.FailedAttempts != 0 || record.LockoutUntilUtc.HasValue || dirty)
                    {
                        record.FailedAttempts = 0;
                        record.LockoutUntilUtc = null;
                        record.UpdatedAtUtc = now;
                        SaveAccountsUnsafe(accounts);
                    }
                    return 1;
                }

                record.FailedAttempts++;
                record.UpdatedAtUtc = now;
                if (record.FailedAttempts >= MaxFailedAttempts)
                {
                    record.LockoutUntilUtc = now.Add(LockoutDuration);
                    SaveAccountsUnsafe(accounts);
                    p_remaining_lockout = LockoutDuration;
                    return -1;
                }

                SaveAccountsUnsafe(accounts);
                return 0;
            }
        }

        // Overload returning login status without lockout duration output
        public static int VerifyLogin(string p_user_info, string p_password)
        {
            TimeSpan ignored;
            return VerifyLogin(p_user_info, p_password, out ignored);
        }

        // Checks whether the matching account is currently locked out
        public static bool IsAccountLocked(string p_user_info, out TimeSpan p_remaining_lockout)
        {
            p_remaining_lockout = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(p_user_info))
            {
                return false;
            }

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                C_Local_Account_Record record = FindByUserInfo(accounts, p_user_info);
                if (record == null || !record.LockoutUntilUtc.HasValue)
                {
                    return false;
                }

                DateTime now = DateTime.UtcNow;
                if (now < record.LockoutUntilUtc.Value)
                {
                    p_remaining_lockout = record.LockoutUntilUtc.Value - now;
                    return true;
                }

                return false;
            }
        }

        // Counts accounts matching username, email, or non-empty normalized phone
        public static int CountMatchingAccounts(string p_username, string p_mail, string p_phone)
        {
            string normalizedUser = (p_username ?? string.Empty).Trim();
            string normalizedMail = (p_mail ?? string.Empty).Trim();
            string normalizedPhone = C_Check.NormalizeDigitsOnly(p_phone);

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                return accounts.Count(r =>
                    (!string.IsNullOrEmpty(normalizedUser) && string.Equals(r.Username, normalizedUser, StringComparison.OrdinalIgnoreCase))
                    || (!string.IsNullOrEmpty(normalizedMail) && string.Equals(r.Mail, normalizedMail, StringComparison.OrdinalIgnoreCase))
                    || (!string.IsNullOrEmpty(normalizedPhone) && !string.IsNullOrEmpty(r.Phone) && string.Equals(r.Phone, normalizedPhone, StringComparison.Ordinal)));
            }
        }

        // Checks whether an account exists for the supplied email address
        public static bool AccountExistsByEmail(string p_email)
        {
            string normalizedMail = (p_email ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(normalizedMail))
            {
                return false;
            }

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                return accounts.Any(r => string.Equals(r.Mail, normalizedMail, StringComparison.OrdinalIgnoreCase));
            }
        }

        // Creates a new account with PBKDF2-SHA256 password hash and atomic persistence
        public static void CreateAccount(string p_username, string p_mail, string p_phone, string p_plain_password)
        {
            string normalizedUser = (p_username ?? string.Empty).Trim();
            string normalizedMail = (p_mail ?? string.Empty).Trim().ToLowerInvariant();
            string normalizedPhone = C_Check.NormalizeDigitsOnly(p_phone);

            if (string.IsNullOrEmpty(normalizedUser))
            {
                throw new ArgumentException("Username cannot be empty.", "p_username");
            }

            if (string.IsNullOrEmpty(normalizedMail))
            {
                throw new ArgumentException("Email cannot be empty.", "p_mail");
            }

            if (string.IsNullOrEmpty(p_plain_password))
            {
                throw new ArgumentException("Password cannot be empty.", "p_plain_password");
            }

            string passwordHash = C_Password_Hasher.F_Hash(p_plain_password);
            DateTime now = DateTime.UtcNow;

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                bool duplicate = accounts.Any(r =>
                    string.Equals(r.Username, normalizedUser, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(r.Mail, normalizedMail, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrEmpty(normalizedPhone) && !string.IsNullOrEmpty(r.Phone) && string.Equals(r.Phone, normalizedPhone, StringComparison.Ordinal)));

                if (duplicate)
                {
                    throw new InvalidOperationException("An account with the same username, email, or phone already exists.");
                }

                accounts.Add(new C_Local_Account_Record
                {
                    Username = normalizedUser,
                    Mail = normalizedMail,
                    Phone = normalizedPhone,
                    PasswordHash = passwordHash,
                    FailedAttempts = 0,
                    LockoutUntilUtc = null,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now
                });

                SaveAccountsUnsafe(accounts);
            }
        }

        // Updates the account password for the given email using PBKDF2-SHA256 and clears any lockout state
        public static bool UpdatePassword(string p_email, string p_new_plain_password)
        {
            string normalizedMail = (p_email ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(normalizedMail) || string.IsNullOrEmpty(p_new_plain_password))
            {
                return false;
            }

            string newHash = C_Password_Hasher.F_Hash(p_new_plain_password);

            lock (SyncRoot)
            {
                List<C_Local_Account_Record> accounts = LoadAccountsUnsafe();
                C_Local_Account_Record record = accounts.FirstOrDefault(r =>
                    string.Equals(r.Mail, normalizedMail, StringComparison.OrdinalIgnoreCase));

                if (record == null)
                {
                    return false;
                }

                record.PasswordHash = newHash;
                record.FailedAttempts = 0;
                record.LockoutUntilUtc = null;
                record.UpdatedAtUtc = DateTime.UtcNow;

                SaveAccountsUnsafe(accounts);
                return true;
            }
        }
        #endregion
    }
    #endregion
}
