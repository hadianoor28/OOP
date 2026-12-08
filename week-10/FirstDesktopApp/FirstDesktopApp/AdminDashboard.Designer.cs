namespace FirstDesktopApp
{
    partial class AdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblVersion = new Label();
            btnLogout = new Button();
            btnDashboard = new Button();
            pnlDivider = new Panel();
            lblSubtitle = new Label();
            lblLogo = new Label();
            btnManageDonations = new Button();
            lblTagline = new Label();
            lblHeading = new Label();
            btnManageDonors = new Button();
            lblInstruction = new Label();
            lblWelcome = new Label();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(23, 33, 51);
            pnlSidebar.Controls.Add(lblVersion);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(pnlDivider);
            pnlSidebar.Controls.Add(lblSubtitle);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(248, 553);
            pnlSidebar.TabIndex = 12;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.Transparent;
            lblVersion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = Color.FromArgb(183, 191, 205);
            lblVersion.Location = new Point(28, 513);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(80, 20);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "Version 1.0";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(84, 28, 48);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(28, 464);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(191, 46);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(48, 61, 82);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(28, 218);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(191, 52);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(67, 80, 102);
            pnlDivider.Location = new Point(28, 190);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(191, 2);
            pnlDivider.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(183, 191, 205);
            lblSubtitle.Location = new Point(28, 115);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(204, 58);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Admin Panel";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 31.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(28, 34);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(164, 62);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "dms.";
            // 
            // btnManageDonations
            // 
            btnManageDonations.BackColor = Color.FromArgb(84, 28, 48);
            btnManageDonations.Cursor = Cursors.Hand;
            btnManageDonations.FlatAppearance.BorderSize = 0;
            btnManageDonations.FlatStyle = FlatStyle.Flat;
            btnManageDonations.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageDonations.ForeColor = Color.White;
            btnManageDonations.Location = new Point(600, 290);
            btnManageDonations.Name = "btnManageDonations";
            btnManageDonations.Size = new Size(280, 145);
            btnManageDonations.TabIndex = 11;
            btnManageDonations.Text = "Manage Donations";
            btnManageDonations.UseVisualStyleBackColor = false;
            btnManageDonations.Click += btnManageDonations_Click;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = Color.Transparent;
            lblTagline.ForeColor = Color.FromArgb(104, 113, 130);
            lblTagline.Location = new Point(270, 160);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(249, 23);
            lblTagline.TabIndex = 10;
            lblTagline.Text = "Manage donors and donations.";
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Georgia", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(23, 33, 51);
            lblHeading.Location = new Point(260, 90);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(765, 75);
            lblHeading.TabIndex = 9;
            lblHeading.Text = "Welcome, Admin.";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnManageDonors
            // 
            btnManageDonors.BackColor = Color.FromArgb(23, 33, 51);
            btnManageDonors.Cursor = Cursors.Hand;
            btnManageDonors.FlatAppearance.BorderSize = 0;
            btnManageDonors.FlatStyle = FlatStyle.Flat;
            btnManageDonors.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageDonors.ForeColor = Color.White;
            btnManageDonors.Location = new Point(290, 290);
            btnManageDonors.Name = "btnManageDonors";
            btnManageDonors.Size = new Size(280, 145);
            btnManageDonors.TabIndex = 8;
            btnManageDonors.Text = "Manage Donors";
            btnManageDonors.UseVisualStyleBackColor = false;
            btnManageDonors.Click += btnManageDonors_Click;
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.FromArgb(23, 33, 51);
            lblInstruction.Location = new Point(270, 230);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(239, 25);
            lblInstruction.TabIndex = 14;
            lblInstruction.Text = "Select an option to continue.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(84, 28, 48);
            lblWelcome.Location = new Point(270, 60);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(172, 23);
            lblWelcome.TabIndex = 13;
            lblWelcome.Text = "A D M I N  P A N E L";
            // 
            // AdminDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(pnlSidebar);
            Controls.Add(btnManageDonations);
            Controls.Add(lblTagline);
            Controls.Add(lblHeading);
            Controls.Add(btnManageDonors);
            Controls.Add(lblInstruction);
            Controls.Add(lblWelcome);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            Load += AdminDashboard_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblVersion;
        private Button btnLogout;
        private Button btnDashboard;
        private Panel pnlDivider;
        private Label lblSubtitle;
        private Label lblLogo;
        private Button btnManageDonations;
        private Label lblTagline;
        private Label lblHeading;
        private Button btnManageDonors;
        private Label lblInstruction;
        private Label lblWelcome;
    }
}