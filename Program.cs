#region HEADER
// File: Program.cs
// Project: CV_Analyser
// Description: Application entry point with DPI awareness and persisted theme bootstrap
#endregion

#region LIBRARIES
using System;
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
        #region FUNCTIONS
        // Main entry point for the application
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            C_App_Settings settings = C_App_Settings.Load();
            C_Theme.SetThemeMode(settings.ThemeMode);

            Application.Run(new Frontend.Pages.C_Analyser());
        }
        #endregion
    }
    #endregion
}
