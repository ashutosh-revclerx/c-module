using PaymentGatewaySystem.Managers;
using PaymentGatewaySystem.Models;
using PaymentGatewaySystem.Utilities;

namespace PaymentGatewaySystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            UserManager userManager = new UserManager();
            PaymentManager paymentManager = new PaymentManager();
            bool applicationRunning = true;

            while (applicationRunning)
            {
                Console.WriteLine("\n=== PAYMENT GATEWAY SYSTEM ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");

                int choice = Validation.GetInt("Enter your choice: ");

                switch (choice)
                {
                    case 1:
                        Register(userManager);
                        break;
                    case 2:
                        Login(userManager, paymentManager);
                        break;
                    case 3:
                        applicationRunning = false;
                        Console.WriteLine("Thank you for using the system.");
                        break;
                    default:
                        Console.WriteLine("Please select a valid option.");
                        break;
                }
            }
        }

        private static void Register(UserManager userManager)
        {
            Console.WriteLine("\n=== REGISTER ===");
            string name = Validation.GetString("Enter your name: ");
            string username = Validation.GetString("Create a username: ");
            string password = Validation.GetString("Create a password: ");

            User user = new User(name, username, password);
            bool registered = userManager.RegisterUser(user);

            if (registered)
            {
                Console.WriteLine("Registration successful.");
            }
            else
            {
                Console.WriteLine("That username is already registered.");
            }
        }

        private static void Login(UserManager userManager, PaymentManager paymentManager)
        {
            Console.WriteLine("\n=== LOGIN ===");
            string username = Validation.GetString("Enter username: ");
            string password = Validation.GetString("Enter password: ");
            User loggedInUser = userManager.LoginUser(username, password);

            if (loggedInUser == null)
            {
                Console.WriteLine(userManager.LastLoginMessage);
            }
            else
            {
                Console.WriteLine("Welcome, " + loggedInUser.Name + "!");
                ShowUserMenu(loggedInUser, paymentManager);
            }
        }

        private static void ShowUserMenu(User loggedInUser, PaymentManager paymentManager)
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.WriteLine("\n=== USER MENU ===");
                Console.WriteLine("1. Send Payment");
                Console.WriteLine("2. View My Payments");
                Console.WriteLine("3. View All Payments");
                Console.WriteLine("4. Logout");

                int choice = Validation.GetInt("Enter your choice: ");

                switch (choice)
                {
                    case 1:
                        SendPayment(loggedInUser, paymentManager);
                        break;
                    case 2:
                        paymentManager.ViewPayments(loggedInUser.Username);
                        break;
                    case 3:
                        paymentManager.ViewPayments();
                        break;
                    case 4:
                        loggedIn = false;
                        Console.WriteLine("Logout successful.");
                        break;
                    default:
                        Console.WriteLine("Please select a valid option.");
                        break;
                }
            }
        }

        private static void SendPayment(User loggedInUser, PaymentManager paymentManager)
        {
            Console.WriteLine("\n=== SEND PAYMENT ===");
            string receiver = Validation.GetString("Enter receiver name: ");
            double amount = Validation.GetDouble("Enter amount: ");
            string currency = SelectCurrency();
            double convertedAmount = paymentManager.ConvertToInr(amount, currency);

            Console.WriteLine("\nSelect payment type:");
            Console.WriteLine("1. UPI");
            Console.WriteLine("2. Card");
            Console.WriteLine("3. Net Banking");
            int paymentChoice = Validation.GetInt("Enter your choice: ");

            PaymentBase payment;

            if (paymentChoice == 1)
            {
                string upiId = Validation.GetString("Enter UPI ID: ");
                payment = new UpiPayment(loggedInUser.Username, receiver, amount,
                    currency, convertedAmount, upiId);
            }
            else if (paymentChoice == 2)
            {
                string cardNumber = Validation.GetString("Enter card number: ");
                payment = new CardPayment(loggedInUser.Username, receiver, amount,
                    currency, convertedAmount, cardNumber);
            }
            else if (paymentChoice == 3)
            {
                string bankName = Validation.GetString("Enter bank name: ");
                payment = new NetBankingPayment(loggedInUser.Username, receiver, amount,
                    currency, convertedAmount, bankName);
            }
            else
            {
                Console.WriteLine("Invalid payment type. Payment was cancelled.");
                return;
            }

            paymentManager.AddPayment(payment);
            Console.WriteLine("\nPayment sent successfully.");
            payment.ShowPaymentDetails();
        }

        private static string SelectCurrency()
        {
            while (true)
            {
                Console.WriteLine("\nSelect currency:");
                Console.WriteLine("1. INR");
                Console.WriteLine("2. USD");
                Console.WriteLine("3. AUD");
                Console.WriteLine("4. CAD");
                int choice = Validation.GetInt("Enter your choice: ");

                switch (choice)
                {
                    case 1:
                        return "INR";
                    case 2:
                        return "USD";
                    case 3:
                        return "AUD";
                    case 4:
                        return "CAD";
                    default:
                        Console.WriteLine("Please select a valid currency.");
                        break;
                }
            }
        }
    }
}
