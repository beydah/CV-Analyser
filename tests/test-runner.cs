using System;

namespace CV_Analyser.Tests
{
    public static class TestRunner
    {
        [STAThread]
        public static int Main(string[] args)
        {
            string[] safeArgs = args ?? new string[0];
            int passed = 0;
            const int total = 3;

            try
            {
                Console.WriteLine("=== [1/3] Running ResumeMatchingTest ===");
                ResumeMatchingTest.Main(safeArgs);
                passed++;

                Console.WriteLine("=== [2/3] Running SecurityAuthTests ===");
                SecurityAuthTests.RunAll();
                passed++;

                Console.WriteLine("=== [3/3] Running AgenticRecruiterTests ===");
                AgenticRecruiterTests.RunAll();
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
