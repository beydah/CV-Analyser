#region HEADER
// File: app_settings.cs
// Project: CV_Analyser
// Description: Atomic JSON-backed user preferences with in-memory-only session API key storage
#endregion

#region LIBRARIES
using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
#endregion

namespace CV_Analyser.Backend.Core
{
    #region CLASSES
    /// <summary>
    /// Stores persisted user preferences in settings.json using atomic writes, while keeping
    /// any session-scoped Gemini API key strictly in memory.
    /// </summary>
    public sealed class C_App_Settings
    {
        #region CONSTANTS
        public const string DefaultThemeMode = "Light";
        public const string DefaultLanguageCode = "en";
        public const int DefaultCandidateLimitValue = 10;
        public const int DefaultMaxOcrPdfBytesValue = 15 * 1024 * 1024;
        public const string DefaultPreferredModel = "gemini-3.8-flash";
        #endregion

        #region VARIABLES
        private static readonly object SyncRoot = new object();

        /// <summary>
        /// Optional path override for isolated automated tests. Never persisted.
        /// </summary>
        [JsonIgnore]
        public static string CustomSettingsPath { get; set; }

        /// <summary>
        /// Session-only Gemini API key kept strictly in process memory and never written to disk.
        /// </summary>
        [JsonIgnore]
        public static string SessionGeminiApiKey { get; set; }
        #endregion

        #region PROPERTIES
        public bool EnableImagePdfOcrFallback { get; set; }
        public string ThemeMode { get; set; }
        public string LanguageCode { get; set; }
        public int DefaultCandidateLimit { get; set; }
        public int MaxOcrPdfBytes { get; set; }
        public bool HighlightMatrixDifferences { get; set; }
        public string PreferredModel { get; set; }
        #endregion

        #region CONSTRUCTORS
        public C_App_Settings()
        {
            ResetToDefaults();
        }
        #endregion

        #region PUBLIC METHODS
        /// <summary>
        /// Resolves the active settings.json path using CustomSettingsPath, CV_ANALYSER_DATA_DIR, or %LocalAppData%.
        /// </summary>
        public static string GetSettingsPath()
        {
            if (!string.IsNullOrWhiteSpace(CustomSettingsPath))
            {
                return Path.GetFullPath(CustomSettingsPath.Trim());
            }

            string dataDir = Environment.GetEnvironmentVariable("CV_ANALYSER_DATA_DIR");
            if (!string.IsNullOrWhiteSpace(dataDir))
            {
                return Path.Combine(Path.GetFullPath(dataDir.Trim()), "settings.json");
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "CV_Analyser", "settings.json");
        }

        /// <summary>
        /// Loads settings from disk or returns safe defaults when the file is absent or invalid.
        /// </summary>
        public static C_App_Settings Load()
        {
            lock (SyncRoot)
            {
                string path = GetSettingsPath();
                if (!File.Exists(path))
                {
                    return new C_App_Settings();
                }

                try
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        return new C_App_Settings();
                    }

                    C_App_Settings loaded = JsonConvert.DeserializeObject<C_App_Settings>(json);
                    if (loaded == null)
                    {
                        return new C_App_Settings();
                    }

                    loaded.NormalizeValues();
                    return loaded;
                }
                catch (JsonException)
                {
                    return new C_App_Settings();
                }
                catch (IOException)
                {
                    return new C_App_Settings();
                }
            }
        }

        /// <summary>
        /// Persists the current settings instance atomically to settings.json without writing SessionGeminiApiKey.
        /// </summary>
        public void Save()
        {
            Save(this);
        }

        /// <summary>
        /// Persists the supplied settings instance atomically to settings.json without writing SessionGeminiApiKey.
        /// </summary>
        public static void Save(C_App_Settings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            lock (SyncRoot)
            {
                settings.NormalizeValues();

                string path = GetSettingsPath();
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string tempPath = Path.Combine(
                    string.IsNullOrEmpty(directory) ? "." : directory,
                    "settings.json." + Guid.NewGuid().ToString("N") + ".tmp");

                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);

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
        }

        /// <summary>
        /// Resets all persisted settings fields on this instance back to their strict safe defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            EnableImagePdfOcrFallback = false;
            ThemeMode = DefaultThemeMode;
            LanguageCode = DefaultLanguageCode;
            DefaultCandidateLimit = DefaultCandidateLimitValue;
            MaxOcrPdfBytes = DefaultMaxOcrPdfBytesValue;
            HighlightMatrixDifferences = true;
            PreferredModel = DefaultPreferredModel;
        }
        #endregion

        #region HELPERS
        private void NormalizeValues()
        {
            LanguageCode = string.Equals(LanguageCode?.Trim(), "tr", StringComparison.OrdinalIgnoreCase)
                ? "tr"
                : DefaultLanguageCode;

            if (string.IsNullOrWhiteSpace(ThemeMode))
            {
                ThemeMode = DefaultThemeMode;
            }
            else
            {
                string trimmedTheme = ThemeMode.Trim();
                if (string.Equals(trimmedTheme, "Dark", StringComparison.OrdinalIgnoreCase))
                {
                    ThemeMode = "Dark";
                }
                else if (string.Equals(trimmedTheme, "System", StringComparison.OrdinalIgnoreCase))
                {
                    ThemeMode = "System";
                }
                else if (string.Equals(trimmedTheme, "Light", StringComparison.OrdinalIgnoreCase))
                {
                    ThemeMode = "Light";
                }
                else
                {
                    ThemeMode = DefaultThemeMode;
                }
            }

            if (DefaultCandidateLimit <= 0)
            {
                DefaultCandidateLimit = DefaultCandidateLimitValue;
            }

            if (MaxOcrPdfBytes <= 0)
            {
                MaxOcrPdfBytes = DefaultMaxOcrPdfBytesValue;
            }

            if (string.IsNullOrWhiteSpace(PreferredModel))
            {
                PreferredModel = DefaultPreferredModel;
            }
            else
            {
                PreferredModel = PreferredModel.Trim();
            }
        }
        #endregion
    }
    #endregion
}
