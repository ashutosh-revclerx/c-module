using PaymentGatewaySystem.Models;
using PaymentGatewaySystem.Utilities;

namespace PaymentGatewaySystem.Managers
{
    // Creates, stores, converts, and displays payments.
    public class PaymentManager
    {
        private List<PaymentBase> payments;
        private LoginLogger paymentLogger;

        public List<PaymentBase> Payments
        {
            get { return payments; }
            set { payments = value; }
        }

        public PaymentManager()
        {
            Payments = new List<PaymentBase>();
            paymentLogger = new LoginLogger();
        }

        public void AddPayment(PaymentBase payment)
        {
            Payments.Add(payment);
            paymentLogger.WritePayment(payment.Sender, payment.Receiver, payment.Amount,
                payment.Currency, payment.ConvertedAmount, payment.PaymentType);
        }

        public double ConvertToInr(double amount, string currency)
        {
            double rate;

            switch (currency)
            {
                case "USD":
                    rate = 83.00;
                    break;
                case "AUD":
                    rate = 55.00;
                    break;
                case "CAD":
                    rate = 61.00;
                    break;
                default:
                    rate = 1.00;
                    break;
            }

            return amount * rate;
        }

        // Displays every payment. This is the first overloaded method.
        public void ViewPayments()
        {
            if (Payments.Count == 0)
            {
                Console.WriteLine("No payments are available.");
                return;
            }

            foreach (PaymentBase payment in Payments)
            {
                Console.WriteLine("------------------------------");
                payment.ShowPaymentDetails();
            }
        }

        // Displays one sender's payments. This is the second overloaded method.
        public void ViewPayments(string sender)
        {
            bool paymentFound = false;

            foreach (PaymentBase payment in Payments)
            {
                if (payment.Sender == sender)
                {
                    Console.WriteLine("------------------------------");
                    payment.ShowPaymentDetails();
                    paymentFound = true;
                }
            }

            if (paymentFound == false)
            {
                Console.WriteLine("You have not sent any payments.");
            }
        }
    }
}
