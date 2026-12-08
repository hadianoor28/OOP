using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DMS.Donor;
using DMS.Donation;

namespace FirstDesktopApp
{
    public partial class RecordDonation : Form
    {
        DonorService donorService = new DonorService();
        DonationService service;
        DonorModel donor;
        public RecordDonation()
        {
            InitializeComponent();
            service = new DonationService(donorService);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbDonationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDonationType.Text == "Cash")
            {
                txtAmount.Enabled = true;
            }
            else
            {
                txtAmount.Clear();
                txtAmount.Enabled = false;
            }
        }

        private void btnFindDonor_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(txtDonorID.Text);

            donor = donorService.SearchDonor(id);

            if (donor != null)
            {
                lblNameValue.Text = donor.Name;
                lblBloodValue.Text = donor.BloodGroup;
            }
            else
            {
                lblNameValue.Text = "Not selected";
                lblBloodValue.Text = "Not selected";
                MessageBox.Show("Donor Not Found!");
            }
        }

        private void btnConfirmDonation_Click(object sender, EventArgs e)
        {



            //combo box check

            string type = cmbDonationType.Text;
            decimal amount = 0;

            if (type == "Cash")
            {
                amount = Convert.ToInt32(txtAmount.Text);
            }

            bool result = service.AddDonation(donor.DonorID, amount, type);

            if (result == true)
            {
                MessageBox.Show("Donation Recorded Successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Donation Failed!");
            }

        }
    }
}
