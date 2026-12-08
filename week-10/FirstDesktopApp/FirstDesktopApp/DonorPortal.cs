using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class DonorPortal : Form
    {
        public DonorPortal()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDonorLogin_Click(object sender, EventArgs e)
        {
            DonorLogin donorLogin = new DonorLogin();
            this.Hide();
            donorLogin.ShowDialog();
            this.Show();
        }

        private void btnDonorRegister_Click(object sender, EventArgs e)
        {
            DonorRegister donorRegister = new DonorRegister();
            this.Hide();
            donorRegister.ShowDialog();
            this.Show();
        }
    }
}
