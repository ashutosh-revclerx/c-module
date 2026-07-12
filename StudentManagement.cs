using Valdt;
using System;
using System.Collections.Generic;

namespace Main1;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void ShowDetails()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

class Student : Person
{
    public int RollNumber { get; set; }
    public Dictionary<string, decimal> Marks { get; } = new();

    public Student(string name, int age, int rollNumber) : base(name, age)
    {
        RollNumber = rollNumber;
    }

    public override void ShowDetails()
    {
        Console.WriteLine($"Roll Number: {RollNumber}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        if (Marks.Count == 0)
        {
            Console.WriteLine("Marks: None added yet");
            return;
        }

        Console.WriteLine("Marks:");
        foreach (var mark in Marks)
        {
            Console.WriteLine($"- {mark.Key}: {mark.Value:0.00}");
        }
    }

    public void AddMarks(string subject, decimal marks)
    {
        AddMarks(subject, marks, "Exam");
    }

    public void AddMarks(string subject, decimal marks, string category)
    {
        string key = string.IsNullOrWhiteSpace(category) ? subject : $"{subject} ({category})";
        Marks[key] = marks;
    }

    public void UpdateMarks(string subject, decimal newMarks)
    {
        UpdateMarks(subject, newMarks, "Exam");
    }

    public void UpdateMarks(string subject, decimal newMarks, string category)
    {
        string key = string.IsNullOrWhiteSpace(category) ? subject : $"{subject} ({category})";
        if (Marks.ContainsKey(key))
        {
            Marks[key] = newMarks;
        }
        else
        {
            Console.WriteLine("No mark entry found for that subject.");
        }
    }
}

static class StudentManagement
{
    private static readonly List<Student> Students = new();

    public static void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Student Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Marks");
            Console.WriteLine("3. View Students");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Update Marks");
            Console.WriteLine("6. Exit");

            string choice = Program.ReadRequired("Choose an option: ");

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    AddMarks();
                    break;
                case "3":
                    ViewStudents();
                    break;
                case "4":
                    DeleteStudent();
                    break;
                case "5":
                    UpdateMarks();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 6.");
                    break;
            }
        }
    }

    private static void AddStudent()
    {
        string name = Program.ReadValidated("Enter student name: ", value => Validation.isString(value), "Name should contain only letters and spaces.");
        int age = ReadInt("Enter student age: ");
        int rollNumber = ReadInt("Enter roll number: ");

        if (Students.Any(s => s.RollNumber == rollNumber))
        {
            Console.WriteLine("A student with this roll number already exists.");
            return;
        }

        Students.Add(new Student(name, age, rollNumber));
        Console.WriteLine("Student added successfully.");
    }

    private static void AddMarks()
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }

        int rollNumber = ReadInt("Enter student roll number: ");
        Student? student = Students.FirstOrDefault(s => s.RollNumber == rollNumber);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        string subject = Program.ReadValidated("Enter subject name: ", value => !Validation.isEmpty(value), "Subject name cannot be empty.");
        decimal marks = ReadMarks("Enter marks: ");
        student.AddMarks(subject, marks);
        Console.WriteLine("Marks added successfully.");
    }

    private static void ViewStudents()
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        Console.WriteLine("Student List:");
        foreach (Student student in Students)
        {
            student.ShowDetails();
            Console.WriteLine();
        }
    }

    private static void DeleteStudent()
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }

        int rollNumber = ReadInt("Enter roll number to delete: ");
        Student? student = Students.FirstOrDefault(s => s.RollNumber == rollNumber);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Students.Remove(student);
        Console.WriteLine("Student deleted successfully.");
    }

    private static void UpdateMarks()
    {
        if (Students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }

        int rollNumber = ReadInt("Enter student roll number: ");
        Student? student = Students.FirstOrDefault(s => s.RollNumber == rollNumber);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        string subject = Program.ReadValidated("Enter subject name: ", value => !Validation.isEmpty(value), "Subject name cannot be empty.");
        decimal newMarks = ReadMarks("Enter updated marks: ");
        student.UpdateMarks(subject, newMarks);
        Console.WriteLine("Marks updated successfully.");
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            string value = Program.ReadRequired(message);
            if (int.TryParse(value, out int result) && result > 0)
            {
                return result;
            }

            Console.WriteLine("Please enter a valid positive number.");
        }
    }

    private static decimal ReadMarks(string message)
    {
        while (true)
        {
            string value = Program.ReadRequired(message);
            if (decimal.TryParse(value, out decimal result) && result >= 0 && result <= 100)
            {
                return result;
            }

            Console.WriteLine("Marks must be between 0 and 100.");
        }
    }
}
