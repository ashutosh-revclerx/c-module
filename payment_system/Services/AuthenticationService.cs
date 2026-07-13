using PaymentSystem.Models;
using InputValidation = PaymentSystem.Validation.Validation;

namespace PaymentSystem.Services;

public class AuthenticationService
{
    private readonly UserRepository users;
    private readonly InputValidation validation;

    public AuthenticationService(UserRepository users, InputValidation validation)
    {
        this.users = users;
        this.validation = validation;
    }

    public bool IsEmailRegistered(string email)
    {
        return users.ExistsByEmail(email);
    }

    public OperationResult Register(string name, string email, string phone, string password)
    {
        if (validation.isEmpty(name) || !validation.isString(name))
        {
            return new OperationResult(false, "Name is required and should contain only letters.");
        }

        if (!validation.isEmail(email))
        {
            return new OperationResult(false, "Invalid email address.");
        }

        if (!validation.isPhone(phone))
        {
            return new OperationResult(false, "Invalid phone number.");
        }

        if (validation.isEmpty(password) || !validation.minRange(password, 6) || !validation.isSpecial(password))
        {
            return new OperationResult(false, "Password must be at least 6 characters and contain a special character.");
        }

        if (users.ExistsByEmail(email))
        {
            return new OperationResult(false, "Email is already registered.");
        }

        users.Add(new User(name.Trim(), email.Trim(), phone.Trim(), password));
        return new OperationResult(true, "Registration successful.");
    }

    public OperationResult<User> Login(string email, string password)
    {
        User? user = users.FindByEmail(email);

        if (user is null || !user.VerifyPassword(password))
        {
            return new OperationResult<User>(false, "Invalid email or password.", null);
        }

        return new OperationResult<User>(true, "Login successful.", user);
    }
}
