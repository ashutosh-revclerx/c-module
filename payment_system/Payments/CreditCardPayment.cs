namespace PaymentSystem.Payments;

public class CreditCardPayment : PaymentMethod
{
    private readonly string cardNumber;
    private readonly string cvv;

    public CreditCardPayment(string cardNumber, string cvv)
        : base("Credit Card")
    {
        this.cardNumber = cardNumber;
        this.cvv = cvv;
    }

    protected override bool Pay(decimal amount, string currency)
    {
        return cardNumber.Length is >= 12 and <= 16 && cvv.Length is >= 3 and <= 4;
    }
}
