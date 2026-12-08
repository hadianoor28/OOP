using DMS.Donor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class DonorDashboard : Form
    {
        DonorService service = new DonorService();
        DonorModel donor;
        public DonorDashboard(DonorModel loggedInDonor)
        {
            InitializeComponent();
            donor = loggedInDonor;

            lblWelcome.Text = "Welcome, " + donor.Name;
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Donor ID: " + donor.DonorID +
                            "\nName: " + donor.Name +
                            "\nAge: " + donor.Age +
                            "\nBlood Group: " + donor.BloodGroup +
                            "\nContact: " + donor.Contact);
        }

        private void btnBloodGroups_Click(object sender, EventArgs e)
        {
            List<DonorModel> donors = service.GetAllDonors();
            List<string> groups = new List<string>();

            string message = "";

            foreach (DonorModel d in donors)
            {
                if (!groups.Contains(d.BloodGroup))
                {
                    groups.Add(d.BloodGroup);
                    message = message + d.BloodGroup + "\n";
                }
            }

            
           
                MessageBox.Show(message);
            
        }

        private void btnMyHistory_Click(object sender, EventArgs e)
        {
            ViewDonations history = new ViewDonations();

            history.donorId = donor.DonorID;

            this.Hide();
            history.ShowDialog();
            this.Show();
        }
    }
}
