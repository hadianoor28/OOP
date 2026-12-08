using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace DMS.Donation
{
    public class DonationRepository
    {
        public readonly string DbConnection = "Server=.\\SQLEXPRESS;Database=DonorManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";


        // Add New Donation
        public bool AddDonation(DonationModel donation)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Donations (DonorID, Amount, DonationType, DonationDate) VALUES (@DonorID, @Amount, @DonationType, @DonationDate)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@DonorID", donation.DonorID);
                cmd.Parameters.AddWithValue("@Amount", donation.Amount);
                cmd.Parameters.AddWithValue("@DonationType", donation.DonationType);
                cmd.Parameters.AddWithValue("@DonationDate", donation.DonationDate);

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


        // Get All Donations
        public List<DonationModel> GetAllDonations()
        {
            List<DonationModel> donations = new List<DonationModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Donations ORDER BY DonationID ASC";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int donationId = Convert.ToInt32(reader["DonationID"]);
                    int donorId = Convert.ToInt32(reader["DonorID"]);
                    decimal amount = Convert.ToDecimal(reader["Amount"]);
                    string type = reader["DonationType"].ToString();
                    DateTime date = Convert.ToDateTime(reader["DonationDate"]);

                    DonationModel donation = new DonationModel(donationId, donorId, amount, type, date);

                    donations.Add(donation);
                }

                reader.Close();
            }

            return donations;
        }


        // Get Donation History of One Donor
        public List<DonationModel> GetDonorDonations(int id)
        {
            List<DonationModel> history = new List<DonationModel>();

            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Donations WHERE DonorID = @Id ORDER BY DonationID ASC";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int donationId = Convert.ToInt32(reader["DonationID"]);
                    int donorId = Convert.ToInt32(reader["DonorID"]);
                    decimal amount = Convert.ToDecimal(reader["Amount"]);
                    string type = reader["DonationType"].ToString();
                    DateTime date = Convert.ToDateTime(reader["DonationDate"]);

                    DonationModel donation = new DonationModel(donationId, donorId, amount, type, date);

                    history.Add(donation);
                }

                reader.Close();
            }

            return history;
        }
    }
}