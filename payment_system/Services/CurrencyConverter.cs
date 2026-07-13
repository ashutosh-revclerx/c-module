
namespace PaymentSystem.Services;

public class CurrencyConverter
{
    private readonly Dictionary<string, decimal> ratesInInr = new(StringComparer.OrdinalIgnoreCase)
    {
        ["INR"] = 1m,
        ["USD"] = 83m,
        ["EUR"] = 90m,
        ["GBP"] = 105m
    };

    public decimal Convert(decimal amount, string fromCurrency, string toCurrency)
    {
        decimal amountInInr = amount * ratesInInr[fromCurrency];
        return amountInInr / ratesInInr[toCurrency];
    }

    public bool IsSupported(string currency)
    {
        return ratesInInr.ContainsKey(currency);
    }

    public void ShowSupportedCurrencies()
    {
        Console.WriteLine("Supported currencies: INR, USD, EUR, GBP");
    }
}
