using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class AdminPortal : Form
    {
        public AdminPortal()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pnlAdminSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            this.Hide();
            adminLogin.ShowDialog();
            this.Show();
        }

        private void btnRegisterAdmin_Click(object sender, EventArgs e)
        {
            AdminRegister adminRegister = new AdminRegister();
            this.Hide();
            adminRegister.ShowDialog();
            this.Show();
        }
    }
}
