using DMS.Donor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class ManageDonors : Form
    {
        DonorService service = new DonorService();
        DonorRepository repository = new DonorRepository();


        public ManageDonors()
        {
            InitializeComponent();
            loaddata();
        }

        private void lblPortal_Click(object sender, EventArgs e)
        {

        }

        private void btnRegisterDonor_Click(object sender, EventArgs e)
        {
            DonorRegister donorRegister = new DonorRegister();
            this.Hide();
            donorRegister.ShowDialog();
            this.Show();

            loaddata();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            loaddata();

        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            dgvDonors.Rows.Clear();

            List<DonorModel> donors = service.SortDonorsByAge();

            foreach (DonorModel model in donors)
            {
                dgvDonors.Rows.Add(model.DonorID, model.Name, model.Age, model.BloodGroup, model.Contact);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtSearch.Text);

            DonorModel model = service.SearchDonor(id);

            dgvDonors.Rows.Clear();

            if (model != null)
            {
                
                dgvDonors.Rows.Add(model.DonorID, model.Name, model.Age, model.BloodGroup);
            }
            else
            {
                MessageBox.Show("Donor Not Found!");
            }
        }

        private void btnBloodGroups_Click(object sender, EventArgs e)
        {
            List<DonorModel> donors = service.GetAllDonors();

            string message = "";

            foreach (DonorModel d in donors)
            {
                message = message + d.Name + " - " + d.BloodGroup + "\n";
            }

            MessageBox.Show(message);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(dgvDonors.CurrentRow.Cells["DonorID"].Value);

            bool result = service.DeleteDonor(id);

            if (result == true)
            {
                MessageBox.Show("Donor Deleted Successfully!");

                // table refresh after delete....
                loaddata();

            }

            else
            {
                MessageBox.Show("Deletion Failed!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(dgvDonors.CurrentRow.Cells["DonorID"].Value);

            UpdateDonor update = new UpdateDonor();

            update.donor = service.SearchDonor(id);

            this.Hide();
            update.ShowDialog();
            this.Show();

            loaddata();


        }
        public void loaddata()
        {
            dgvDonors.Rows.Clear();
            List<DonorModel> models = service.GetAllDonors();
            foreach (DonorModel model in models)
            {
                dgvDonors.Rows.Add(model.DonorID, model.Name, model.Age, model.BloodGroup,model.Contact);
            }
        }

        private void dgvDonors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void ManageDonors_Load(object sender, EventArgs e)
        {

        }
    }
}
