namespace PaymentSystem.Payments;

public class UpiPayment : PaymentMethod
{
    private readonly string upiId;

    public UpiPayment(string upiId)
        : base("UPI")
    {
        this.upiId = upiId;
    }

    protected override bool Pay(decimal amount, string currency)
    {
        return upiId.Contains('@');
    }
}
