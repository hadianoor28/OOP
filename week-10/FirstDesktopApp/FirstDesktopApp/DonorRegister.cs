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
    public partial class DonorRegister : Form
    {
        DonorService service = new DonorService();
        public DonorRegister()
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            int age = Convert.ToInt32(txtAge.Text);
            string blood = cmbBloodGroup.Text;
            string contact = txtContact.Text;
            string password = txtPassword.Text;

            bool result = service.RegisterDonor(name, age, blood, contact, password);

            if (result == true)
            {
                MessageBox.Show("Donor Registered Successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration Failed!");
            }
        }
    }
}
