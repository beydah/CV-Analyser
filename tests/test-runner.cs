using System;
using System.Windows.Forms;

namespace CV_Analyser.Tests
{
    public static class TestRunner
    {
        private static string ResolveScreenshotsDir(string[] args)
        {
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i] ?? string.Empty;
                    if (arg.StartsWith("--screenshots-dir=", StringComparison.OrdinalIgnoreCase))
                    {
                        return arg.Substring("--screenshots-dir=".Length).Trim();
                    }
                    if (string.Equals(arg, "--screenshots-dir", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        return (args[i + 1] ?? string.Empty).Trim();
                    }
                }
            }

            string envDir = Environment.GetEnvironmentVariable("CV_ANALYSER_SCREENSHOT_DIR");
            return string.IsNullOrWhiteSpace(envDir) ? null : envDir.Trim();
        }

        [STAThread]
        public static int Main(string[] args)
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string[] safeArgs = args ?? new string[0];
            string screenshotsDir = ResolveScreenshotsDir(safeArgs);
            int passed = 0;
            const int total = 5;

            try
            {
                Console.WriteLine("=== [1/5] Running ResumeMatchingTest ===");
                ResumeMatchingTest.Run(screenshotsDir);
                passed++;

                Console.WriteLine("=== [2/5] Running PathSafetyTests ===");
                PathSafetyTests.RunAll();
                passed++;

                Console.WriteLine("=== [3/5] Running AgenticRecruiterTests ===");
                AgenticRecruiterTests.RunAll();
                passed++;

                Console.WriteLine("=== [4/5] Running MatrixOcrScorecardTests ===");
                MatrixOcrScorecardTests.RunAll();
                passed++;

                Console.WriteLine("=== [5/5] Running UiUxAccessibilityTests ===");
                UiUxAccessibilityTests.RunAll(screenshotsDir);
                passed++;

                Console.WriteLine();
                Console.WriteLine(string.Format("Test Summary: {0}/{1} suites passed.", passed, total));
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine(string.Format("Test Summary: {0}/{1} suites passed before failure.", passed, total));
                Console.Error.WriteLine("Failure: " + ex);
                return 1;
            }
        }
    }
}
