namespace PaymentGatewaySystem.Models
{
    // Represents a payment made through a card.
    public class CardPayment : PaymentBase
    {
        private string cardNumber;

        public string CardNumber
        {
            get { return cardNumber; }
            set { cardNumber = value; }
        }

        public override string PaymentType
        {
            get { return "Card"; }
        }

        public CardPayment(string sender, string receiver, double amount,
            string currency, double convertedAmount, string cardNumber)
            : base(sender, receiver, amount, currency, convertedAmount)
        {
            CardNumber = cardNumber;
        }

        public override void ShowPaymentDetails()
        {
            ShowCommonDetails();
            Console.WriteLine("Card Number: " + CardNumber);
        }
    }
}
