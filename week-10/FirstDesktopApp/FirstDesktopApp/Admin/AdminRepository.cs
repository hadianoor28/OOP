using System;
using Microsoft.Data.SqlClient;
namespace DMS.Admin
{
    public class AdminRepository
    {
        public readonly string DbConnection = "Server=.\\SQLEXPRESS;Database=DonorManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";


        // Check if Admin is Registered
        public bool AdminExists()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Admins";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                bool exists = reader.Read();

                reader.Close();

                return exists;
            }
        }


        // Save Admin Information
        public bool SaveAdmin(AdminModel newAdmin)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Admins (Username, Password) VALUES (@Username, @Password)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Username", newAdmin.Username);
                cmd.Parameters.AddWithValue("@Password", newAdmin.Password);

                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }


        // Get Admin Information
        public AdminModel GetAdmin()
        {
            AdminModel admin = null;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Admins";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string username = reader["Username"].ToString();
                    string password = reader["Password"].ToString();

                    admin = new AdminModel(username, password);
                }

                reader.Close();
            }

            return admin;
        }
    }
}