using System.Globalization;
using System.Net.Mail;

namespace FestivalSystem.DataAccess.Helpers
{
    // Utility methods for parsing and validating string inputs
    public static class TextHelper
    {
        // Parses a dot-separated decimal string into a decimal value
        public static decimal ParseDecimal(string text)
        {
            bool ok = decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                                       CultureInfo.InvariantCulture, out decimal value);
            if (!ok)
            {
                throw new ArgumentException("Please enter a valid number using a dot, for example 150.50");
            }
            return value;
        }

        // Parses a string into a whole integer
        public static int ParseInt(string text)
        {
            bool ok = int.TryParse(text, NumberStyles.Integer,
                                   CultureInfo.InvariantCulture, out int value);
            if (!ok)
            {
                throw new ArgumentException("Please enter a valid whole number, for example 35");
            }
            return value;
        }

        // Splits comma-separated text into a distinct list, ignoring empty entries and case duplicates
        public static List<string> ParseList(string text)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return result;
            }

            string[] parts = text.Split(',');
            foreach (string part in parts)
            {
                string item = part.Trim();
                if (item == "")
                {
                    continue;
                }

                bool alreadyExists = false;
                foreach (string existing in result)
                {
                    if (string.Equals(existing, item, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                    }
                }
                if (!alreadyExists)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        // Validates email format and length constraints
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 100)
            {
                return false;
            }
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}