Console.WriteLine("=== Simple Calculator ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    Console.WriteLine("5. Modulus");
    Console.WriteLine("6. Exponentiation");
    Console.WriteLine("7. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    if (choice == "7")
    {
        Console.WriteLine("Calculator closed.");
        break;
    }

    double firstNumber = ReadNumber("Enter first number: ");
    double secondNumber = ReadNumber("Enter second number: ");

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Result: {firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
            break;

        case "2":
            Console.WriteLine($"Result: {firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
            break;

        case "3":
            Console.WriteLine($"Result: {firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
            break;

        case "4":
            if (secondNumber == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            else
            {
                Console.WriteLine($"Result: {firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
            }
            break;

        case "5":
            if (secondNumber == 0)
            {
                Console.WriteLine("Error: Cannot find modulus by zero.");
            }
            else
            {
                Console.WriteLine($"Result: {firstNumber} % {secondNumber} = {firstNumber % secondNumber}");
            }
            break;

        case "6":
            Console.WriteLine($"Result: {firstNumber} ^ {secondNumber} = {Math.Pow(firstNumber, secondNumber)}");
            break;

        default:
            Console.WriteLine("Invalid option. Please choose from 1 to 7.");
            break;
    }
}

static double ReadNumber(string message)
{
    while (true)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? string.Empty;

        if (double.TryParse(input, out double number))
        {
            return number;
        }

        Console.WriteLine("Invalid number. Please enter a valid number.");
    }
}
