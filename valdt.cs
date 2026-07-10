using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Valdt
{
    public class Validation
    {
        private static readonly string[] AllowedCurrencies = { "USD", "INR", "EUR", "GBP", "JPY" };

        public static bool isNumber(string value)
        {
            return !isEmpty(value) && decimal.TryParse(value, out _);
        }

        public static bool isString(string value)
        {
            return !isEmpty(value) && value.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        public static bool isEmail(string value)
        {
            if (isEmpty(value))
            {
                return false;
            }

            return Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool isEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool isDate(string value)
        {
            return DateTime.TryParseExact(
                value,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _);
        }

        public static bool isCurrency(string value)
        {
            return !isEmpty(value) && AllowedCurrencies.Contains(value.Trim().ToUpper());
        }

        public static bool isPhone(string value)
        {
            return !isEmpty(value) && Regex.IsMatch(value, @"^[6-9]\d{9}$");
        }

        public static bool maxRange(string value, int maxLength)
        {
            return value.Length <= maxLength;
        }

        public static bool maxRange(decimal value, decimal maxValue)
        {
            return value <= maxValue;
        }

        public static bool minRange(string value, int minLength)
        {
            return value.Length >= minLength;
        }

        public static bool minRange(decimal value, decimal minValue)
        {
            return value >= minValue;
        }

        public static bool isSpecial(string value)
        {
            return !isEmpty(value) && value.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
        }

        public static string[] GetAllowedCurrencies()
        {
            return AllowedCurrencies;
        }
    }
}
