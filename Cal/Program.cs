using System;

namespace Cal
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables & Data Types
            bool keepRunning = true; // Value type (boolean)
            string welcomeMessage = "Welcome to the .NET Console Calculator!"; // Reference type (string)

            Console.WriteLine(welcomeMessage);

            // Loops
            while (keepRunning)
            {
                Console.WriteLine("\nAvailable Operations:");
                Console.WriteLine("1. Addition (+)");
                Console.WriteLine("2. Subtraction (-)");
                Console.WriteLine("3. Multiplication (*)");
                Console.WriteLine("4. Division (/)");
                Console.WriteLine("5. Modulo (%)");
                Console.WriteLine("6. Exit");
                Console.Write("\nSelect an operation (1-6): ");
                
                string choice = Console.ReadLine();

                // Conditional Statements
                if (choice == "6")
                {
                    keepRunning = false;
                    Console.WriteLine("Exiting calculator. Goodbye!");
                    continue;
                }

                // Logical operators (&&, !=)
                if (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5")
                {
                    Console.WriteLine("Invalid selection. Please try again.");
                    continue;
                }

                // Variable declaration (Value types)
                double num1 = GetNumberFromUser("Enter the first number: ");
                double num2 = GetNumberFromUser("Enter the second number: ");
                double result = 0;
                bool success = true;

                // Conditional Statements & Arithmetic Operations
                if (choice == "1")
                {
                    result = Add(num1, num2);
                }
                else if (choice == "2")
                {
                    result = Subtract(num1, num2);
                }
                else if (choice == "3")
                {
                    result = Multiply(num1, num2);
                }
                else if (choice == "4")
                {
                    if (num2 == 0) // Comparison operator (==)
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        success = false;
                    }
                    else
                    {
                        result = Divide(num1, num2);
                    }
                }
                else if (choice == "5")
                {
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Modulo by zero is not allowed.");
                        success = false;
                    }
                    else
                    {
                        result = Modulo(num1, num2);
                    }
                }

                if (success)
                {
                    Console.WriteLine("\nResult: {0}", result);
                }
            }
        }

        // Methods
        static double GetNumberFromUser(string prompt)
        {
            double number = 0;
            bool isValid = false;

            // Loops
            while (!isValid) // Logical negation (!)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Methods and Conditional Statements
                if (double.TryParse(input, out number))
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }

            return number;
        }

        // Methods with Operators (Arithmetic)
        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            return a / b;
        }
        
        static double Modulo(double a, double b)
        {
            return a % b; // Modulo operator
        }
    }
}
