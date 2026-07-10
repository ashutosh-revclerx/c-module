using Valdt;
using System;

namespace Main1;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Assignment Menu ===");
            Console.WriteLine("1. Assignment 1 - Payment Gateway");
            Console.WriteLine("2. Assignment 2 - Generic Classes");
            Console.WriteLine("3. Exit");

            string choice = ReadRequired("Choose an assignment: ");

            switch (choice)
            {
                case "1":
                    Assignment1.Run();
                    break;
                case "2":
                    Assignment2.Run();
                    break;
                case "3":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 3.");
                    break;
            }
        }
    }

    public static string ReadRequired(string message)
    {
        Console.Write(message);
        string? value = Console.ReadLine();
        return value?.Trim() ?? string.Empty;
    }

    public static string ReadValidated(string message, Func<string, bool> validator, string errorMessage)
    {
        while (true)
        {
            string value = ReadRequired(message);
            if (!Validation.isEmpty(value) && validator(value))
            {
                return value;
            }

            Console.WriteLine(errorMessage);
        }
    }

    public static decimal ReadAmount(string message)
    {
        while (true)
        {
            string amountText = ReadRequired(message);
            if (Validation.isNumber(amountText))
            {
                decimal amount = decimal.Parse(amountText);
                if (Validation.minRange(amount, 1) && Validation.maxRange(amount, 1000000))
                {
                    return amount;
                }
            }

            Console.WriteLine("Amount must be a number between 1 and 1000000.");
        }
    }
}
