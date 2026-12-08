using System;
using System.Collections.Generic;


using Microsoft.Data.SqlClient;

namespace DMS.Donor
{
    public class DonorRepository
    {
        public readonly string DbConnection = "Server=.\\SQLEXPRESS;Database=DonorManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";


        // Add New Donor
        public bool AddDonor(DonorModel donor)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Donors (Name, Age, BloodGroup, Contact, Password) VALUES (@Name, @Age, @BloodGroup, @Contact, @Password)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", donor.Name);
                cmd.Parameters.AddWithValue("@Age", donor.Age);
                cmd.Parameters.AddWithValue("@BloodGroup", donor.BloodGroup);
                cmd.Parameters.AddWithValue("@Contact", donor.Contact);
                cmd.Parameters.AddWithValue("@Password", donor.Password);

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


        // Delete Donor
        public bool DeleteDonor(int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Donors SET IsDeleted = 1 WHERE DonorID = @Id AND IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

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


        // Update Donor
        public bool UpdateDonor(DonorModel donor)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Donors SET Name = @Name, Age = @Age, BloodGroup = @BloodGroup, Contact = @Contact WHERE DonorID = @Id AND IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", donor.DonorID);
                cmd.Parameters.AddWithValue("@Name", donor.Name);
                cmd.Parameters.AddWithValue("@Age", donor.Age);
                cmd.Parameters.AddWithValue("@BloodGroup", donor.BloodGroup);
                cmd.Parameters.AddWithValue("@Contact", donor.Contact);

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


        // Get All Donors
        public List<DonorModel> GetAllDonors()
        {
            List<DonorModel> donors = new List<DonorModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["DonorID"]);
                    string name = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string blood = reader["BloodGroup"].ToString();
                    string contact = reader["Contact"].ToString();

                    DonorModel donor = new DonorModel(id, name, age, blood, contact, null);

                    donors.Add(donor);
                }

                reader.Close();
            }

            return donors;
        }


        // Sort Donors By Age
        public List<DonorModel> SortDonorsByAge()
        {
            List<DonorModel> donors = new List<DonorModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE IsDeleted = 0 ORDER BY Age ASC";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["DonorID"]);
                    string name = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string blood = reader["BloodGroup"].ToString();
                    string contact = reader["Contact"].ToString();

                    DonorModel donor = new DonorModel(id, name, age, blood, contact, null);

                    donors.Add(donor);
                }

                reader.Close();
            }

            return donors;
        }


        // Search Donor By ID
        public DonorModel SearchDonor(int id)
        {
            DonorModel donor = null;

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE DonorID = @Id AND IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int donorId = Convert.ToInt32(reader["DonorID"]);
                    string name = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string blood = reader["BloodGroup"].ToString();
                    string contact = reader["Contact"].ToString();

                    donor = new DonorModel(donorId, name, age, blood, contact, null);
                }

                reader.Close();
            }

            return donor;
        }


        // Check Duplicate Contact
        public bool ContactExists(string contact, int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT DonorID FROM Donors WHERE Contact = @Contact AND DonorID != @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Contact", contact);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                bool exists = reader.Read();

                reader.Close();

                return exists;
            }
        }


        // Single Filter Function
        public List<DonorModel> Filter(int choice, string word, int min, int max, string bloodgroup)
        {
            List<DonorModel> result = new List<DonorModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "";

                if (choice == 1)
                {
                    query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE Name LIKE @Word AND IsDeleted = 0";
                }
                else if (choice == 2)
                {
                    query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE Age BETWEEN @Min AND @Max AND IsDeleted = 0";
                }
                else if (choice == 3)
                {
                    query = "SELECT DonorID, Name, Age, BloodGroup, Contact FROM Donors WHERE BloodGroup = @BloodGroup AND IsDeleted = 0";
                }
                else
                {
                    return result;
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                if (choice == 1)
                {
                    cmd.Parameters.AddWithValue("@Word", "%" + word + "%");
                }
                else if (choice == 2)
                {
                    cmd.Parameters.AddWithValue("@Min", min);
                    cmd.Parameters.AddWithValue("@Max", max);
                }
                else if (choice == 3)
                {
                    cmd.Parameters.AddWithValue("@BloodGroup", bloodgroup);
                }

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["DonorID"]);
                    string name = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string blood = reader["BloodGroup"].ToString();
                    string contact = reader["Contact"].ToString();

                    DonorModel donor = new DonorModel(id, name, age, blood, contact, null);

                    result.Add(donor);
                }

                reader.Close();
            }

            return result;
        }


        // Donor Login
        public DonorModel Login(string contact, string password)
        {
            DonorModel donor = null;

            if (password == null || password == "")
            {
                return null;
            }

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Donors WHERE Contact = @Contact AND IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Contact", contact);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string savedPassword = reader["Password"].ToString();

                    if (savedPassword == password)
                    {
                        int id = Convert.ToInt32(reader["DonorID"]);
                        string name = reader["Name"].ToString();
                        int age = Convert.ToInt32(reader["Age"]);
                        string blood = reader["BloodGroup"].ToString();
                        string donorContact = reader["Contact"].ToString();

                        donor = new DonorModel(id, name, age, blood, donorContact, null);
                    }
                }

                reader.Close();
            }

            return donor;
        }
    }
}