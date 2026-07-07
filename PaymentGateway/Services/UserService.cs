using System;
using System.Collections.Generic;
using PaymentGateway.Models;
using PaymentGateway.Helpers;

namespace PaymentGateway.Services
{
    class UserService
    {
        // List to store registered users
        private List<User> users = new List<User>();

        // Register User
        public void Register()
        {
            Console.WriteLine("\n----- Register -----");

            string username = Validation.ReadString("Enter Username : ");

            // Check if username already exists
            foreach (User user in users)
            {
                if (user.Username == username)
                {
                    Console.WriteLine("Username already exists.");
                    return;
                }
            }

            string password = Validation.ReadString("Enter Password : ");

            User newUser = new User(username, password);

            users.Add(newUser);

            Console.WriteLine("Registration Successful.");
        }

        // Login User
        public User Login()
        {
            Console.WriteLine("\n----- Login -----");

            string username = Validation.ReadString("Enter Username : ");
            string password = Validation.ReadString("Enter Password : ");

            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    Console.WriteLine("Login Successful.");
                    return user;
                }
            }

            Console.WriteLine("Invalid Username or Password.");
            return null;
        }
    }
}