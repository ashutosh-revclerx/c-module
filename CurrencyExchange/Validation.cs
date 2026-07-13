using System;

namespace Validation
{
    // ======================================================
    //  Reusable validation helpers.
    //  Intended to be copied into every future .NET program
    //  under the "Validation" namespace so all programs share
    //  the same validation rules and error messages.
    // ======================================================
    public static class Validator
    {
        public static void EnsureNotNullOrEmpty(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(fieldName + " cannot be empty.");
            }
        }

        public static void EnsurePositive(double value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ArgumentException(fieldName + " must be greater than zero.");
            }
        }

        public static void EnsureNonNegative(double value, string fieldName)
        {
            if (value < 0)
            {
                throw new ArgumentException(fieldName + " cannot be negative.");
            }
        }

        public static void EnsureInRange(int value, int min, int max, string fieldName)
        {
            if (value < min || value > max)
            {
                throw new ArgumentException(fieldName + " must be between " + min + " and " + max + ".");
            }
        }

        public static void EnsureCurrencyCode(string code)
        {
            EnsureNotNullOrEmpty(code, "Currency code");

            if (code.Length != 3)
            {
                throw new ArgumentException("Currency code must be exactly 3 letters (e.g. USD, INR).");
            }

            foreach (char c in code)
            {
                if (!char.IsLetter(c))
                {
                    throw new ArgumentException("Currency code must contain letters only.");
                }
            }
        }

        // ── Retry-until-valid prompts (capped) ────────────────
        // Re-ask on bad input, but give up after MaxRetryAttempts
        // instead of looping forever — success is reported via
        // the out parameter so the caller can bail out cleanly.

        public const int MaxRetryAttempts = 10;

        public static string GetNonEmptyString(string prompt, string fieldName, out bool success)
        {
            for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                Console.Write(prompt);
                string value = Console.ReadLine();

                try
                {
                    EnsureNotNullOrEmpty(value, fieldName);
                    success = true;
                    return value.Trim();
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please try again. (" + attempt + "/" + MaxRetryAttempts + ")");
                }
            }

            success = false;
            return null;
        }

        public static string GetCurrencyCode(string prompt, out bool success)
        {
            for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                Console.Write(prompt);
                string value = Console.ReadLine();

                try
                {
                    string trimmed = value == null ? value : value.Trim().ToUpper();
                    EnsureCurrencyCode(trimmed);
                    success = true;
                    return trimmed;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please try again. (" + attempt + "/" + MaxRetryAttempts + ")");
                }
            }

            success = false;
            return null;
        }

        public static double GetPositiveDouble(string prompt, string fieldName, out bool success)
        {
            for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                try
                {
                    double value = Convert.ToDouble(input);
                    EnsurePositive(value, fieldName);
                    success = true;
                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine(fieldName + " must be numeric. Please try again. (" + attempt + "/" + MaxRetryAttempts + ")");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message + " Please try again. (" + attempt + "/" + MaxRetryAttempts + ")");
                }
            }

            success = false;
            return 0;
        }
    }
}
