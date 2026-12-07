#region HEADER
// File: query_resume.cs
// Project: CV_Analyser
// Description: JSON-based data operations for resume records
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
#endregion

namespace CV_Analyser.Backend.Resume
{
    #region CLASSES
    // Data model for a resume record
    public class C_Resume_Model
    {
        #region VARIABLES
        public string Name { get; set; }
        public int Score { get; set; }
        public string Keywords { get; set; }
        #endregion
    }

    // Handles CRUD operations for resume data stored in JSON
    internal class C_Query_Resume
    {
        #region VARIABLES
        private static readonly object Sync_Root = new object();
        #endregion

        #region UTILITIES
        // Resolves resumes.json path: uses CWD when inside Temp (for tests), else CV_ANALYSER_DATA_DIR or %LocalAppData%\CV_Analyser
        private static string F_Get_Resume_Db_Path()
        {
            string cwd = Path.GetFullPath(Environment.CurrentDirectory);
            string tempRoot = Path.GetFullPath(Path.GetTempPath())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string cwdWithSep = cwd.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (cwdWithSep.StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(cwd, "resumes.json");
            }

            string dataDir = Environment.GetEnvironmentVariable("CV_ANALYSER_DATA_DIR");
            if (string.IsNullOrWhiteSpace(dataDir))
            {
                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                dataDir = Path.Combine(localAppData, "CV_Analyser");
            }
            else
            {
                dataDir = Path.GetFullPath(dataDir.Trim());
            }

            return Path.Combine(dataDir, "resumes.json");
        }

        // Loads all resumes from the JSON file
        private static List<C_Resume_Model> F_Load_Resumes()
        {
            lock (Sync_Root)
            {
                string dbPath = F_Get_Resume_Db_Path();
                if (!File.Exists(dbPath)) return new List<C_Resume_Model>();
                var json = File.ReadAllText(dbPath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return new List<C_Resume_Model>();
                return JsonConvert.DeserializeObject<List<C_Resume_Model>>(json) ?? new List<C_Resume_Model>();
            }
        }

        // Persists all resumes to the JSON file atomically
        private static void F_Save_Resumes(List<C_Resume_Model> p_resumes)
        {
            lock (Sync_Root)
            {
                string dbPath = F_Get_Resume_Db_Path();
                string directory = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string tempPath = Path.Combine(
                    string.IsNullOrEmpty(directory) ? "." : directory,
                    "resumes.json." + Guid.NewGuid().ToString("N") + ".tmp");

                var json = JsonConvert.SerializeObject(p_resumes ?? new List<C_Resume_Model>(), Formatting.Indented);

                try
                {
                    using (FileStream stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
                    {
                        writer.Write(json);
                        writer.Flush();
                        stream.Flush(true);
                    }

                    if (File.Exists(dbPath))
                    {
                        File.Replace(tempPath, dbPath, null, true);
                    }
                    else
                    {
                        File.Move(tempPath, dbPath);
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
        #endregion

        #region FUNCTIONS
        // Selects top resumes ordered by score descending
        public static DataTable F_Select_Resumes(int p_limit)
        {
            int limit = Math.Max(0, p_limit);
            var resumes = F_Load_Resumes().OrderByDescending(r => r.Score).Take(limit).ToList();
            var table = new DataTable();
            table.Columns.Add("Que", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Score", typeof(int));
            table.Columns.Add("Keywords", typeof(string));
            for (int i = 0; i < resumes.Count; i++)
            {
                table.Rows.Add(i + 1, resumes[i].Name, resumes[i].Score, resumes[i].Keywords);
            }
            return table;
        }

        // Returns keywords for a specific resume by name
        public static string F_Select_Keywords(string p_name)
        {
            var resume = F_Load_Resumes().FirstOrDefault(r => r.Name == p_name);
            return resume == null ? string.Empty : resume.Keywords ?? string.Empty;
        }

        // Returns total count of stored resumes
        public static int F_Select_Resume_Count()
        {
            return F_Load_Resumes().Count;
        }

        // Persists the result of a complete analysis pass.
        public static void F_Replace_Resumes(List<C_Resume_Model> resumes)
        {
            F_Save_Resumes(resumes);
        }

        // Deletes all resume records
        public static void F_Delete_Resumes()
        {
            F_Save_Resumes(new List<C_Resume_Model>());
        }
        #endregion
    }
    #endregion
}
