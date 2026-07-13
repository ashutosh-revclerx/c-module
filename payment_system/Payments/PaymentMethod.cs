namespace PaymentSystem.Payments;

public abstract class PaymentMethod : IPaymentMethod
{
    protected PaymentMethod(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public bool Process(decimal amount, string currency)
    {
        if (amount <= 0)
        {
            return false;
        }

        return Pay(amount, currency);
    }

    protected abstract bool Pay(decimal amount, string currency);
}
