using System.Globalization;

namespace PaymentSystem.Validation;

public class Validation : BaseValidation
{
    private readonly HashSet<string> currencies = new(StringComparer.OrdinalIgnoreCase)
    {
        "INR",
        "USD",
        "EUR",
        "GBP"
    };

    public override bool isString(string value)
    {
        return !isEmpty(value) && Match(value.Trim(), @"^[A-Za-z ]+$");
    }

    public override bool isNumber(string value)
    {
        return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
    }

    public bool isNumber(int value)
    {
        return value >= 0;
    }

    public bool isNumber(decimal value)
    {
        return value >= 0;
    }

    public override bool isEmail(string value)
    {
        return !isEmpty(value) && Match(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    public override bool isEmpty(string value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public override bool isDate(string value)
    {
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    public bool isDate(DateTime value)
    {
        return value != default;
    }

    public override bool isCurrency(string value)
    {
        return !isEmpty(value) && currencies.Contains(value.Trim());
    }

    public override bool isPhone(string value)
    {
        return !isEmpty(value) && Match(value.Trim(), @"^[6-9]\d{9}$");
    }

    public override bool maxRange(decimal value, decimal max)
    {
        return value <= max;
    }

    public bool maxRange(string value, int maxLength)
    {
        return !isEmpty(value) && value.Trim().Length <= maxLength;
    }

    public override bool minRange(decimal value, decimal min)
    {
        return value >= min;
    }

    public bool minRange(string value, int minLength)
    {
        return !isEmpty(value) && value.Trim().Length >= minLength;
    }

    public override bool isSpecial(string value)
    {
        return !isEmpty(value) && Match(value, @"[^A-Za-z0-9]");
    }
}
