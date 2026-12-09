using System;
using System.IO;
using CV_Analyser.Backend.Core;

namespace CV_Analyser.Tests
{
    public static class PathSafetyTests
    {
        private static void Check(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception("PathSafetyTests failed: " + message);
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
                throw new Exception("PathSafetyTests failed (" + message + "): expected "
                    + typeof(TException).Name + " but got " + ex.GetType().Name + ": " + ex.Message);
            }
            throw new Exception("PathSafetyTests failed (" + message + "): expected "
                + typeof(TException).Name + " but no exception was thrown.");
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

        public static void RunAll()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "cv_sec_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            try
            {
                TestPathGuard(tempDir);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            Console.WriteLine("Path safety tests passed.");
        }
    }
}
