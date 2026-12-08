using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class ManageDonations : Form
    {
        public ManageDonations()
        {
            InitializeComponent();
        }

        private void btnRecordDonation_Click(object sender, EventArgs e)
        {
            RecordDonation recordDonation = new RecordDonation();
            this.Hide();
            recordDonation.ShowDialog();
            this.Show();
        }

        private void btnViewDonations_Click(object sender, EventArgs e)
        {
            ViewDonations viewDonations = new ViewDonations();
            this.Hide();
            viewDonations.ShowDialog();
            this.Show();
        }

        private void btnDonationHistory_Click(object sender, EventArgs e)
        {
            ViewDonations viewDonations = new ViewDonations();
            this.Hide();
            viewDonations.ShowDialog();
            this.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
