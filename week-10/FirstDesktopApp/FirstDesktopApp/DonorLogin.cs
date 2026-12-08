using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DMS.Donor;

namespace FirstDesktopApp
{
    public partial class DonorLogin : Form
    {
       
        DonorService service = new DonorService();
        public DonorLogin()
        {
            InitializeComponent();
        }

        private void lblPortal_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string contact = txtContact.Text;
            string password = txtPassword.Text;

            DonorModel donor = service.Login(contact, password);

            if (donor != null)
            {
                MessageBox.Show("Login Successful!");

                DonorDashboard dashboard = new DonorDashboard(donor);
                this.Hide();
                dashboard.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Login Failed!");
            }
        }
    }
}
