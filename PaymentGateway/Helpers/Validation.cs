using System;

namespace PaymentGateway.Helpers
{
    class Validation : BaseLogger
    {
        // Read Integer
        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return int.Parse(Console.ReadLine());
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
                    return double.Parse(Console.ReadLine());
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

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }

                LogError("ReadString", "User entered an empty string.");
                Console.WriteLine("Input cannot be empty. Please try again.");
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