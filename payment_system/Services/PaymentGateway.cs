using PaymentSystem.Models;
using PaymentSystem.Payments;

namespace PaymentSystem.Services;

public class PaymentGateway
{
    private readonly CurrencyConverter currencyConverter;

    public PaymentGateway(CurrencyConverter currencyConverter)
    {
        this.currencyConverter = currencyConverter;
    }

    public PaymentTransaction Pay(
        User user,
        IPaymentMethod paymentMethod,
        decimal amount,
        string fromCurrency,
        string toCurrency)
    {
        decimal convertedAmount = currencyConverter.Convert(amount, fromCurrency, toCurrency);
        bool isPaid = paymentMethod.Process(amount, fromCurrency);
        string status = isPaid ? "Success" : "Failed";

        return new PaymentTransaction(user, amount, convertedAmount, fromCurrency, toCurrency, paymentMethod.Name, status);
    }
}
