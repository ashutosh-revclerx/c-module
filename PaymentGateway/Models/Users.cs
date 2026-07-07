using System;

namespace PaymentGateway.Models
{
    class User
    {
        // Private Data Members (Encapsulation)
        private string username;
        private string password;

        // Default Constructor
        public User()
        {
            username = "";
            password = "";
        }

        // Parameterized Constructor
        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        // Properties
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
    }
}