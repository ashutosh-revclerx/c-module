using Valdt;
using System;

namespace Main1;

class GenericContainer<T>
{
    private T value;

    public GenericContainer(T value)
    {
        this.value = value;
    }

    public void SetValue(T value)
    {
        this.value = value;
    }

    public T GetValue()
    {
        return value;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"Value: {value}");
        Console.WriteLine($"Data Type: {typeof(T).Name}");
    }
}

class GenericPair<TFirst, TSecond>
{
    public TFirst First { get; set; }
    public TSecond Second { get; set; }

    public GenericPair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public void ShowPair()
    {
        Console.WriteLine($"First: {First} ({typeof(TFirst).Name})");
        Console.WriteLine($"Second: {Second} ({typeof(TSecond).Name})");
    }
}

static class Assignment2
{
    public static void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Assignment 2: Generic Classes ===");
            Console.WriteLine("1. GenericContainer<int>");
            Console.WriteLine("2. GenericContainer<string>");
            Console.WriteLine("3. GenericPair<string, decimal>");
            Console.WriteLine("4. Back to Assignment Menu");

            string choice = Program.ReadRequired("Choose an option: ");

            switch (choice)
            {
                case "1":
                    ShowIntegerContainer();
                    break;
                case "2":
                    ShowStringContainer();
                    break;
                case "3":
                    ShowGenericPair();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 4.");
                    break;
            }
        }
    }

    private static void ShowIntegerContainer()
    {
        while (true)
        {
            string numberText = Program.ReadRequired("Enter an integer value: ");
            if (int.TryParse(numberText, out int number))
            {
                GenericContainer<int> numberContainer = new GenericContainer<int>(number);
                numberContainer.ShowDetails();
                return;
            }

            Console.WriteLine("Please enter a valid integer.");
        }
    }

    private static void ShowStringContainer()
    {
        string text = Program.ReadValidated("Enter text: ", value => !Validation.isEmpty(value), "Text cannot be empty.");
        GenericContainer<string> textContainer = new GenericContainer<string>(text);
        textContainer.ShowDetails();
    }

    private static void ShowGenericPair()
    {
        string itemName = Program.ReadValidated("Enter item name: ", value => !Validation.isEmpty(value), "Item name cannot be empty.");
        decimal price = Program.ReadAmount("Enter item price: ");
        GenericPair<string, decimal> itemPair = new GenericPair<string, decimal>(itemName, price);
        itemPair.ShowPair();
    }
}
