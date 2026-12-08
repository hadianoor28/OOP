using System;

namespace DMS.Donation
{
    public class DonationModel
    {
        // Donation Information
        public int DonationID { get; set; }
        public int DonorID { get; set; }
        public decimal Amount { get; set; }
        public string DonationType { get; set; }
        public DateTime DonationDate { get; set; }

        // Default Constructor
        public DonationModel()
        {
        }

        // Parameterized Constructor
        public DonationModel(int donationId, int donorId,
                             decimal amount, string type, DateTime date)
        {
            DonationID = donationId;
            DonorID = donorId;
            Amount = amount;
            DonationType = type;
            DonationDate = date;
        }
    }
}