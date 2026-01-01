using System;

namespace VulnerableDotNetApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Vulnerable .NET App ===");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            AuthService authService = new AuthService();
            bool loggedIn = authService.Login(username, password);

            if (!loggedIn)
            {
                Console.WriteLine("Authentication failed");
                return;
            }

            Console.WriteLine("Authentication successful");

            DatabaseHelper db = new DatabaseHelper();
            db.GetUserByName(username);

            Console.Write("Enter file name to read: ");
            string fileName = Console.ReadLine();

            FileService.ReadFile(fileName);
        }
    }
}
