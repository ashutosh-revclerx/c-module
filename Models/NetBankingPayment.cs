namespace PaymentGatewaySystem.Models
{
    // Represents a payment made through internet banking.
    public class NetBankingPayment : PaymentBase
    {
        private string bankName;

        public string BankName
        {
            get { return bankName; }
            set { bankName = value; }
        }

        public override string PaymentType
        {
            get { return "Net Banking"; }
        }

        public NetBankingPayment(string sender, string receiver, double amount,
            string currency, double convertedAmount, string bankName)
            : base(sender, receiver, amount, currency, convertedAmount)
        {
            BankName = bankName;
        }

        public override void ShowPaymentDetails()
        {
            ShowCommonDetails();
            Console.WriteLine("Bank Name: " + BankName);
        }
    }
}
