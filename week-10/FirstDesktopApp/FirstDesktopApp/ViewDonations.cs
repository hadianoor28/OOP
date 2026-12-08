using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DMS.Donation;
using DMS.Donor;

namespace FirstDesktopApp
{
    public partial class ViewDonations : Form
    {
        DonorService donorService = new DonorService();
        DonationService service;
        public int donorId = 0;
        public ViewDonations()
        {
            InitializeComponent();

            service = new DonationService(donorService);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViewDonations_Load(object sender, EventArgs e)
        {
            dgvDonations.AutoGenerateColumns = true;

            if (donorId == 0)
            {
                dgvDonations.DataSource = service.ViewDonations();
            }
            else
            {
                dgvDonations.DataSource = service.GetDonorDonations(donorId);

                txtDonorID.Hide();
                lblDonorID.Hide();
                btnSearchHistory.Hide();
                btnViewAll.Hide();
            }
        
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            dgvDonations.DataSource = service.ViewDonations();
        }

        private void btnSearchHistory_Click(object sender, EventArgs e)
        {
            

            int id = Convert.ToInt32(txtDonorID.Text);

            dgvDonations.DataSource = service.GetDonorDonations(id);
        }
    }
}
