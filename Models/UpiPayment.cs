namespace PaymentGatewaySystem.Models
{
    // Represents a payment made through a UPI ID.
    public class UpiPayment : PaymentBase
    {
        private string upiId;

        public string UpiId
        {
            get { return upiId; }
            set { upiId = value; }
        }

        public override string PaymentType
        {
            get { return "UPI"; }
        }

        public UpiPayment(string sender, string receiver, double amount,
            string currency, double convertedAmount, string upiId)
            : base(sender, receiver, amount, currency, convertedAmount)
        {
            UpiId = upiId;
        }

        public override void ShowPaymentDetails()
        {
            ShowCommonDetails();
            Console.WriteLine("UPI ID: " + UpiId);
        }
    }
}
