using System;
using System.Collections.Generic;
using Validation;

namespace CurrencyExchangeSystem
{
    // ======================================================
    //  INTERFACE: IAuthenticator
    //  Concepts: Interfaces, Abstraction
    // ======================================================
    interface IAuthenticator
    {
        bool Authenticate(string username, string password);
    }


    // ======================================================
    //  ABSTRACT BASE CLASS: Account
    //  Concepts: Abstraction, Encapsulation, Constructors
    // ======================================================
    abstract class Account : IAuthenticator
    {
        private string username;
        private string password;

        public string Username
        {
            get { return username; }
            set
            {
                Validator.EnsureNotNullOrEmpty(value, "Username");
                username = value;
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                Validator.EnsureNotNullOrEmpty(value, "Password");
                password = value;
            }
        }

        protected Account(string username, string password)
        {
            Username = username;
            Password = password;
        }

        // Every account type verifies credentials its own way.
        public abstract bool Authenticate(string inputUsername, string inputPassword);

        public abstract string Role { get; }
    }


    // ======================================================
    //  DERIVED CLASS: AdminAccount
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class AdminAccount : Account
    {
        public AdminAccount(string username, string password) : base(username, password) { }

        public override string Role
        {
            get { return "Admin"; }
        }

        public override bool Authenticate(string inputUsername, string inputPassword)
        {
            return Username == inputUsername && Password == inputPassword;
        }
    }


    // ======================================================
    //  DERIVED CLASS: GuestAccount
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class GuestAccount : Account
    {
        public GuestAccount(string username, string password) : base(username, password) { }

        public override string Role
        {
            get { return "Guest"; }
        }

        public override bool Authenticate(string inputUsername, string inputPassword)
        {
            return Username == inputUsername && Password == inputPassword;
        }
    }


    // ======================================================
    //  INTERFACE: IExchangeRateProvider
    //  Concepts: Interfaces, Abstraction
    // ======================================================
    interface IExchangeRateProvider
    {
        double GetRateToBase(); // rate to convert 1 unit of this currency into the base currency (INR)
    }


    // ======================================================
    //  ABSTRACT BASE CLASS: Currency
    //  Concepts: Abstraction, Encapsulation, Constructors
    // ======================================================
    abstract class Currency : IExchangeRateProvider
    {
        private string code;
        private string displayName;

        public string Code
        {
            get { return code; }
            set
            {
                Validator.EnsureCurrencyCode(value);
                code = value.ToUpper();
            }
        }

        public string DisplayName
        {
            get { return displayName; }
            set
            {
                Validator.EnsureNotNullOrEmpty(value, "Display name");
                displayName = value;
            }
        }

        protected Currency(string code, string displayName)
        {
            Code = code;
            DisplayName = displayName;
        }

        // Abstract method — every currency must define its own rate.
        public abstract double GetRateToBase();

        // ── METHOD OVERLOADING ────────────────────────────────
        public void DisplayDetails()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Code         : " + Code);
            Console.WriteLine("Name         : " + DisplayName);
            Console.WriteLine("Rate to INR  : " + GetRateToBase());
            Console.WriteLine("----------------------------------------");
        }

        public void DisplayDetails(bool compact)
        {
            if (compact)
            {
                Console.WriteLine("[" + Code + "]  " + DisplayName + "  |  1 " + Code + " = " + GetRateToBase() + " INR");
            }
            else
            {
                DisplayDetails();
            }
        }
    }


    // ======================================================
    //  DERIVED CLASS: USDollar
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class USDollar : Currency
    {
        public USDollar() : base("USD", "US Dollar") { }

        public override double GetRateToBase()
        {
            return 83.50;
        }
    }


    // ======================================================
    //  DERIVED CLASS: Euro
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class Euro : Currency
    {
        public Euro() : base("EUR", "Euro") { }

        public override double GetRateToBase()
        {
            return 90.10;
        }
    }


    // ======================================================
    //  DERIVED CLASS: BritishPound
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class BritishPound : Currency
    {
        public BritishPound() : base("GBP", "British Pound") { }

        public override double GetRateToBase()
        {
            return 105.75;
        }
    }


    // ======================================================
    //  DERIVED CLASS: IndianRupee (base currency, rate = 1)
    //  Concepts: Inheritance, Polymorphism
    // ======================================================
    class IndianRupee : Currency
    {
        public IndianRupee() : base("INR", "Indian Rupee") { }

        public override double GetRateToBase()
        {
            return 1.0;
        }
    }


    // ======================================================
    //  CLASS: Transaction
    //  Concepts: Classes & Objects, Encapsulation, Constructors
    //  Records one completed currency conversion.
    // ======================================================
    class Transaction
    {
        private string performedBy;
        private string fromCode;
        private string toCode;
        private double amount;
        private double convertedAmount;

        public string PerformedBy
        {
            get { return performedBy; }
            set { performedBy = value; }
        }

        public string FromCode
        {
            get { return fromCode; }
            set { fromCode = value; }
        }

        public string ToCode
        {
            get { return toCode; }
            set { toCode = value; }
        }

        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public double ConvertedAmount
        {
            get { return convertedAmount; }
            set { convertedAmount = value; }
        }

        public Transaction(string performedBy, string fromCode, string toCode, double amount, double convertedAmount)
        {
            PerformedBy = performedBy;
            FromCode = fromCode;
            ToCode = toCode;
            Amount = amount;
            ConvertedAmount = convertedAmount;
        }

        public void DisplaySummary()
        {
            Console.WriteLine("[" + PerformedBy + "]  " + Amount + " " + FromCode + " -> " + ConvertedAmount + " " + ToCode);
        }
    }


    // ======================================================
    //  MAIN PROGRAM CLASS
    // ======================================================
    class Program
    {
        static Dictionary<string, Currency> currencies = new Dictionary<string, Currency>();
        static List<Transaction> transactionHistory = new List<Transaction>();
        static List<Account> accounts = new List<Account>
        {
            new AdminAccount("admin", "admin123"),
            new GuestAccount("guest", "guest123")
        };

        static void Main(string[] args)
        {
            Account loggedInAccount = Login();

            if (loggedInAccount == null)
            {
                Console.WriteLine("Too many failed attempts. Exiting program.");
                return;
            }

            Console.WriteLine("");
            Console.WriteLine("Login successful! Welcome, " + loggedInAccount.Username + " (" + loggedInAccount.Role + ").");

            SeedCurrencies();

            bool running = true;

            while (running)
            {
                Console.WriteLine("");
                Console.WriteLine("========================= CURRENCY EXCHANGE SYSTEM =========================");
                Console.WriteLine("1. View Supported Currencies");
                Console.WriteLine("2. Convert Currency");
                Console.WriteLine("3. View Currency Details");
                Console.WriteLine("4. View Transaction History");
                Console.WriteLine("5. Exit");
                Console.WriteLine("==============================================================================");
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
                    DisplayCurrencies();
                }
                else if (choice == 2)
                {
                    ConvertCurrency(loggedInAccount);
                }
                else if (choice == 3)
                {
                    ViewCurrencyDetails();
                }
                else if (choice == 4)
                {
                    DisplayTransactionHistory();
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


        static Account Login()
        {
            int attempts = 0;
            const int maxAttempts = 10;

            while (attempts < maxAttempts)
            {
                Console.WriteLine("");
                Console.WriteLine("========================= LOGIN =========================");
                Console.Write("Username: ");
                string inputUsername = Console.ReadLine();

                Console.Write("Password: ");
                string inputPassword = Console.ReadLine();

                try
                {
                    Validator.EnsureNotNullOrEmpty(inputUsername, "Username");
                    Validator.EnsureNotNullOrEmpty(inputPassword, "Password");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    attempts++;
                    continue;
                }

                foreach (Account account in accounts)
                {
                    // Polymorphism: each account type authenticates itself.
                    if (account.Authenticate(inputUsername, inputPassword))
                    {
                        return account;
                    }
                }

                attempts++;
                Console.WriteLine("Invalid username or password. Attempts remaining: " + (maxAttempts - attempts));
            }

            return null;
        }


        static void SeedCurrencies()
        {
            List<Currency> supported = new List<Currency>
            {
                new IndianRupee(),
                new USDollar(),
                new Euro(),
                new BritishPound()
            };

            foreach (Currency currency in supported)
            {
                currencies.Add(currency.Code, currency);
            }
        }


        static void DisplayCurrencies()
        {
            Console.WriteLine("");
            Console.WriteLine("========================= SUPPORTED CURRENCIES =========================");

            foreach (KeyValuePair<string, Currency> item in currencies)
            {
                // Calls Overload 2 — compact view. Polymorphism: each currency
                // computes its own rate via GetRateToBase().
                item.Value.DisplayDetails(true);
            }
        }


        static void ConvertCurrency(Account loggedInAccount)
        {
            // Retry-until-valid (capped): re-prompts on bad input instead of
            // bouncing back to the menu after a single mistake, but gives up
            // and returns to the menu after Validator.MaxRetryAttempts tries.
            bool success;

            string fromCode = GetSupportedCurrencyCode("Enter source currency code (e.g. USD): ", out success);
            if (!success)
            {
                Console.WriteLine("Too many invalid attempts. Returning to menu.");
                return;
            }

            string toCode = GetSupportedCurrencyCode("Enter target currency code (e.g. INR): ", out success);
            if (!success)
            {
                Console.WriteLine("Too many invalid attempts. Returning to menu.");
                return;
            }

            double amount = Validator.GetPositiveDouble("Enter amount to convert: ", "Amount", out success);
            if (!success)
            {
                Console.WriteLine("Too many invalid attempts. Returning to menu.");
                return;
            }

            Currency fromCurrency = currencies[fromCode];
            Currency toCurrency = currencies[toCode];

            // Convert source -> base (INR) -> target
            double amountInBase = amount * fromCurrency.GetRateToBase();
            double convertedAmount = Math.Round(amountInBase / toCurrency.GetRateToBase(), 2);

            Console.WriteLine("");
            Console.WriteLine(amount + " " + fromCode + " = " + convertedAmount + " " + toCode);

            Transaction transaction = new Transaction(loggedInAccount.Username, fromCode, toCode, amount, convertedAmount);
            transactionHistory.Add(transaction);
        }


        // Prompts for a currency code, retrying (capped) until it is both
        // well-formed AND one of our supported currencies.
        static string GetSupportedCurrencyCode(string prompt, out bool success)
        {
            for (int attempt = 1; attempt <= Validator.MaxRetryAttempts; attempt++)
            {
                bool formatOk;
                string code = Validator.GetCurrencyCode(prompt, out formatOk);

                if (!formatOk)
                {
                    success = false;
                    return null;
                }

                if (currencies.ContainsKey(code))
                {
                    success = true;
                    return code;
                }

                Console.WriteLine("Currency '" + code + "' is not supported. Please try again. (" + attempt + "/" + Validator.MaxRetryAttempts + ")");
            }

            success = false;
            return null;
        }


        static void DisplayTransactionHistory()
        {
            Console.WriteLine("");
            Console.WriteLine("========================= TRANSACTION HISTORY =========================");

            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions recorded yet.");
                return;
            }

            foreach (Transaction transaction in transactionHistory)
            {
                transaction.DisplaySummary();
            }
        }


        static void ViewCurrencyDetails()
        {
            bool success;
            string code = Validator.GetCurrencyCode("Enter currency code: ", out success);

            if (!success)
            {
                Console.WriteLine("Too many invalid attempts. Returning to menu.");
                return;
            }

            if (currencies.ContainsKey(code))
            {
                // Calls Overload 1 — full detailed view
                currencies[code].DisplayDetails();
            }
            else
            {
                Console.WriteLine("Currency '" + code + "' not found.");
            }
        }
    }
}
