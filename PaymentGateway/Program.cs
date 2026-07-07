using System;
using PaymentGateway.Models;
using PaymentGateway.Services;
using PaymentGateway.Helpers;

namespace PaymentGateway
{
    class Program
    {
        static void Main(string[] args)
        {
            UserService userService = new UserService();
            PaymentService paymentService = new PaymentService();

            User currentUser = null;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("      PAYMENT GATEWAY");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");

                int choice = Validation.ReadInt("Enter Choice : ");

                switch (choice)
                {
                    case 1:
                        userService.Register();
                        Validation.Pause();
                        break;

                    case 2:

                        currentUser = userService.Login();

                        if (currentUser != null)
                        {
                            bool logout = false;

                            while (!logout)
                            {
                                Console.Clear();

                                Console.WriteLine("===============================");
                                Console.WriteLine("Welcome " + currentUser.Username);
                                Console.WriteLine("===============================");
                                Console.WriteLine("1. Make Payment");
                                Console.WriteLine("2. View Payments");
                                Console.WriteLine("3. Logout");

                                int paymentChoice = Validation.ReadInt("Enter Choice : ");

                                switch (paymentChoice)
                                {
                                    case 1:
                                        paymentService.MakePayment(currentUser);
                                        Validation.Pause();
                                        break;

                                    case 2:
                                        paymentService.ViewPayments(currentUser);
                                        Validation.Pause();
                                        break;

                                    case 3:
                                        logout = true;
                                        Console.WriteLine("Logged Out Successfully.");
                                        Validation.Pause();
                                        break;

                                    default:
                                        Console.WriteLine("Invalid Choice.");
                                        Validation.Pause();
                                        break;
                                }
                            }
                        }
                        else
                        {
                            Validation.Pause();
                        }

                        break;

                    case 3:

                        Console.WriteLine("Thank You!");
                        return;

                    default:

                        Console.WriteLine("Invalid Choice.");
                        Validation.Pause();
                        break;
                }
            }
        }
    }
}