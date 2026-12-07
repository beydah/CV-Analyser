using System;
using System.Collections;
using System.IO;
using System.Reflection;
using CV_Analyser.Backend.Auth;
using CV_Analyser.Backend.Core;

namespace CV_Analyser.Tests
{
    public static class SecurityAuthTests
    {
        private static void Check(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception("SecurityAuthTests failed: " + message);
            }
        }

        private static void ExpectThrows<TException>(Action action, string message) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw new Exception("SecurityAuthTests failed (" + message + "): expected "
                    + typeof(TException).Name + " but got " + ex.GetType().Name + ": " + ex.Message);
            }
            throw new Exception("SecurityAuthTests failed (" + message + "): expected "
                + typeof(TException).Name + " but no exception was thrown.");
        }

        private static void TestPasswordHasher()
        {
            string hash1 = C_Password_Hasher.F_Hash("ValidPass1");
            string hash2 = C_Password_Hasher.F_Hash("ValidPass1");
            string[] parts = hash1.Split('$');

            Check(parts.Length == 4 && parts[0] == "pbkdf2-sha256" && parts[1] == "600000",
                "Password hash must use pbkdf2-sha256 with 600000 iterations.");
            Check(!string.Equals(hash1, hash2, StringComparison.Ordinal),
                "Each password hash must use a unique random salt.");
            Check(C_Password_Hasher.F_Verify("ValidPass1", hash1),
                "Correct password must verify against its PBKDF2-SHA256 hash.");
            Check(!C_Password_Hasher.F_Verify("WrongPass1", hash1),
                "Wrong password must be rejected.");
            Check(!C_Password_Hasher.F_Verify(string.Empty, hash1),
                "Empty password must be rejected.");
            Check(!C_Password_Hasher.F_Verify("ValidPass1", "pbkdf2-sha256$1000$bad$hash"),
                "Tampered or non-compliant PBKDF2 hash must be rejected.");
        }

        private static void TestPathGuard(string tempDir)
        {
            Check(!C_Path_Guard.IsSafeSubfolderName(".."), "Parent traversal '..' must be rejected.");
            Check(!C_Path_Guard.IsSafeSubfolderName("../outside"), "Relative traversal must be rejected.");
            Check(!C_Path_Guard.IsSafeSubfolderName("a..b"), "Embedded '..' traversal must be rejected.");
            Check(!C_Path_Guard.IsSafeSubfolderName("CON"), "Windows reserved device name 'CON' must be rejected.");
            Check(!C_Path_Guard.IsSafeSubfolderName("con.txt"), "Reserved device name with extension must be rejected.");
            Check(C_Path_Guard.IsSafeSubfolderName("Top_Candidates_2026"), "Safe folder name must be accepted.");

            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ResolveSafeDirectory(tempDir, "..\\escape"),
                "Directory traversal must be blocked.");
            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ResolveSafeDirectory(tempDir, "CON"),
                "Reserved device name directory must be blocked.");

            string safeDir = C_Path_Guard.ResolveSafeDirectory(tempDir, "Top_Candidates");
            Check(safeDir.StartsWith(Path.GetFullPath(tempDir), StringComparison.OrdinalIgnoreCase),
                "Resolved safe directory must remain inside the base directory.");

            string validPdf = Path.Combine(tempDir, "valid.pdf");
            File.WriteAllBytes(validPdf, new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34 });
            string fakePdf = Path.Combine(tempDir, "fake.pdf");
            File.WriteAllText(fakePdf, "MZ_NOT_A_PDF_HEADER");
            string textFile = Path.Combine(tempDir, "notes.txt");
            File.WriteAllText(textFile, "%PDF-1.4");

            string resolvedPdf = C_Path_Guard.ResolveSafePdfFile(tempDir, "valid.pdf");
            Check(string.Equals(resolvedPdf, Path.GetFullPath(validPdf), StringComparison.OrdinalIgnoreCase),
                "Valid PDF with %PDF- magic header must be accepted.");

            ExpectThrows<UnauthorizedAccessException>(
                () => C_Path_Guard.ResolveSafePdfFile(tempDir, "..\\escape.pdf"),
                "PDF path traversal must throw UnauthorizedAccessException.");
            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ResolveSafePdfFile(tempDir, "CON.pdf"),
                "Reserved device name PDF must be rejected.");
            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ResolveSafePdfFile(tempDir, "notes.txt"),
                "Non-.pdf extension must be rejected.");
            ExpectThrows<InvalidDataException>(
                () => C_Path_Guard.ResolveSafePdfFile(tempDir, "fake.pdf"),
                "Fake .pdf without %PDF- magic header must be rejected.");

            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ValidateHttpsUrl("file:///C:/Windows/win.ini"),
                "file:// URL scheme must be rejected.");
            ExpectThrows<ArgumentException>(
                () => C_Path_Guard.ValidateHttpsUrl("http://example.com"),
                "http:// URL scheme must be rejected.");

            string validUrl = C_Path_Guard.ValidateHttpsUrl("https://beydahsaglam.com/cv-analyser");
            Check(string.Equals(validUrl, "https://beydahsaglam.com/cv-analyser", StringComparison.OrdinalIgnoreCase),
                "https:// URL must be accepted.");
        }

        private static void TestAccountStoreAndOtp(string tempDir)
        {
            string previousStorePath = C_Local_Account_Store.CustomStorePath;
            string previousOutboxPath = C_Mail.CustomOutboxPath;

            try
            {
                C_Local_Account_Store.CustomStorePath = Path.Combine(tempDir, "accounts.json");
                C_Mail.CustomOutboxPath = Path.Combine(tempDir, "recovery_outbox.log");
                C_Mail.ClearPendingCodes();

                // Account creation and conflict detection in temp store
                C_Query_Account.F_Insert_Account("alice.dev", "Alice@Example.com", "+90 (555) 111-2233", "Pass1234");
                Check(C_Query_Account.F_Select_Find_Account("alice.dev", "other@example.com", string.Empty) == 1,
                    "Duplicate username must be detected.");
                Check(C_Query_Account.F_Select_Find_Account("other.user", "alice@example.com", string.Empty) == 1,
                    "Duplicate email must be detected case-insensitively.");
                Check(C_Query_Account.F_Select_Find_Account("other.user", "other@example.com", "905551112233") == 1,
                    "Duplicate normalized phone must be detected.");
                Check(C_Query_Account.F_Select_Find_Account("fresh.user", "fresh@example.com", "905559998877") == 0,
                    "Distinct username, email, and phone must not conflict.");

                // Empty phones must not collide with one another
                C_Query_Account.F_Insert_Account("empty.one", "empty1@example.com", string.Empty, "Pass1234");
                C_Query_Account.F_Insert_Account("empty.two", "empty2@example.com", "   ", "Pass1234");
                Check(C_Query_Account.F_Select_Find_Account("empty.three", "empty3@example.com", string.Empty) == 0,
                    "Empty phone numbers must not collide.");

                // Lockout after 5 failed login attempts
                for (int attempt = 1; attempt <= 4; attempt++)
                {
                    int status = C_Query_Account.F_Select_Find_Account_Basic("alice.dev", "WrongPass" + attempt);
                    Check(status == 0, "Failed login attempt " + attempt + " must return 0 before lockout.");
                }

                int fifthStatus = C_Query_Account.F_Select_Find_Account_Basic("alice.dev", "WrongPass5");
                Check(fifthStatus == -1, "Fifth failed login attempt must trigger lockout (-1).");
                Check(C_Query_Account.F_Get_Lockout_Remaining("alice.dev") > TimeSpan.Zero,
                    "Lockout remaining duration must be positive after 5 failures.");
                Check(C_Query_Account.F_Select_Find_Account_Basic("alice.dev", "Pass1234") == -1,
                    "Even the correct password must be rejected (-1) while account is locked out.");

                // CSPRNG OTP: wrong code rejection, expired code rejection, valid code password update, replay prevention
                string otp = C_Mail.GenerateRecoveryCode("alice@example.com");
                Check(otp != null && otp.Length == 6, "Generated OTP must be a 6-digit string.");
                Check(File.Exists(C_Mail.CustomOutboxPath), "Recovery code must be written to local outbox when SMTP is unset.");

                string wrongOtp = otp == "000000" ? "000001" : "000000";
                Check(!C_Mail.VerifyRecoveryCode("alice@example.com", wrongOtp),
                    "Wrong OTP code must be rejected.");

                // Simulate OTP expiration via PendingCodes reflection
                FieldInfo pendingField = typeof(C_Mail).GetField("PendingCodes", BindingFlags.Static | BindingFlags.NonPublic);
                Check(pendingField != null, "PendingCodes field must exist on C_Mail.");
                IDictionary pendingDict = (IDictionary)pendingField.GetValue(null);
                object entry = pendingDict["alice@example.com"];
                Check(entry != null, "Pending recovery entry must exist before expiry test.");
                PropertyInfo expiresProp = entry.GetType().GetProperty("ExpiresAtUtc");
                expiresProp.SetValue(entry, DateTime.UtcNow.AddSeconds(-5), null);

                Check(!C_Mail.VerifyRecoveryCode("alice@example.com", otp),
                    "Expired OTP code must be rejected.");

                // Issue a fresh OTP, verify once, block replay, and update password
                string freshOtp = C_Mail.GenerateRecoveryCode("alice@example.com");
                Check(C_Mail.VerifyRecoveryCode("alice@example.com", freshOtp),
                    "Valid CSPRNG OTP must be accepted.");
                Check(!C_Mail.VerifyRecoveryCode("alice@example.com", freshOtp),
                    "Replaying a consumed OTP must be rejected.");

                Check(C_Query_Account.F_Update_Password("alice@example.com", "NewPass987"),
                    "Password update must succeed for existing email.");
                Check(C_Query_Account.F_Select_Find_Account_Basic("alice.dev", "Pass1234") == 0,
                    "Old password must no longer authenticate after password update.");
                Check(C_Query_Account.F_Select_Find_Account_Basic("alice.dev", "NewPass987") == 1,
                    "New password must authenticate and clear prior lockout.");
            }
            finally
            {
                C_Mail.ClearPendingCodes();
                C_Local_Account_Store.CustomStorePath = previousStorePath;
                C_Mail.CustomOutboxPath = previousOutboxPath;
            }
        }

        public static void RunAll()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "cv_sec_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            try
            {
                TestPasswordHasher();
                TestPathGuard(tempDir);
                TestAccountStoreAndOtp(tempDir);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            Console.WriteLine("Security and auth tests passed.");
        }
    }
}
