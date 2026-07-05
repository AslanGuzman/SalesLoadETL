using System;
using System.Text.RegularExpressions;

namespace ETL.Data.Validation
{
    public static class ValidationHelper
    {
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool TryParsePositiveInt(string value, out int result)
        {
            result = 0;
            if (!int.TryParse(value, out int parsed))
            {
                return false;
            }
            if (parsed <= 0)
            {
                return false;
            }
            result = parsed;
            return true;
        }

        public static bool TryParseNonNegativeInt(string value, out int result)
        {
            result = 0;
            if (!int.TryParse(value, out int parsed))
            {
                return false;
            }
            if (parsed < 0)
            {
                return false;
            }
            result = parsed;
            return true;
        }

        public static bool TryParsePositiveDecimal(string value, out decimal result)
        {
            result = 0m;
            if (!decimal.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal parsed))
            {
                return false;
            }
            if (parsed < 0)
            {
                return false;
            }
            result = parsed;
            return true;
        }

        public static bool TryParseDate(string value, out DateTime result)
        {
            return DateTime.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out result);
        }

        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            return EmailPattern.IsMatch(value.Trim());
        }

        public static string NormalizePhone(string rawPhone)
        {
            if (string.IsNullOrWhiteSpace(rawPhone))
            {
                return null;
            }

            string extension = null;
            int extensionIndex = rawPhone.IndexOf('x');
            string mainPart = rawPhone;

            if (extensionIndex >= 0)
            {
                mainPart = rawPhone.Substring(0, extensionIndex);
                extension = rawPhone.Substring(extensionIndex + 1);
                extension = Regex.Replace(extension, @"\D", "");
            }

            string digitsOnly = Regex.Replace(mainPart, @"\D", "");

            if (digitsOnly.Length == 11 && digitsOnly.StartsWith("1"))
            {
                digitsOnly = digitsOnly.Substring(1);
            }

            if (digitsOnly.Length != 10)
            {
                return null;
            }

            string areaCode = digitsOnly.Substring(0, 3);
            string prefix = digitsOnly.Substring(3, 3);
            string line = digitsOnly.Substring(6, 4);

            string normalized = "(" + areaCode + ") " + prefix + "-" + line;

            if (!string.IsNullOrEmpty(extension))
            {
                normalized = normalized + " ext. " + extension;
            }

            return normalized;
        }

        public static string NormalizeText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            return value.Trim();
        }
    }
}
