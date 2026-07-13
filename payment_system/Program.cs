using PaymentSystem.Models;
using PaymentSystem.Payments;
using PaymentSystem.Services;
using PaymentSystem.Validation;

var validation = new Validation();
var users = new UserRepository();
var authentication = new AuthenticationService(users, validation);
var currencyConverter = new CurrencyConverter();
var gateway = new PaymentGateway(currencyConverter);

Console.WriteLine("=== Payment Gateway System ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Register");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Exit");
    Console.Write("Choose option: ");

    string option = Console.ReadLine() ?? string.Empty;

    switch (option)
    {
        case "1":
            Register(authentication, validation);
            break;
        case "2":
            User? user = Login(authentication, validation);
            if (user is not null)
            {
                StartPayment(user, gateway, currencyConverter, validation);
            }
            break;
        case "3":
            Console.WriteLine("Thank you for using the payment gateway.");
            return;
        default:
            Console.WriteLine("Invalid option. Please choose 1, 2, or 3.");
            break;
    }
}

static void Register(AuthenticationService authentication, Validation validation)
{
    Console.WriteLine();
    Console.WriteLine("--- Register User ---");

    string name = ReadValidInput(
        "Full name: ",
        value => validation.isString(value),
        "Invalid name. Name should contain only letters and spaces.");

    string email = ReadValidInput(
        "Email: ",
        value => validation.isEmail(value) && !authentication.IsEmailRegistered(value),
        "Invalid email or email is already registered.");

    string phone = ReadValidInput(
        "Phone: ",
        value => validation.isPhone(value),
        "Invalid phone. Enter a 10 digit Indian mobile number starting with 6, 7, 8, or 9.");

    string password = ReadValidInput(
        "Password: ",
        value => validation.minRange(value, 6) && validation.isSpecial(value),
        "Invalid password. Password must be at least 6 characters and contain a special character.");

    OperationResult result = authentication.Register(name, email, phone, password);
    Console.WriteLine(result.Message);
}

static User? Login(AuthenticationService authentication, Validation validation)
{
    Console.WriteLine();
    Console.WriteLine("--- Login ---");

    string email = ReadValidInput(
        "Email: ",
        value => validation.isEmail(value),
        "Invalid email format.");

    string password = ReadValidInput(
        "Password: ",
        value => !validation.isEmpty(value),
        "Password cannot be empty.");

    OperationResult<User> result = authentication.Login(email, password);
    Console.WriteLine(result.Message);
    return result.Value;
}

static void StartPayment(
    User user,
    PaymentGateway gateway,
    CurrencyConverter currencyConverter,
    Validation validation)
{
    Console.WriteLine();
    Console.WriteLine($"Welcome, {user.Name}!");
    currencyConverter.ShowSupportedCurrencies();

    string fromCurrency = ReadValidInput(
        "From currency: ",
        value => validation.isCurrency(value),
        "Invalid currency. Supported currencies are INR, USD, EUR, and GBP.",
        value => value.Trim().ToUpperInvariant());

    string toCurrency = ReadValidInput(
        "To currency: ",
        value => validation.isCurrency(value),
        "Invalid currency. Supported currencies are INR, USD, EUR, and GBP.",
        value => value.Trim().ToUpperInvariant());

    string amountInput = ReadValidInput(
        "Amount: ",
        value => validation.isNumber(value) && decimal.TryParse(value, out decimal amountValue) && validation.minRange(amountValue, 1),
        "Invalid amount. Amount must be a number greater than or equal to 1.");

    decimal amount = decimal.Parse(amountInput);

    IPaymentMethod paymentMethod = SelectPaymentMethod(validation);
    PaymentTransaction transaction = gateway.Pay(user, paymentMethod, amount, fromCurrency, toCurrency);

    Console.WriteLine();
    Console.WriteLine("--- Payment Receipt ---");
    Console.WriteLine($"Transaction Id : {transaction.TransactionId}");
    Console.WriteLine($"Customer       : {transaction.User.Name}");
    Console.WriteLine($"Paid Amount    : {transaction.Amount} {transaction.FromCurrency}");
    Console.WriteLine($"Converted      : {transaction.ConvertedAmount:F2} {transaction.ToCurrency}");
    Console.WriteLine($"Method         : {transaction.PaymentMethodName}");
    Console.WriteLine($"Status         : {transaction.Status}");
    Console.WriteLine($"Date           : {transaction.CreatedAt:dd-MM-yyyy HH:mm:ss}");
}

static IPaymentMethod SelectPaymentMethod(Validation validation)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("Select payment method:");
        Console.WriteLine("1. Credit Card");
        Console.WriteLine("2. UPI");
        Console.Write("Choose option: ");

        string option = Console.ReadLine() ?? string.Empty;

        if (option == "1")
        {
            string cardNumber = ReadValidInput(
                "Card number: ",
                value => validation.isNumber(value) && validation.minRange(value, 12) && validation.maxRange(value, 16),
                "Invalid card number. Enter 12 to 16 digits.");

            string cvv = ReadValidInput(
                "CVV: ",
                value => validation.isNumber(value) && validation.minRange(value, 3) && validation.maxRange(value, 4),
                "Invalid CVV. Enter 3 or 4 digits.");

            return new CreditCardPayment(cardNumber, cvv);
        }
        else if (option == "2")
        {
            string upiId = ReadValidInput(
                "UPI Id: ",
                value => !validation.isEmpty(value) && value.Contains('@'),
                "Invalid UPI Id. Example: name@upi");

            return new UpiPayment(upiId);
        }
        else
        {
            Console.WriteLine("Invalid option. Please choose 1 or 2.");
        }
    }
}

static string ReadValidInput(
    string prompt,
    Func<string, bool> isValid,
    string errorMessage,
    Func<string, string>? normalize = null)
{
    while (true)
    {
        Console.Write(prompt);
        string value = Console.ReadLine() ?? string.Empty;
        value = normalize is null ? value.Trim() : normalize(value);

        if (isValid(value))
        {
            return value;
        }

        Console.WriteLine(errorMessage);
    }
}
