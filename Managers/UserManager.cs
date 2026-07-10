using PaymentGatewaySystem.Models;
using PaymentGatewaySystem.Utilities;

namespace PaymentGatewaySystem.Managers
{
    // Handles user registration and login.
    public class UserManager
    {
        private List<User> users;
        private Dictionary<string, User> usersByUsername;
        private Dictionary<string, int> loginAttempts;
        private LoginLogger loginLogger;
        private string lastLoginMessage;

        public List<User> Users
        {
            get { return users; }
            set { users = value; }
        }

        public Dictionary<string, User> UsersByUsername
        {
            get { return usersByUsername; }
            set { usersByUsername = value; }
        }

        public Dictionary<string, int> LoginAttempts
        {
            get { return loginAttempts; }
            set { loginAttempts = value; }
        }

        public LoginLogger LoginLogger
        {
            get { return loginLogger; }
            set { loginLogger = value; }
        }

        public string LastLoginMessage
        {
            get { return lastLoginMessage; }
            set { lastLoginMessage = value; }
        }

        public UserManager()
        {
            Users = new List<User>();
            UsersByUsername = new Dictionary<string, User>();
            LoginAttempts = new Dictionary<string, int>();
            LoginLogger = new LoginLogger();
            LastLoginMessage = "";
        }

        public bool RegisterUser(User user)
        {
            if (UsersByUsername.ContainsKey(user.Username))
            {
                LoginLogger.WriteRegistration(user.Username, false);
                return false;
            }

            Users.Add(user);
            UsersByUsername.Add(user.Username, user);
            LoginLogger.WriteRegistration(user.Username, true);
            return true;
        }

        public User LoginUser(string username, string password)
        {
            if (LoginAttempts.ContainsKey(username) == false)
            {
                LoginAttempts.Add(username, 0);
            }

            if (UsersByUsername.ContainsKey(username))
            {
                User user = UsersByUsername[username];

                if (user.Password == password)
                {
                    LastLoginMessage = "Login successful.";
                    LoginLogger.WriteLoginAttempt(username, "SUCCESS", LoginAttempts[username]);
                    LoginAttempts[username] = 0;
                    return user;
                }

                LoginAttempts[username] = LoginAttempts[username] + 1;
                LastLoginMessage = "Invalid password. Attempt " + LoginAttempts[username] + ".";
                LoginLogger.WriteLoginAttempt(username, "INVALID PASSWORD", LoginAttempts[username]);
                return null;
            }

            LoginAttempts[username] = LoginAttempts[username] + 1;
            LastLoginMessage = "Username does not exist. Attempt " + LoginAttempts[username] + ".";
            LoginLogger.WriteLoginAttempt(username, "USERNAME NOT FOUND", LoginAttempts[username]);
            return null;
        }
    }
}
