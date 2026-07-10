namespace PaymentGatewaySystem.Models
{
    // Stores the registration details of one user.
    public class User
    {
        private string name;
        private string username;
        private string password;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public User(string name, string username, string password)
        {
            Name = name;
            Username = username;
            Password = password;
        }
    }
}
