#region HEADER
// File: check.cs
// Project: CV_Analyser
// Description: Centralized input validation and sanitization methods
#endregion

#region LIBRARIES
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
#endregion

namespace CV_Analyser.Backend.Core
{
    #region CLASSES
    // Provides reusable validation and sanitization for user inputs
    public static class C_Check
    {
        #region CONSTANTS
        private const string TurkishLetters = "ğüşöçıİĞÜŞÖÇ";
        private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(250);

        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
            RegexTimeout);

        private static readonly Regex UsernameRegex = new Regex(
            @"^[a-zA-Z0-9_." + TurkishLetters + @"]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            RegexTimeout);

        private static readonly Regex DisallowedLettersRegex = new Regex(
            @"[^a-zA-Z" + TurkishLetters + @"]",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            RegexTimeout);

        private static readonly Regex NonDigitRegex = new Regex(
            @"[^0-9]",
            RegexOptions.Compiled | RegexOptions.CultureInvariant,
            RegexTimeout);
        #endregion

        #region FUNCTIONS
        // Validates email format using a timeout-guarded regex
        public static bool F_Is_Valid_Email(string p_email)
        {
            if (string.IsNullOrWhiteSpace(p_email))
            {
                return false;
            }

            string trimmed = p_email.Trim();
            if (trimmed.Length > 254)
            {
                return false;
            }

            try
            {
                return EmailRegex.IsMatch(trimmed);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        // Validates phone number contains at least 10 ASCII digits
        public static bool F_Is_Valid_Phone(string p_phone)
        {
            if (string.IsNullOrWhiteSpace(p_phone))
            {
                return false;
            }

            return NormalizeDigitsOnly(p_phone).Length >= 10;
        }

        // Validates password has minimum 5 chars with at least one letter and one digit
        public static bool F_Is_Valid_Password(string p_password)
        {
            if (string.IsNullOrWhiteSpace(p_password) || p_password.Length < 5)
            {
                return false;
            }

            return p_password.Any(char.IsLetter) && p_password.Any(char.IsDigit);
        }

        // Validates username has minimum 4 chars with alphanumeric, Turkish letters, underscore, or dot
        public static bool F_Is_Valid_Username(string p_username)
        {
            if (string.IsNullOrWhiteSpace(p_username))
            {
                return false;
            }

            string trimmed = p_username.Trim();
            if (trimmed.Length < 4 || trimmed.Length > 128)
            {
                return false;
            }

            try
            {
                return UsernameRegex.IsMatch(trimmed);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        // Strips all characters except ASCII and Turkish letters
        public static string SanitizeLettersOnly(string p_input)
        {
            if (string.IsNullOrEmpty(p_input))
            {
                return string.Empty;
            }

            try
            {
                return DisallowedLettersRegex.Replace(p_input, string.Empty);
            }
            catch (RegexMatchTimeoutException)
            {
                StringBuilder builder = new StringBuilder(p_input.Length);
                for (int i = 0; i < p_input.Length; i++)
                {
                    char c = p_input[i];
                    if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || TurkishLetters.IndexOf(c) >= 0)
                    {
                        builder.Append(c);
                    }
                }
                return builder.ToString();
            }
        }

        // Strips all non-digit characters and returns ASCII digits only
        public static string NormalizeDigitsOnly(string p_input)
        {
            if (string.IsNullOrEmpty(p_input))
            {
                return string.Empty;
            }

            try
            {
                return NonDigitRegex.Replace(p_input, string.Empty);
            }
            catch (RegexMatchTimeoutException)
            {
                StringBuilder builder = new StringBuilder(p_input.Length);
                for (int i = 0; i < p_input.Length; i++)
                {
                    char c = p_input[i];
                    if (c >= '0' && c <= '9')
                    {
                        builder.Append(c);
                    }
                }
                return builder.ToString();
            }
        }
        #endregion
    }
    #endregion
}
