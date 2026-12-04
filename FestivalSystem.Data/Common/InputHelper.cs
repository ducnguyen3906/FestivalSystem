using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Mail;

namespace FestivalSystem.Data.Common
{
    /// <summary>
    /// Small helper methods shared by the Console app and the Windows Forms app.
    /// They turn text typed by the user into numbers / lists and throw
    /// an ArgumentException with a friendly message when the text is wrong.
    /// </summary>
    public static class InputHelper
    {
        // Converts text like "150.50" to a decimal number
        public static decimal ParseDecimal(string text)
        {
            // AllowDecimalPoint only: "1,5" or "1,000" are rejected on purpose
            bool ok = decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                                       CultureInfo.InvariantCulture, out decimal value);
            // Check this condition; the block below runs only when it is true.
            if (!ok)
            {
                // Reject the wrong value by throwing an error with a friendly message.
                throw new ArgumentException("Please enter a valid number using a dot, for example 150.50");
            }
            // Send the result back to the code that called this method.
            return value;
        }

        // Converts text like "35" to a whole number
        public static int ParseInt(string text)
        {
            bool ok = int.TryParse(text, NumberStyles.Integer,
                                   CultureInfo.InvariantCulture, out int value);
            // Check this condition; the block below runs only when it is true.
            if (!ok)
            {
                // Reject the wrong value by throwing an error with a friendly message.
                throw new ArgumentException("Please enter a valid whole number, for example 35");
            }
            // Send the result back to the code that called this method.
            return value;
        }

        // Converts "Rock, Pop" into a list: ["Rock", "Pop"]
        // Empty items and duplicates (ignoring upper/lower case) are removed.
        public static List<string> ParseList(string text)
        {
            // Create a new object and keep it in a variable.
            List<string> result = new List<string>();
            // Check this condition; the block below runs only when it is true.
            if (string.IsNullOrWhiteSpace(text))
            {
                // Send the result back to the code that called this method.
                return result;
            }

            string[] parts = text.Split(',');
            // Repeat the block below once for every item in the list.
            foreach (string part in parts)
            {
                // Declare a variable (and give it a first value).
                string item = part.Trim();
                // Check this condition; the block below runs only when it is true.
                if (item == "")
                {
                    // Skip to the next item of the loop.
                    continue; // skip empty pieces such as "Rock,,Pop"
                }

                // Declare a variable (and give it a first value).
                bool alreadyExists = false;
                // Repeat the block below once for every item in the list.
                foreach (string existing in result)
                {
                    // Check this condition; the block below runs only when it is true.
                    if (string.Equals(existing, item, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                    }
                }
                // Check this condition; the block below runs only when it is true.
                if (!alreadyExists)
                {
                    result.Add(item);
                }
            }
            // Send the result back to the code that called this method.
            return result;
        }

        // Checks that an email looks like name@domain.com
        public static bool IsValidEmail(string email)
        {
            // Check this condition; the block below runs only when it is true.
            if (string.IsNullOrWhiteSpace(email) || email.Length > 100)
            {
                // Send the result back to the code that called this method.
                return false;
            }
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Create a new object and keep it in a variable.
                MailAddress address = new MailAddress(email);
                // Send the result back to the code that called this method.
                return address.Address == email; // rejects things like "John <a@b.com>"
            }
            // Handle the error so the program does not crash.
            catch (FormatException)
            {
                // Send the result back to the code that called this method.
                return false;
            }
        }

        // Many "Check..." methods return "" when OK or an error text.
        // This method turns a non-empty error text into an exception.
        public static void ThrowIfError(string error)
        {
            // Check this condition; the block below runs only when it is true.
            if (!string.IsNullOrEmpty(error))
            {
                // Reject the wrong value by throwing an error with a friendly message.
                throw new ArgumentException(error);
            }
        }
    }
}
