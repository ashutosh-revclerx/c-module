using System;

namespace Main1;

class SimpleCalculator
{
    public int Add(int firstNumber, int secondNumber)
    {
        return firstNumber + secondNumber;
    }

    public decimal Add(decimal firstNumber, decimal secondNumber)
    {
        return firstNumber + secondNumber;
    }

    public int Add(int firstNumber, int secondNumber, int thirdNumber)
    {
        return firstNumber + secondNumber + thirdNumber;
    }

    public int Subtract(int firstNumber, int secondNumber)
    {
        return firstNumber - secondNumber;
    }

    public decimal Subtract(decimal firstNumber, decimal secondNumber)
    {
        return firstNumber - secondNumber;
    }

    public int Multiply(int firstNumber, int secondNumber)
    {
        return firstNumber * secondNumber;
    }

    public decimal Multiply(decimal firstNumber, decimal secondNumber)
    {
        return firstNumber * secondNumber;
    }

    public decimal Divide(decimal firstNumber, decimal secondNumber)
    {
        return firstNumber / secondNumber;
    }
}

static class Calculator
{
    private static readonly SimpleCalculator calculator = new();

    public static void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Calculator Assignment ===");
            Console.WriteLine("1. Add two whole numbers");
            Console.WriteLine("2. Add three whole numbers");
            Console.WriteLine("3. Add two decimal numbers");
            Console.WriteLine("4. Subtract whole numbers");
            Console.WriteLine("5. Multiply decimal numbers");
            Console.WriteLine("6. Divide decimal numbers");
            Console.WriteLine("7. Back to Assignment Menu");

            string choice = Program.ReadRequired("Choose an option: ");

            switch (choice)
            {
                case "1":
                    AddTwoIntegers();
                    break;
                case "2":
                    AddThreeIntegers();
                    break;
                case "3":
                    AddTwoDecimals();
                    break;
                case "4":
                    SubtractIntegers();
                    break;
                case "5":
                    MultiplyDecimals();
                    break;
                case "6":
                    DivideDecimals();
                    break;
                case "7":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 7.");
                    break;
            }
        }
    }

    private static void AddTwoIntegers()
    {
        int firstNumber = ReadInteger("Enter first whole number: ");
        int secondNumber = ReadInteger("Enter second whole number: ");
        int result = calculator.Add(firstNumber, secondNumber);
        Console.WriteLine($"Result: {firstNumber} + {secondNumber} = {result}");
    }

    private static void AddThreeIntegers()
    {
        int firstNumber = ReadInteger("Enter first whole number: ");
        int secondNumber = ReadInteger("Enter second whole number: ");
        int thirdNumber = ReadInteger("Enter third whole number: ");
        int result = calculator.Add(firstNumber, secondNumber, thirdNumber);
        Console.WriteLine($"Result: {firstNumber} + {secondNumber} + {thirdNumber} = {result}");
    }

    private static void AddTwoDecimals()
    {
        decimal firstNumber = ReadDecimal("Enter first decimal number: ");
        decimal secondNumber = ReadDecimal("Enter second decimal number: ");
        decimal result = calculator.Add(firstNumber, secondNumber);
        Console.WriteLine($"Result: {firstNumber} + {secondNumber} = {result}");
    }

    private static void SubtractIntegers()
    {
        int firstNumber = ReadInteger("Enter first whole number: ");
        int secondNumber = ReadInteger("Enter second whole number: ");
        int result = calculator.Subtract(firstNumber, secondNumber);
        Console.WriteLine($"Result: {firstNumber} - {secondNumber} = {result}");
    }

    private static void MultiplyDecimals()
    {
        decimal firstNumber = ReadDecimal("Enter first decimal number: ");
        decimal secondNumber = ReadDecimal("Enter second decimal number: ");
        decimal result = calculator.Multiply(firstNumber, secondNumber);
        Console.WriteLine($"Result: {firstNumber} * {secondNumber} = {result}");
    }

    private static void DivideDecimals()
    {
        decimal firstNumber = ReadDecimal("Enter first decimal number: ");
        decimal secondNumber = ReadNonZeroDecimal("Enter second decimal number: ");
        decimal result = calculator.Divide(firstNumber, secondNumber);
        Console.WriteLine($"Result: {firstNumber} / {secondNumber} = {result}");
    }

    private static int ReadInteger(string message)
    {
        while (true)
        {
            string value = Program.ReadRequired(message);
            if (int.TryParse(value, out int number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    private static decimal ReadDecimal(string message)
    {
        while (true)
        {
            string value = Program.ReadRequired(message);
            if (decimal.TryParse(value, out decimal number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }

    private static decimal ReadNonZeroDecimal(string message)
    {
        while (true)
        {
            decimal number = ReadDecimal(message);
            if (number != 0)
            {
                return number;
            }

            Console.WriteLine("Second number cannot be 0 for division.");
        }
    }
}
