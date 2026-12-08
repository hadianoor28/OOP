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
    public partial class AdminDashboard : Form
    {
        
        public AdminDashboard()
        {
            InitializeComponent();
            
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnManageDonors_Click(object sender, EventArgs e)
        {
            ManageDonors manageDonors = new ManageDonors();
            this.Hide();
            manageDonors.ShowDialog();
            this.Show();

        }

        private void btnManageDonations_Click(object sender, EventArgs e)
        {
            ManageDonations manageDonations = new ManageDonations();
            this.Hide();
            manageDonations.ShowDialog();
            this.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
