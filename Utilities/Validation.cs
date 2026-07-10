namespace PaymentGatewaySystem.Utilities
{
    // Abstract parent for validations selected at runtime.
    public abstract class ValidationRule
    {
        public abstract bool IsValid(string value);
    }

    // Child classes inherit and override the abstract method.
    public class EmailValidationRule : ValidationRule
    {
        public override bool IsValid(string value)
        {
            return Validation.IsEmail(value);
        }
    }

    public class PhoneValidationRule : ValidationRule
    {
        public override bool IsValid(string value)
        {
            return Validation.IsPhone(value);
        }
    }

    // Provides reusable input and data-validation methods.
    public class Validation
    {
        public static int GetInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a whole number.");
                }
            }
        }

        // Overloaded method that also checks a range.
        public static int GetInt(string message, int minimum, int maximum)
        {
            while (true)
            {
                int value = GetInt(message);

                if (MinRange(value, minimum) && MaxRange(value, maximum))
                {
                    return value;
                }

                Console.WriteLine("Enter a value from " + minimum + " to " + maximum + ".");
            }
        }

        public static double GetDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    double value = Convert.ToDouble(Console.ReadLine());

                    if (value <= 0)
                    {
                        throw new Exception();
                    }

                    return value;
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a number greater than zero.");
                }
            }
        }

        public static string GetString(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    string value = Console.ReadLine();

                    if (IsEmpty(value))
                    {
                        throw new Exception();
                    }

                    return value.Trim();
                }
                catch (Exception)
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }
            }
        }

        // Overloading and runtime polymorphism through ValidationRule.
        public static string GetString(string message, ValidationRule rule, string errorMessage)
        {
            while (true)
            {
                string value = GetString(message);

                if (rule.IsValid(value))
                {
                    return value;
                }

                Console.WriteLine(errorMessage);
            }
        }

        public static bool IsString(string value)
        {
            if (IsEmpty(value))
            {
                return false;
            }

            foreach (char character in value)
            {
                if (char.IsLetter(character) == false && character != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsNumber(string value)
        {
            try
            {
                Convert.ToDouble(value);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsEmail(string value)
        {
            if (IsEmpty(value) || value.Contains(" "))
            {
                return false;
            }

            int atPosition = value.IndexOf('@');
            int lastAtPosition = value.LastIndexOf('@');
            int dotPosition = value.LastIndexOf('.');

            return atPosition > 0 && atPosition == lastAtPosition &&
                   dotPosition > atPosition + 1 && dotPosition < value.Length - 1;
        }

        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsDate(string value)
        {
            try
            {
                Convert.ToDateTime(value);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Checks currencies supported by the payment system.
        public static bool IsCurrency(string value)
        {
            if (IsEmpty(value))
            {
                return false;
            }

            switch (value.ToUpper())
            {
                case "INR":
                case "USD":
                case "AUD":
                case "CAD":
                    return true;
                default:
                    return false;
            }
        }

        // A valid phone number contains exactly 10 digits.
        public static bool IsPhone(string value)
        {
            if (IsEmpty(value) || value.Length != 10)
            {
                return false;
            }

            foreach (char character in value)
            {
                if (char.IsDigit(character) == false)
                {
                    return false;
                }
            }

            return true;
        }

        // Overloaded methods demonstrate compile-time polymorphism.
        public static bool MaxRange(int value, int maximum)
        {
            return value <= maximum;
        }

        public static bool MaxRange(double value, double maximum)
        {
            return value <= maximum;
        }

        public static bool MaxRange(string value, int maximumLength)
        {
            return value != null && value.Length <= maximumLength;
        }

        public static bool MinRange(int value, int minimum)
        {
            return value >= minimum;
        }

        public static bool MinRange(double value, double minimum)
        {
            return value >= minimum;
        }

        public static bool MinRange(string value, int minimumLength)
        {
            return value != null && value.Length >= minimumLength;
        }

        // Checks for at least one special character.
        public static bool IsSpecial(string value)
        {
            if (IsEmpty(value))
            {
                return false;
            }

            foreach (char character in value)
            {
                if (char.IsLetterOrDigit(character) == false &&
                    char.IsWhiteSpace(character) == false)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
