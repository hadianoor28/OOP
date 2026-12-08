namespace FirstDesktopApp
{
    partial class DonorDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DonorDashboard));
            pnlHeader = new Panel();
            lblPortal = new Label();
            lblLogo = new Label();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            btnMyProfile = new Button();
            btnBloodGroups = new Button();
            btnMyHistory = new Button();
            btnLogout = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 33, 51);
            pnlHeader.Controls.Add(lblPortal);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(982, 80);
            pnlHeader.TabIndex = 7;
            // 
            // lblPortal
            // 
            lblPortal.AutoSize = true;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(782, 29);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(169, 28);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Donor Dashboard";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(30, 12);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(133, 51);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "dms.";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Georgia", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(23, 33, 51);
            lblWelcome.Location = new Point(42, 115);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(900, 60);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "Welcome Donor.";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Click += lblHeading_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(82, 102, 117);
            lblSubtitle.Location = new Point(42, 185);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(900, 30);
            lblSubtitle.TabIndex = 9;
            lblSubtitle.Text = "Manage your profile and donations.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMyProfile
            // 
            btnMyProfile.BackColor = Color.FromArgb(245, 245, 247);
            btnMyProfile.Cursor = Cursors.Hand;
            btnMyProfile.FlatAppearance.BorderSize = 0;
            btnMyProfile.FlatStyle = FlatStyle.Flat;
            btnMyProfile.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMyProfile.ForeColor = Color.FromArgb(23, 33, 51);
            btnMyProfile.Image = (Image)resources.GetObject("btnMyProfile.Image");
            btnMyProfile.Location = new Point(42, 250);
            btnMyProfile.Name = "btnMyProfile";
            btnMyProfile.Size = new Size(280, 165);
            btnMyProfile.TabIndex = 10;
            btnMyProfile.Text = "My Profile";
            btnMyProfile.TextImageRelation = TextImageRelation.ImageAboveText;
            btnMyProfile.UseVisualStyleBackColor = false;
            btnMyProfile.Click += btnMyProfile_Click;
            // 
            // btnBloodGroups
            // 
            btnBloodGroups.BackColor = Color.FromArgb(245, 245, 247);
            btnBloodGroups.Cursor = Cursors.Hand;
            btnBloodGroups.FlatAppearance.BorderSize = 0;
            btnBloodGroups.FlatStyle = FlatStyle.Flat;
            btnBloodGroups.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBloodGroups.ForeColor = Color.FromArgb(23, 33, 51);
            btnBloodGroups.Image = (Image)resources.GetObject("btnBloodGroups.Image");
            btnBloodGroups.Location = new Point(352, 250);
            btnBloodGroups.Name = "btnBloodGroups";
            btnBloodGroups.Size = new Size(280, 165);
            btnBloodGroups.TabIndex = 11;
            btnBloodGroups.Text = "Blood Groups";
            btnBloodGroups.TextImageRelation = TextImageRelation.ImageAboveText;
            btnBloodGroups.UseVisualStyleBackColor = false;
            btnBloodGroups.Click += btnBloodGroups_Click;
            // 
            // btnMyHistory
            // 
            btnMyHistory.BackColor = Color.FromArgb(245, 245, 247);
            btnMyHistory.Cursor = Cursors.Hand;
            btnMyHistory.FlatAppearance.BorderSize = 0;
            btnMyHistory.FlatStyle = FlatStyle.Flat;
            btnMyHistory.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMyHistory.ForeColor = Color.FromArgb(23, 33, 51);
            btnMyHistory.Image = (Image)resources.GetObject("btnMyHistory.Image");
            btnMyHistory.Location = new Point(662, 250);
            btnMyHistory.Name = "btnMyHistory";
            btnMyHistory.Size = new Size(280, 165);
            btnMyHistory.TabIndex = 12;
            btnMyHistory.Text = "Donation History";
            btnMyHistory.TextImageRelation = TextImageRelation.ImageAboveText;
            btnMyHistory.UseVisualStyleBackColor = false;
            btnMyHistory.Click += btnMyHistory_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(84, 28, 48);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(412, 480);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 40);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // DonorDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(btnLogout);
            Controls.Add(btnMyHistory);
            Controls.Add(btnBloodGroups);
            Controls.Add(btnMyProfile);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcome);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DonorDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donor Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Button btnMyProfile;
        private Button btnBloodGroups;
        private Button btnMyHistory;
        private Button btnLogout;
    }
}