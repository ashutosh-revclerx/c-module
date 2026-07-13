using PaymentSystem.Models;

namespace PaymentSystem.Services;

public class UserRepository
{
    private readonly List<User> users = [];

    public bool ExistsByEmail(string email)
    {
        return users.Any(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public void Add(User user)
    {
        users.Add(user);
    }

    public User? FindByEmail(string email)
    {
        return users.FirstOrDefault(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }
}
