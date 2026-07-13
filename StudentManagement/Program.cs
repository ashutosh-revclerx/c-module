using System;
using System.Collections.Generic;

namespace StudentManagementSystem
{
    class Student
    {
        public string Name;
        public int Age;
        public string RollNo;
        public string Course;
        public int Semester;
        public double CGPA;
    }

    class Program
    {
        static Dictionary<string, Student> students = new Dictionary<string, Student>();

        static void Main(string[] args)
        {
            int choice = 0;

            while (choice != 5)
            {
                Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice : ");

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());

                    if (choice == 1)
                    {
                        AddStudent();
                    }
                    else if (choice == 2)
                    {
                        DisplayStudents();
                    }
                    else if (choice == 3)
                    {
                        SearchStudent();
                    }
                    else if (choice == 4)
                    {
                        DeleteStudent();
                    }
                    else if (choice == 5)
                    {
                        Console.WriteLine("Thank You!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Choice");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }

        static void AddStudent()
        {
            Student s = new Student();

            Console.Write("Enter Name : ");
            s.Name = Console.ReadLine().Trim();

            try
            {
                Console.Write("Enter Age : ");
                s.Age = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Roll Number : ");
                s.RollNo = Console.ReadLine().Trim().ToUpper();

                if (students.ContainsKey(s.RollNo))
                {
                    Console.WriteLine("Roll Number already exists.");
                    return;
                }

                Console.Write("Enter Course : ");
                s.Course = Console.ReadLine();

                Console.Write("Enter Semester : ");
                s.Semester = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter CGPA : ");
                s.CGPA = Convert.ToDouble(Console.ReadLine());

                students.Add(s.RollNo, s);

                Console.WriteLine("Student Added Successfully.");
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid Input. Student Not Added.");
            }
        }

        static void DisplayStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No Students Found.");
                return;
            }

            foreach (KeyValuePair<string, Student> item in students)
            {
                Student s = item.Value;

                Console.WriteLine("------------------------------------");
                Console.WriteLine("Roll No   : " + item.Key);
                Console.WriteLine("Name      : " + s.Name);
                Console.WriteLine("Age       : " + s.Age);
                Console.WriteLine("Course    : " + s.Course);
                Console.WriteLine("Semester  : " + s.Semester);
                Console.WriteLine("CGPA      : " + s.CGPA);
            }
        }

        static void SearchStudent()
        {
            Console.Write("Enter Roll Number : ");
            string roll = Console.ReadLine().Trim().ToUpper();

            if (students.ContainsKey(roll))
            {
                Student s = students[roll];

                Console.WriteLine("\nStudent Found");
                Console.WriteLine("Roll No   : " + s.RollNo);
                Console.WriteLine("Name      : " + s.Name);
                Console.WriteLine("Age       : " + s.Age);
                Console.WriteLine("Course    : " + s.Course);
                Console.WriteLine("Semester  : " + s.Semester);
                Console.WriteLine("CGPA      : " + s.CGPA);
            }
            else
            {
                Console.WriteLine("Student Not Found.");
            }
        }

        static void DeleteStudent()
        {
            Console.Write("Enter Roll Number to Delete : ");
            string roll = Console.ReadLine().Trim().ToUpper();

            if (students.ContainsKey(roll))
            {
                students.Remove(roll);
                Console.WriteLine("Student Deleted Successfully.");
            }
            else
            {
                Console.WriteLine("Student Not Found.");
            }
        }
    }
}