using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DMS.Admin;

namespace FirstDesktopApp
{
    public partial class AdminRegister : Form
    {
        AdminService service = new AdminService();
        public AdminRegister()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            bool result = service.RegisterAdmin(username, password);

            if (result == true)
            {
                MessageBox.Show("Admin Registered Successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration Failed!");
            }
        }
    }
}
