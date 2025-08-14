using System;

namespace Lab2
{
    internal class UserProfileExample
    {
        internal static void Run()
        {
            UserProfile u = new UserProfile();
            u.GetData();
            u.validate_email();
            u.validate_password();
            u.DisplayData();
        }
    }

    internal class UserProfile
    {
        internal string userName;
        internal string password;
        internal string email;

        internal void GetData()
        {
            Console.Write("Enter username: ");
            userName = Console.ReadLine();
            Console.Write("Enter password: ");
            password = Console.ReadLine();
            Console.Write("Enter email: ");
            email = Console.ReadLine();
        }

        internal void validate_email()
        {
            if (email.Contains("@"))
                Console.WriteLine("Valid email address");
            else
                Console.WriteLine("Invalid email address");
        }

        internal void validate_password()
        {
            if (password.Length >= 6)
                Console.WriteLine("Valid password");
            else
                Console.WriteLine("Password must be at least 6 characters");
        }

        internal void DisplayData()
        {
            Console.WriteLine($"\nUsername: {userName}");
            Console.WriteLine($"Password: {password}");
            Console.WriteLine($"Email: {email}");
        }
    }
}
