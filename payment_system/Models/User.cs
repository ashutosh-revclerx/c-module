namespace PaymentSystem.Models;

public class User
{
    private string password;

    public User(string name, string email, string phone, string password)
    {
        Name = name;
        Email = email;
        Phone = phone;
        this.password = password;
    }

    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }

    public bool VerifyPassword(string passwordToCheck)
    {
        return password == passwordToCheck;
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        if (!VerifyPassword(oldPassword))
        {
            throw new InvalidOperationException("Old password is incorrect.");
        }

        password = newPassword;
    }
}
