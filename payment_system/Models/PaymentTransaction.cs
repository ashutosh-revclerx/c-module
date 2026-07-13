namespace PaymentSystem.Models;

public class PaymentTransaction
{
    public PaymentTransaction(
        User user,
        decimal amount,
        decimal convertedAmount,
        string fromCurrency,
        string toCurrency,
        string paymentMethodName,
        string status)
    {
        TransactionId = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
        User = user;
        Amount = amount;
        ConvertedAmount = convertedAmount;
        FromCurrency = fromCurrency;
        ToCurrency = toCurrency;
        PaymentMethodName = paymentMethodName;
        Status = status;
        CreatedAt = DateTime.Now;
    }

    public string TransactionId { get; }
    public User User { get; }
    public decimal Amount { get; }
    public decimal ConvertedAmount { get; }
    public string FromCurrency { get; }
    public string ToCurrency { get; }
    public string PaymentMethodName { get; }
    public string Status { get; }
    public DateTime CreatedAt { get; }
}
