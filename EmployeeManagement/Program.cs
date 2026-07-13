using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem
{
    // ======================================================
    //  BASE CLASS: Employee
    //  Concepts: Classes & Objects, Encapsulation,
    //            Constructors, Method Overloading
    // ======================================================
    class Employee
    {
        // ── Private fields (Encapsulation) ──────────────────
        private string employeeId;
        private string name;
        private int    age;
        private string department;
        private double salary;
        private string role;

        // ── Public Properties ────────────────────────────────

        public string EmployeeID
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Validation: Age must be between 18 and 60
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 18)
                {
                    throw new Exception("Age cannot be less than 18.");
                }
                if (value > 60)
                {
                    throw new Exception("Age cannot be greater than 60.");
                }
                age = value;
            }
        }

        public string Department
        {
            get { return department; }
            set { department = value; }
        }

        // Validation: Salary cannot be negative
        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Salary cannot be negative.");
                }
                salary = value;
            }
        }

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        // ── Parameterized Constructor ─────────────────────────
        public Employee(string empId, string empName, int empAge, string empDept, double empSalary, string empRole)
        {
            EmployeeID = empId;
            Name       = empName;
            Age        = empAge;
            Department = empDept;
            Salary     = empSalary;
            Role       = empRole;
        }

        // ── METHOD OVERLOADING ────────────────────────────────
        // Same method name, different parameters.
        // C# picks the correct version based on what is passed.

        // Overload 1: No parameters — full detailed view
        // Called when searching a specific employee
        public void DisplayDetails()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Employee ID : " + EmployeeID);
            Console.WriteLine("Name        : " + Name);
            Console.WriteLine("Age         : " + Age);
            Console.WriteLine("Department  : " + Department);
            Console.WriteLine("Salary      : " + Salary);
            Console.WriteLine("Role        : " + Role);
            Console.WriteLine("----------------------------------------");
        }

        // Overload 2: bool parameter — compact single line view
        // Called when displaying all employees as a list
        public void DisplayDetails(bool compact)
        {
            if (compact)
            {
                Console.WriteLine("[" + EmployeeID + "]  " + Name + "  |  " + Role + "  |  " + Department + "  |  Salary: " + Salary);
            }
            else
            {
                DisplayDetails();
            }
        }
    }


    // ======================================================
    //  DERIVED CLASS: Manager
    //  Concepts: Inheritance
    // ======================================================
    class Manager : Employee
    {
        public Manager(string empId, string empName, int empAge, string empDept, double empSalary)
            : base(empId, empName, empAge, empDept, empSalary, "Manager")
        {
        }
    }


    // ======================================================
    //  DERIVED CLASS: Developer
    //  Concepts: Inheritance
    // ======================================================
    class Developer : Employee
    {
        public Developer(string empId, string empName, int empAge, string empDept, double empSalary)
            : base(empId, empName, empAge, empDept, empSalary, "Developer")
        {
        }
    }


    // ======================================================
    //  DERIVED CLASS: HR
    //  Concepts: Inheritance
    // ======================================================
    class HR : Employee
    {
        public HR(string empId, string empName, int empAge, string empDept, double empSalary)
            : base(empId, empName, empAge, empDept, empSalary, "HR")
        {
        }
    }


    // ======================================================
    //  MAIN PROGRAM CLASS
    // ======================================================
    class Program
    {
        static Dictionary<string, Employee> employees = new Dictionary<string, Employee>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("");
                Console.WriteLine("========================= EMPLOYEE MANAGEMENT SYSTEM =========================");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Display Employees");
                Console.WriteLine("3. Search Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Exit");
                Console.WriteLine("===========================================================================");
                Console.Write("Enter your choice: ");

                string choiceInput = Console.ReadLine();
                int choice = 0;

                try
                {
                    choice = Convert.ToInt32(choiceInput);
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                    continue;
                }

                if (choice == 1)
                {
                    AddEmployee();
                }
                else if (choice == 2)
                {
                    DisplayEmployees();
                }
                else if (choice == 3)
                {
                    SearchEmployee();
                }
                else if (choice == 4)
                {
                    DeleteEmployee();
                }
                else if (choice == 5)
                {
                    running = false;
                    Console.WriteLine("Exiting the program. Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please select a value between 1 and 5.");
                }
            }
        }


        static void AddEmployee()
        {
            Console.WriteLine("");
            Console.WriteLine("Choose Employee Type:");
            Console.WriteLine("1. Manager");
            Console.WriteLine("2. Developer");
            Console.WriteLine("3. HR");
            Console.Write("Enter your choice: ");

            string typeInput = Console.ReadLine();
            int typeChoice = 0;

            try
            {
                typeChoice = Convert.ToInt32(typeInput);
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Employee type must be a number.");
                return;
            }

            if (typeChoice != 1 && typeChoice != 2 && typeChoice != 3)
            {
                Console.WriteLine("Invalid employee type. Please choose 1, 2, or 3.");
                return;
            }

            // Read Employee ID — numbers only
            Console.Write("Enter Employee ID (numbers only): ");
            string id = Console.ReadLine();

            int tempId;
            if (!int.TryParse(id, out tempId) || tempId <= 0)
            {
                Console.WriteLine("Invalid Employee ID. ID must contain positive numbers only.");
                return;
            }

            // Prevent duplicate IDs
            if (employees.ContainsKey(id))
            {
                Console.WriteLine("An employee with ID '" + id + "' already exists. Cannot add duplicate.");
                return;
            }

            // Read Name
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            // Read Age
            int age = 0;
            try
            {
                Console.Write("Enter Age (18 - 60): ");
                age = Convert.ToInt32(Console.ReadLine());
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Age must be a whole number.");
                return;
            }

            // Validate age range immediately
            if (age < 18 || age > 60)
            {
                Console.WriteLine("Invalid age. Age must be between 18 and 60.");
                return;
            }

            // Read Department
            Console.Write("Enter Department: ");
            string department = Console.ReadLine();

            // Read Salary
            double salary = 0;
            try
            {
                Console.Write("Enter Salary: ");
                salary = Convert.ToDouble(Console.ReadLine());
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Salary must be a numeric value.");
                return;
            }

            try
            {
                Employee newEmployee = null;

                if (typeChoice == 1)
                {
                    newEmployee = new Manager(id, name, age, department, salary);
                }
                else if (typeChoice == 2)
                {
                    newEmployee = new Developer(id, name, age, department, salary);
                }
                else if (typeChoice == 3)
                {
                    newEmployee = new HR(id, name, age, department, salary);
                }

                employees.Add(id, newEmployee);
                Console.WriteLine("Employee added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }


        static void DisplayEmployees()
        {
            Console.WriteLine("");
            Console.WriteLine("========================= ALL EMPLOYEES =========================");

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }

            Console.WriteLine("ID        Name              Role         Department       Salary");
            Console.WriteLine("------------------------------------------------------------------");

            foreach (KeyValuePair<string, Employee> item in employees)
            {
                // Calls Overload 2 — compact single line per employee
                item.Value.DisplayDetails(true);
            }
        }


        static void SearchEmployee()
        {
            Console.Write("Enter Employee ID to search: ");
            string id = Console.ReadLine();

            if (employees.ContainsKey(id))
            {
                Console.WriteLine("Employee found:");
                // Calls Overload 1 — full detailed view
                employees[id].DisplayDetails();
            }
            else
            {
                Console.WriteLine("Employee with ID '" + id + "' not found.");
            }
        }


        static void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            string id = Console.ReadLine();

            if (employees.ContainsKey(id))
            {
                employees.Remove(id);
                Console.WriteLine("Employee with ID '" + id + "' has been deleted successfully.");
            }
            else
            {
                Console.WriteLine("Employee with ID '" + id + "' not found.");
            }
        }
    }
}