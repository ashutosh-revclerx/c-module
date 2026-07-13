using System;
using System.Collections.Generic;

class StudentManagementSystem
{
    static List<string> names = new List<string>();
    static List<string> rollNumbers = new List<string>();
    static List<string> majors = new List<string>();
    static List<double> gpas = new List<double>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Student Record Management System");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine();

            try
            {
                int choice = int.Parse(input);

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;

                    case 2:
                        ViewStudents();
                        break;

                    case 3:
                        SearchStudent();
                        break;

                    case 4:
                        running = false;
                        Console.WriteLine("Program ended.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Pick 1 to 4.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
            }
        }
    }

    // Adds a new student's details across all four lists
    static void AddStudent()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine().Trim();

        if (name == "")
        {
            Console.WriteLine("Student name cannot be empty.");
            return;
        }

        Console.Write("Enter roll number: ");
        string rollNumber = Console.ReadLine().Trim();

        Console.Write("Enter major: ");
        string major = Console.ReadLine().Trim();

        Console.Write("Enter GPA: ");
        string gpaInput = Console.ReadLine();

        try
        {
            double gpa = double.Parse(gpaInput);

            // Add to every list at the same time so index stays aligned
            names.Add(name);
            rollNumbers.Add(rollNumber);
            majors.Add(major);
            gpas.Add(gpa);

            Console.WriteLine("Student added successfully.");
        }
        catch (FormatException)
        {
            Console.WriteLine("GPA must be a number (e.g., 3.5). Student not added.");
        }
    }

    // Loops through the lists and prints every student's full record
    static void ViewStudents()
    {
        if (names.Count == 0)
        {
            Console.WriteLine("No students added yet.");
            return;
        }

        Console.WriteLine("Student List:");
        for (int i = 0; i < names.Count; i++)
        {
            Console.WriteLine((i + 1) + ". Name: " + names[i] +
                               " | Roll No: " + rollNumbers[i] +
                               " | Major: " + majors[i] +
                               " | GPA: " + gpas[i]);
        }
    }

    // Searches by name and prints the full record if found
    static void SearchStudent()
    {
        Console.Write("Enter student name to search: ");
        string searchName = Console.ReadLine().Trim();

        bool found = false;

        for (int i = 0; i < names.Count; i++)
        {
            if (names[i].ToLower() == searchName.ToLower())
            {
                found = true;
                Console.WriteLine("Student found:");
                Console.WriteLine("Name: " + names[i] +
                                   " | Roll No: " + rollNumbers[i] +
                                   " | Major: " + majors[i] +
                                   " | GPA: " + gpas[i]);
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Student not found.");
        }
    }
}