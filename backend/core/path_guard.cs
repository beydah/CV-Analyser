#region HEADER
// File: path_guard.cs
// Project: CV_Analyser
// Description: Path traversal, PDF magic-header, and HTTPS URL validation guards
#endregion

#region LIBRARIES
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
#endregion

namespace CV_Analyser.Backend.Core
{
    #region CLASSES
    // Provides security guards for directory paths, PDF files, and external URLs
    public static class C_Path_Guard
    {
        #region CONSTANTS
        private static readonly byte[] PdfMagicHeader = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }; // %PDF-

        private static readonly HashSet<string> ReservedDeviceNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };
        #endregion

        #region FUNCTIONS
        // Checks whether a folder name is a single safe relative segment without traversal or invalid characters
        public static bool IsSafeSubfolderName(string p_name)
        {
            if (string.IsNullOrWhiteSpace(p_name))
            {
                return false;
            }

            if (p_name == "." || p_name == ".." || p_name.Contains(".."))
            {
                return false;
            }

            if (p_name.EndsWith(".", StringComparison.Ordinal) || p_name.EndsWith(" ", StringComparison.Ordinal))
            {
                return false;
            }

            if (Path.IsPathRooted(p_name))
            {
                return false;
            }

            if (p_name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return false;
            }

            if (p_name.IndexOf('/') >= 0 || p_name.IndexOf('\\') >= 0 || p_name.IndexOf(':') >= 0)
            {
                return false;
            }

            string baseSegment = Path.GetFileNameWithoutExtension(p_name);
            if (!string.IsNullOrEmpty(baseSegment) && ReservedDeviceNames.Contains(baseSegment))
            {
                return false;
            }

            return true;
        }

        // Resolves a safe subfolder inside baseDir and enforces Path.GetFullPath containment
        public static string ResolveSafeDirectory(string p_base_dir, string p_sub_folder)
        {
            if (string.IsNullOrWhiteSpace(p_base_dir))
            {
                throw new ArgumentException("Base directory cannot be empty.", "p_base_dir");
            }

            if (!IsSafeSubfolderName(p_sub_folder))
            {
                throw new ArgumentException("Subfolder name is invalid or unsafe.", "p_sub_folder");
            }

            string baseFull = Path.GetFullPath(p_base_dir);
            string basePrefix = baseFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string candidateFull = Path.GetFullPath(Path.Combine(baseFull, p_sub_folder));

            if (!candidateFull.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Resolved directory escapes the allowed base directory.");
            }

            return candidateFull;
        }

        // Resolves a PDF file inside baseDir, enforcing Path.GetFullPath containment, .pdf extension, and %PDF- magic header
        public static string ResolveSafePdfFile(string p_base_dir, string p_file_name)
        {
            if (string.IsNullOrWhiteSpace(p_base_dir))
            {
                throw new ArgumentException("Base directory cannot be empty.", "p_base_dir");
            }

            if (string.IsNullOrWhiteSpace(p_file_name))
            {
                throw new ArgumentException("File name cannot be empty.", "p_file_name");
            }

            if (Path.IsPathRooted(p_file_name))
            {
                throw new UnauthorizedAccessException("Rooted file paths are not allowed.");
            }

            if (p_file_name.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                throw new ArgumentException("File name contains invalid path characters.", "p_file_name");
            }

            string baseFull = Path.GetFullPath(p_base_dir);
            string basePrefix = baseFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string candidateFull = Path.GetFullPath(Path.Combine(baseFull, p_file_name));

            if (!candidateFull.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Resolved file path escapes the allowed base directory.");
            }

            if (!string.Equals(Path.GetExtension(candidateFull), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("File must have a .pdf extension.", "p_file_name");
            }

            string fileTitle = Path.GetFileNameWithoutExtension(candidateFull);
            if (!string.IsNullOrEmpty(fileTitle) && ReservedDeviceNames.Contains(fileTitle))
            {
                throw new ArgumentException("Reserved device names are not allowed.", "p_file_name");
            }

            if (!File.Exists(candidateFull))
            {
                throw new FileNotFoundException("PDF file does not exist.", candidateFull);
            }

            byte[] header = new byte[PdfMagicHeader.Length];
            int totalRead = 0;
            using (FileStream stream = new FileStream(candidateFull, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                while (totalRead < header.Length)
                {
                    int read = stream.Read(header, totalRead, header.Length - totalRead);
                    if (read == 0)
                    {
                        break;
                    }
                    totalRead += read;
                }
            }

            if (totalRead < PdfMagicHeader.Length)
            {
                throw new InvalidDataException("File is too short to be a valid PDF.");
            }

            for (int i = 0; i < PdfMagicHeader.Length; i++)
            {
                if (header[i] != PdfMagicHeader[i])
                {
                    throw new InvalidDataException("File does not start with a valid %PDF- magic header.");
                }
            }

            return candidateFull;
        }

        // Validates that the supplied URL is a well-formed absolute https:// URL
        public static string ValidateHttpsUrl(string p_url)
        {
            if (string.IsNullOrWhiteSpace(p_url))
            {
                throw new ArgumentException("URL cannot be empty.", "p_url");
            }

            string trimmed = p_url.Trim();
            if (trimmed.Any(char.IsControl))
            {
                throw new ArgumentException("URL contains invalid control characters.", "p_url");
            }

            Uri uri;
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out uri)
                || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                || uri.IsFile
                || uri.IsUnc
                || string.IsNullOrEmpty(uri.Host))
            {
                throw new ArgumentException("Only valid https:// URLs are allowed.", "p_url");
            }

            return uri.AbsoluteUri;
        }
        #endregion
    }
    #endregion
}
