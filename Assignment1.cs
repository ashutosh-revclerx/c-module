using Valdt;
using System;

namespace Main1;

abstract class User
{
    public string Name { get; protected set; }
    public string Email { get; protected set; }
    public string Phone { get; protected set; }
    protected string Password { get; set; }

    protected User(string name, string email, string phone, string password)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Password = password;
    }

    public bool CheckPassword(string password)
    {
        return Password == password;
    }

    public abstract void ShowProfile();
}

class Customer : User
{
    public string DateOfBirth { get; private set; }
    public string PreferredCurrency { get; set; }

    public Customer(string name, string email, string phone, string password, string dateOfBirth, string preferredCurrency)
        : base(name, email, phone, password)
    {
        DateOfBirth = dateOfBirth;
        PreferredCurrency = preferredCurrency;
    }

    public override void ShowProfile()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone: {Phone}");
        Console.WriteLine($"Date of Birth: {DateOfBirth}");
        Console.WriteLine($"Currency: {PreferredCurrency}");
    }
}

abstract class PaymentMethod
{
    public abstract string MethodName { get; }
    public abstract bool Pay(decimal amount, string currency);

    public bool Pay(decimal amount)
    {
        return Pay(amount, "INR");
    }
}

class CardPayment : PaymentMethod
{
    public override string MethodName => "Card";

    public override bool Pay(decimal amount, string currency)
    {
        string cardNumber = Program.ReadRequired("Enter 16 digit card number: ");
        if (!Validation.isNumber(cardNumber) || cardNumber.Length != 16)
        {
            Console.WriteLine("Invalid card number.");
            return false;
        }

        string expiryDate = Program.ReadRequired("Enter expiry date (dd-MM-yyyy): ");
        if (!Validation.isDate(expiryDate))
        {
            Console.WriteLine("Invalid expiry date.");
            return false;
        }

        Console.WriteLine($"Card payment of {amount:0.00} {currency} completed.");
        return true;
    }
}

class UpiPayment : PaymentMethod
{
    public override string MethodName => "UPI";

    public override bool Pay(decimal amount, string currency)
    {
        string upiId = Program.ReadRequired("Enter UPI ID: ");
        if (!Validation.isSpecial(upiId) || !upiId.Contains('@'))
        {
            Console.WriteLine("Invalid UPI ID.");
            return false;
        }

        Console.WriteLine($"UPI payment of {amount:0.00} {currency} completed.");
        return true;
    }
}

class WalletPayment : PaymentMethod
{
    public override string MethodName => "Wallet";

    public override bool Pay(decimal amount, string currency)
    {
        string phone = Program.ReadRequired("Enter wallet phone number: ");
        if (!Validation.isPhone(phone))
        {
            Console.WriteLine("Invalid wallet phone number.");
            return false;
        }

        Console.WriteLine($"Wallet payment of {amount:0.00} {currency} completed.");
        return true;
    }
}

static class Assignment1
{
    private static readonly Customer[] Users = new Customer[20];
    private static readonly PaymentMethod[] PaymentMethods = { new CardPayment(), new UpiPayment(), new WalletPayment() };
    private static readonly string[] Currencies = Validation.GetAllowedCurrencies();
    private static readonly decimal[] InrRates = { 83.20m, 1.00m, 90.50m, 105.40m, 0.56m };
    private static int userCount = 0;
    private static Customer? loggedInUser = null;

    public static void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Assignment 1: Console Payment Gateway ===");
            Console.WriteLine("1. Register User");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Select Currency");
            Console.WriteLine("4. Currency Conversion");
            Console.WriteLine("5. Make Payment");
            Console.WriteLine("6. View Profile");
            Console.WriteLine("7. Back to Assignment Menu");

            string choice = Program.ReadRequired("Choose an option: ");

            switch (choice)
            {
                case "1":
                    RegisterUser();
                    break;
                case "2":
                    Login();
                    break;
                case "3":
                    SelectCurrency();
                    break;
                case "4":
                    ConvertCurrency();
                    break;
                case "5":
                    MakePayment();
                    break;
                case "6":
                    ViewProfile();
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

    private static void RegisterUser()
    {
        if (userCount == Users.Length)
        {
            Console.WriteLine("Registration limit reached.");
            return;
        }

        string name = Program.ReadValidated("Enter name: ", value => Validation.isString(value), "Name should contain only letters and spaces.");
        string email = Program.ReadValidated("Enter email: ", value => Validation.isEmail(value) && IsEmailUnique(value), "Enter a valid and unique email.");
        string phone = Program.ReadValidated("Enter phone: ", value => Validation.isPhone(value), "Phone must be a valid 10 digit Indian mobile number.");
        string dob = Program.ReadValidated("Enter date of birth (dd-MM-yyyy): ", value => Validation.isDate(value), "Date must be in dd-MM-yyyy format.");
        string password = Program.ReadValidated(
            "Create password: ",
            value => Validation.minRange(value, 6) && Validation.maxRange(value, 20) && Validation.isSpecial(value),
            "Password must be 6 to 20 characters and include one special character.");
        string currency = ReadCurrency("Choose preferred currency");

        Users[userCount] = new Customer(name, email, phone, password, dob, currency);
        userCount++;
        Console.WriteLine("Registration successful.");
    }

    private static void Login()
    {
        string email = Program.ReadRequired("Enter email: ");
        string password = Program.ReadRequired("Enter password: ");

        for (int i = 0; i < userCount; i++)
        {
            Customer user = Users[i];
            if (user.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && user.CheckPassword(password))
            {
                loggedInUser = user;
                Console.WriteLine($"Welcome, {user.Name}.");
                return;
            }
        }

        Console.WriteLine("Invalid email or password.");
    }

    private static void SelectCurrency()
    {
        if (!RequireLogin())
        {
            return;
        }

        loggedInUser!.PreferredCurrency = ReadCurrency("Choose new preferred currency");
        Console.WriteLine($"Currency updated to {loggedInUser.PreferredCurrency}.");
    }

    private static void ConvertCurrency()
    {
        string fromCurrency = ReadCurrency("Convert from");
        string toCurrency = ReadCurrency("Convert to");
        decimal amount = Program.ReadAmount("Enter amount: ");
        decimal result = ConvertAmount(amount, fromCurrency, toCurrency);
        Console.WriteLine($"{amount:0.00} {fromCurrency} = {result:0.00} {toCurrency}");
    }

    private static void MakePayment()
    {
        if (!RequireLogin())
        {
            return;
        }

        decimal amount = Program.ReadAmount("Enter payment amount: ");
        Console.WriteLine("Select payment method:");

        for (int i = 0; i < PaymentMethods.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {PaymentMethods[i].MethodName}");
        }

        string choice = Program.ReadRequired("Choose method: ");
        if (!Validation.isNumber(choice))
        {
            Console.WriteLine("Invalid payment method.");
            return;
        }

        int methodIndex = int.Parse(choice) - 1;
        if (methodIndex < 0 || methodIndex >= PaymentMethods.Length)
        {
            Console.WriteLine("Invalid payment method.");
            return;
        }

        PaymentMethod method = PaymentMethods[methodIndex];
        method.Pay(amount, loggedInUser!.PreferredCurrency);
    }

    private static void ViewProfile()
    {
        if (RequireLogin())
        {
            loggedInUser!.ShowProfile();
        }
    }

    private static string ReadCurrency(string message)
    {
        while (true)
        {
            Console.WriteLine($"{message}: {string.Join(", ", Currencies)}");
            string currency = Program.ReadRequired("Currency: ").ToUpper();
            if (Validation.isCurrency(currency))
            {
                return currency;
            }

            Console.WriteLine("Unsupported currency.");
        }
    }

    private static decimal ConvertAmount(decimal amount, string fromCurrency, string toCurrency)
    {
        decimal amountInInr = amount * GetRate(fromCurrency);
        return amountInInr / GetRate(toCurrency);
    }

    private static decimal GetRate(string currency)
    {
        for (int i = 0; i < Currencies.Length; i++)
        {
            if (Currencies[i] == currency)
            {
                return InrRates[i];
            }
        }

        return 1;
    }

    private static bool IsEmailUnique(string email)
    {
        for (int i = 0; i < userCount; i++)
        {
            if (Users[i].Email.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    private static bool RequireLogin()
    {
        if (loggedInUser != null)
        {
            return true;
        }

        Console.WriteLine("Please login first.");
        return false;
    }
}
