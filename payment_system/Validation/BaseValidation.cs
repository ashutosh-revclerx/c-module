using System.Text.RegularExpressions;

namespace PaymentSystem.Validation;

public abstract class BaseValidation
{
    protected bool Match(string value, string pattern)
    {
        return Regex.IsMatch(value, pattern);
    }

    public abstract bool isString(string value);
    public abstract bool isNumber(string value);
    public abstract bool isEmail(string value);
    public abstract bool isEmpty(string value);
    public abstract bool isDate(string value);
    public abstract bool isCurrency(string value);
    public abstract bool isPhone(string value);
    public abstract bool maxRange(decimal value, decimal max);
    public abstract bool minRange(decimal value, decimal min);
    public abstract bool isSpecial(string value);
}
