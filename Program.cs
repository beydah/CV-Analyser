#region HEADER
// File: Program.cs
// Project: CV_Analyser
// Description: Application entry point with DPI awareness, persisted theme bootstrap, and optional --login flag
#endregion

#region LIBRARIES
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CV_Analyser.Backend.Core;
using CV_Analyser.Frontend.Atoms;
#endregion

namespace CV_Analyser
{
    #region CLASSES
    // Application entry point class
    internal static class C_Program
    {
        #region INTEROP
        [DllImport("user32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);
        #endregion

        #region FUNCTIONS
        // Main entry point for the application
        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                SetProcessDpiAwarenessContext((IntPtr)(-4));
            }
            catch
            {
                // Ignore on older Windows builds that do not expose SetProcessDpiAwarenessContext
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            C_App_Settings settings = C_App_Settings.Load();
            C_Theme.SetThemeMode(settings.ThemeMode);

            bool startWithLogin = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--login", StringComparison.OrdinalIgnoreCase))
                    {
                        startWithLogin = true;
                        break;
                    }
                }
            }

            Form entryForm = startWithLogin
                ? (Form)new Frontend.Pages.C_Entry()
                : (Form)new Frontend.Pages.C_Analyser();

            Application.Run(entryForm);
        }
        #endregion
    }
    #endregion
}
