namespace VulnerableDotNetApp
{
    public class AuthService
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        public bool Login(string username, string password)
        {
            if (username == AdminUsername && password == AdminPassword)
            {
                return true;
            }

            return false;
        }
    }
}
