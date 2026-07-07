using System;

namespace PaymentGateway.Models
{
    class Payment
    {
        // Private Data Members
        private string sender;
        private string receiver;
        private double amount;
        private string currency;
        private double amountInINR;

        // Default Constructor
        public Payment()
        {
            sender = "";
            receiver = "";
            amount = 0;
            currency = "";
            amountInINR = 0;
        }

        // Parameterized Constructor
        public Payment(string sender, string receiver, double amount, string currency, double amountInINR)
        {
            this.sender = sender;
            this.receiver = receiver;
            this.amount = amount;
            this.currency = currency;
            this.amountInINR = amountInINR;
        }

        // Properties
        public string Sender
        {
            get { return sender; }
            set { sender = value; }
        }

        public string Receiver
        {
            get { return receiver; }
            set { receiver = value; }
        }

        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public string Currency
        {
            get { return currency; }
            set { currency = value; }
        }

        public double AmountInINR
        {
            get { return amountInINR; }
            set { amountInINR = value; }
        }
    }
}