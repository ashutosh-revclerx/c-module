using System;
using System.Collections.Generic;
using PaymentGateway.Models;
using PaymentGateway.Helpers;

namespace PaymentGateway.Services
{
    class PaymentService
    {
        // Store all payments
        private List<Payment> payments = new List<Payment>();

        // Make Payment
        public void MakePayment(User currentUser)
        {
            Console.WriteLine("\n----- Make Payment -----");

            string receiver = Validation.ReadString("Enter Receiver Name : ");

            double amount = Validation.ReadDouble("Enter Amount : ");

            Console.WriteLine("\nChoose Currency");
            Console.WriteLine("1. INR");
            Console.WriteLine("2. USD");
            Console.WriteLine("3. AUD");

            int choice = Validation.ReadInt("Enter Choice : ");

            string currency = "";
            double amountInINR = 0;

            switch (choice)
            {
                case 1:
                    currency = "INR";
                    amountInINR = ConvertToINR(amount);
                    break;

                case 2:
                    currency = "USD";
                    amountInINR = ConvertToINR(amount, "USD");
                    break;

                case 3:
                    currency = "AUD";
                    amountInINR = ConvertToINR(amount, "AUD");
                    break;

                default:
                    Console.WriteLine("Invalid Currency.");
                    return;
            }

            Payment payment = new Payment(
                currentUser.Username,
                receiver,
                amount,
                currency,
                amountInINR);

            payments.Add(payment);

            Console.WriteLine("\nPayment Successful.");
        }

        // View Payments
        public void ViewPayments(User currentUser)
        {
            Console.WriteLine("\n----- Payment History -----");

            bool found = false;

            foreach (Payment payment in payments)
            {
                if (payment.Sender == currentUser.Username)
                {
                    DisplayPayment(payment);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No Payments Found.");
            }
        }

        // Display Payment
        public void DisplayPayment(Payment payment)
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Sender      : " + payment.Sender);
            Console.WriteLine("Receiver    : " + payment.Receiver);
            Console.WriteLine("Amount      : " + payment.Amount);
            Console.WriteLine("Currency    : " + payment.Currency);
            Console.WriteLine("Amount(INR) : " + payment.AmountInINR);
            Console.WriteLine("----------------------------");
        }

        // Overloaded Method
        public double ConvertToINR(double amount)
        {
            return amount;
        }

        // Overloaded Method
        public double ConvertToINR(double amount, string currency)
        {
            if (currency == "USD")
            {
                return amount * 86;
            }
            else if (currency == "AUD")
            {
                return amount * 57;
            }

            return amount;
        }
    }
}