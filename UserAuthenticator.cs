using System;
using System.Data.SqlClient;

#pragma warning disable
namespace SedapMakanIOOP
{
    public class UserAuthenticator
    {
        private string connectionString;

        public UserAuthenticator(string dbConnectionString)
        {
            connectionString = dbConnectionString;
        }

        public string AuthenticateUser(string email, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Role FROM Users WHERE Email = @Email AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    conn.Open();
                    var role = cmd.ExecuteScalar();

                    if (role != null)
                    {
                        return role.ToString(); // Return role if login succeeds
                    }
                    else
                    {
                        return null; // Login failed
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Database error: " + ex.Message);
                }
            }
        }
    }
}
