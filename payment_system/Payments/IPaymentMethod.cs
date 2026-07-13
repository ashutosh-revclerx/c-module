namespace PaymentSystem.Payments;

public interface IPaymentMethod
{
    string Name { get; }
    bool Process(decimal amount, string currency);
}
