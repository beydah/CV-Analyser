#region HEADER
// File: mail.cs
// Project: CV_Analyser
// Description: Password recovery code generation, verification, and SMTP/local outbox delivery
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
#endregion

namespace CV_Analyser.Backend.Core
{
    #region CLASSES
    // Handles CSPRNG password recovery code issuance and single-use verification
    public class C_Mail
    {
        #region NESTED TYPES
        private sealed class RecoveryEntry
        {
            public byte[] CodeHash { get; set; }
            public DateTime ExpiresAtUtc { get; set; }
            public int FailedAttempts { get; set; }
        }
        #endregion

        #region CONSTANTS
        private const int CodeDigitCount = 6;
        private const int CodeModuloRange = 1000000;
        private const int MaxVerificationAttempts = 5;
        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);
        #endregion

        #region VARIABLES
        private static readonly object SyncRoot = new object();
        private static readonly Dictionary<string, RecoveryEntry> PendingCodes =
            new Dictionary<string, RecoveryEntry>(StringComparer.OrdinalIgnoreCase);

        // Optional override for isolated automated tests
        public static string CustomOutboxPath { get; set; }
        #endregion

        #region UTILITIES
        private static string NormalizeEmail(string p_email)
        {
            return (p_email ?? string.Empty).Trim().ToLowerInvariant();
        }

        private static string GenerateSixDigitCode()
        {
            uint maxUnbiased = uint.MaxValue - (uint.MaxValue % CodeModuloRange);
            byte[] buffer = new byte[4];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                while (true)
                {
                    rng.GetBytes(buffer);
                    uint value = BitConverter.ToUInt32(buffer, 0);
                    if (value < maxUnbiased)
                    {
                        return (value % CodeModuloRange).ToString("D6");
                    }
                }
            }
        }

        private static byte[] HashCode(string p_email, string p_code)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] payload = Encoding.UTF8.GetBytes(p_email + ":" + p_code);
                return sha256.ComputeHash(payload);
            }
        }

        private static bool ConstantTimeEquals(byte[] p_left, byte[] p_right)
        {
            if (p_left == null || p_right == null || p_left.Length != p_right.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < p_left.Length; i++)
            {
                diff |= p_left[i] ^ p_right[i];
            }
            return diff == 0;
        }

        private static string GetOutboxLogPath()
        {
            if (!string.IsNullOrWhiteSpace(CustomOutboxPath))
            {
                return CustomOutboxPath;
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "CV_Analyser", "recovery_outbox.log");
        }

        private static string GetFirstEnvVar(params string[] p_names)
        {
            for (int i = 0; i < p_names.Length; i++)
            {
                string value = Environment.GetEnvironmentVariable(p_names[i]);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }
            return null;
        }

        private static void DeliverRecoveryCode(string p_email, string p_code, DateTime p_expires_utc)
        {
            string smtpHost = GetFirstEnvVar("CV_ANALYSER_SMTP_HOST", "SMTP_HOST");
            if (string.IsNullOrWhiteSpace(smtpHost))
            {
                WriteLocalOutbox(p_email, p_code, p_expires_utc);
                return;
            }

            int smtpPort = 587;
            string portText = GetFirstEnvVar("CV_ANALYSER_SMTP_PORT", "SMTP_PORT");
            int parsedPort;
            if (!string.IsNullOrWhiteSpace(portText) && int.TryParse(portText, out parsedPort) && parsedPort > 0)
            {
                smtpPort = parsedPort;
            }

            string smtpUser = GetFirstEnvVar("CV_ANALYSER_SMTP_USER", "SMTP_USER");
            string smtpPass = GetFirstEnvVar("CV_ANALYSER_SMTP_PASS", "SMTP_PASS");
            string smtpFrom = GetFirstEnvVar("CV_ANALYSER_SMTP_FROM", "SMTP_FROM") ?? smtpUser ?? "noreply@cvanalyser.local";

            using (SmtpClient client = new SmtpClient(smtpHost, smtpPort))
            {
                client.EnableSsl = true;
                if (!string.IsNullOrEmpty(smtpUser))
                {
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass ?? string.Empty);
                }

                using (MailMessage message = new MailMessage(smtpFrom, p_email))
                {
                    message.Subject = "CV Analyser Password Recovery Code";
                    message.Body = string.Format(
                        "Your CV Analyser password recovery code is: {0}{1}This code expires in 10 minutes.",
                        p_code,
                        Environment.NewLine);
                    client.Send(message);
                }
            }
        }

        private static void WriteLocalOutbox(string p_email, string p_code, DateTime p_expires_utc)
        {
            string outboxPath = GetOutboxLogPath();
            string directory = Path.GetDirectoryName(outboxPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string line = string.Format(
                "[{0:O}] To: {1} | Code: {2} | ExpiresUtc: {3:O}{4}",
                DateTime.UtcNow,
                p_email,
                p_code,
                p_expires_utc,
                Environment.NewLine);

            lock (SyncRoot)
            {
                File.AppendAllText(outboxPath, line, Encoding.UTF8);
            }
        }
        #endregion

        #region FUNCTIONS
        // Generates a 6-digit CSPRNG recovery code valid for 10 minutes and delivers it via SMTP or local outbox
        public static string GenerateRecoveryCode(string p_email)
        {
            string normalizedEmail = NormalizeEmail(p_email);
            if (string.IsNullOrWhiteSpace(normalizedEmail) || !C_Check.F_Is_Valid_Email(normalizedEmail))
            {
                throw new ArgumentException("A valid email address is required.", "p_email");
            }

            string code = GenerateSixDigitCode();
            DateTime expiresUtc = DateTime.UtcNow.Add(CodeLifetime);
            byte[] codeHash = HashCode(normalizedEmail, code);

            lock (SyncRoot)
            {
                PendingCodes[normalizedEmail] = new RecoveryEntry
                {
                    CodeHash = codeHash,
                    ExpiresAtUtc = expiresUtc,
                    FailedAttempts = 0
                };
            }

            DeliverRecoveryCode(normalizedEmail, code, expiresUtc);
            return code;
        }

        // Verifies a 6-digit recovery code with single-use consumption, 10-minute expiry, and max 5 attempts
        public static bool VerifyRecoveryCode(string p_email, string p_code)
        {
            string normalizedEmail = NormalizeEmail(p_email);
            string trimmedCode = (p_code ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(normalizedEmail) || trimmedCode.Length != CodeDigitCount)
            {
                return false;
            }

            for (int i = 0; i < trimmedCode.Length; i++)
            {
                if (trimmedCode[i] < '0' || trimmedCode[i] > '9')
                {
                    return false;
                }
            }

            byte[] candidateHash = HashCode(normalizedEmail, trimmedCode);

            lock (SyncRoot)
            {
                RecoveryEntry entry;
                if (!PendingCodes.TryGetValue(normalizedEmail, out entry))
                {
                    return false;
                }

                if (DateTime.UtcNow > entry.ExpiresAtUtc || entry.FailedAttempts >= MaxVerificationAttempts)
                {
                    PendingCodes.Remove(normalizedEmail);
                    return false;
                }

                if (ConstantTimeEquals(entry.CodeHash, candidateHash))
                {
                    PendingCodes.Remove(normalizedEmail);
                    return true;
                }

                entry.FailedAttempts++;
                if (entry.FailedAttempts >= MaxVerificationAttempts)
                {
                    PendingCodes.Remove(normalizedEmail);
                }

                return false;
            }
        }

        // Clears any pending recovery codes (intended for test cleanup)
        public static void ClearPendingCodes()
        {
            lock (SyncRoot)
            {
                PendingCodes.Clear();
            }
        }
        #endregion
    }
    #endregion
}
