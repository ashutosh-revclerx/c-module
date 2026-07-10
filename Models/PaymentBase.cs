namespace PaymentGatewaySystem.Models
{
    // Defines the common data and behaviour of every payment type.
    public abstract class PaymentBase
    {
        private string sender;
        private string receiver;
        private double amount;
        private string currency;
        private double convertedAmount;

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

        public double ConvertedAmount
        {
            get { return convertedAmount; }
            set { convertedAmount = value; }
        }

        public abstract string PaymentType { get; }

        public PaymentBase(string sender, string receiver, double amount,
            string currency, double convertedAmount)
        {
            Sender = sender;
            Receiver = receiver;
            Amount = amount;
            Currency = currency;
            ConvertedAmount = convertedAmount;
        }

        // Child classes must provide their own display method.
        public abstract void ShowPaymentDetails();

        // Reused by child classes to display the common payment information.
        protected void ShowCommonDetails()
        {
            Console.WriteLine("Payment Type: " + PaymentType);
            Console.WriteLine("Sender: " + Sender);
            Console.WriteLine("Receiver: " + Receiver);
            Console.WriteLine("Original Amount: " + Amount.ToString("F2") + " " + Currency);
            Console.WriteLine("Amount in INR: " + ConvertedAmount.ToString("F2") + " INR");
        }
    }
}
