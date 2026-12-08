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



    public partial class UpdateDonor : Form
    {
        DonorService service = new DonorService();

        public DonorModel donor;

        public UpdateDonor()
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

        private void pnlUpdateDonor_Paint(object sender, PaintEventArgs e)
        {
            lblIDValue.Text = donor.DonorID.ToString();
            txtName.Text = donor.Name;
            txtAge.Text = donor.Age.ToString();
            cmbBloodGroup.Text = donor.BloodGroup;
            txtContact.Text = donor.Contact;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            int age = Convert.ToInt32(txtAge.Text);
            string blood = cmbBloodGroup.Text;
            string contact = txtContact.Text;

            bool result = service.UpdateDonor(donor.DonorID, name, age, blood, contact);

            if (result == true)
            {
                MessageBox.Show("Donor Updated Successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Update Failed!");
            }
        }
    }
}
