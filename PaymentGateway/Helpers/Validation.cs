using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace PaymentGateway.Helpers
{
    // Inheritance: ValidationRules inherits from BaseLogger
    // Abstraction: ValidationRules is an abstract class
    public abstract class ValidationRules : BaseLogger
    {
        // Abstract method to be implemented by derived classes
        public abstract bool IsValid(string input);

        // Overloading: Check if string is a number (Integer)
        public static bool IsNumber(string input)
        {
            return int.TryParse(input, out _);
        }

        // Overloading: Check if string is a number (Double/Floating point)
        public static bool IsNumber(string input, bool checkDouble)
        {
            return double.TryParse(input, out _);
        }

        public static bool IsString(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, @"^[a-zA-Z\s]+$");
        }

        public static bool IsEmail(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        public static bool IsDate(string input)
        {
            return DateTime.TryParse(input, out _);
        }

        public static bool IsCurrency(string input)
        {
            return double.TryParse(input, NumberStyles.Currency, CultureInfo.CurrentCulture, out _);
        }

        public static bool IsPhone(string input)
        {
            return Regex.IsMatch(input, @"^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$");
        }

        public static bool IsSpecial(string input)
        {
            return Regex.IsMatch(input, @"[^a-zA-Z0-9\s]");
        }

        // Overloading: Max Range checks
        public static bool MaxRange(int value, int max) => value <= max;
        public static bool MaxRange(double value, double max) => value <= max;

        // Overloading: Min Range checks
        public static bool MinRange(int value, int min) => value >= min;
        public static bool MinRange(double value, double min) => value >= min;
    }

    // Inheritance: Validation inherits from ValidationRules
    class Validation : ValidationRules
    {
        // Implementing the abstract method from ValidationRules
        public override bool IsValid(string input)
        {
            return !IsEmpty(input);
        }

        // Read Integer
        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    string input = Console.ReadLine();
                    if (IsNumber(input))
                    {
                        return int.Parse(input);
                    }
                    throw new Exception("Input was not a valid integer.");
                }
                catch (Exception ex)
                {
                    LogError("ReadInt", ex.Message);
                    Console.WriteLine("Invalid input! Please enter a valid integer.");
                }
            }
        }

        // Read Double
        public static double ReadDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    string input = Console.ReadLine();
                    if (IsNumber(input, true))
                    {
                        return double.Parse(input);
                    }
                    throw new Exception("Input was not a valid double.");
                }
                catch (Exception ex)
                {
                    LogError("ReadDouble", ex.Message);
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }
            }
        }

        // Read String
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string value = Console.ReadLine();

                if (IsString(value))
                {
                    return value;
                }

                LogError("ReadString", "User entered an invalid string.");
                Console.WriteLine("Invalid input! Please enter only letters and try again.");
            }
        }

        public static string ReadEmail(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();
                if (IsEmail(value)) return value;

                LogError("ReadEmail", "Invalid email format.");
                Console.WriteLine("Invalid email! Please enter a valid email address.");
            }
        }

        public static string ReadPhone(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();
                if (IsPhone(value)) return value;

                LogError("ReadPhone", "Invalid phone format.");
                Console.WriteLine("Invalid phone number! Please enter a valid number.");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();
                if (DateTime.TryParse(value, out DateTime result)) return result;

                LogError("ReadDate", "Invalid date format.");
                Console.WriteLine("Invalid date! Please enter a valid date (yyyy-MM-dd).");
            }
        }

        public static double ReadCurrency(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();
                if (IsCurrency(value))
                {
                    return double.Parse(value, NumberStyles.Currency);
                }

                LogError("ReadCurrency", "Invalid currency format.");
                Console.WriteLine("Invalid amount! Please enter a valid currency amount.");
            }
        }

        // Pause Screen
        public static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
