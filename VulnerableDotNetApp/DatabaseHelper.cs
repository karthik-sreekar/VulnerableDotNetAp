using System.Data.SqlClient;

namespace VulnerableDotNetApp
{
    public class DatabaseHelper
    {
        private string connectionString =
            "Server=localhost;Database=TestDb;User Id=sa;Password=Password123;";

        public void GetUserByName(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE Username = '" + username + "'";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                command.ExecuteReader();
            }
        }
    }
}
