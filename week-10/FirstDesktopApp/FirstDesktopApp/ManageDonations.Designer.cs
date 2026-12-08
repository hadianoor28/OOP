namespace FirstDesktopApp
{
    partial class ManageDonations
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
            pnlHeader = new Panel();
            label1 = new Label();
            lblPortal = new Label();
            lblLogo = new Label();
            lblHeading = new Label();
            btnRecordDonation = new Button();
            btnViewDonations = new Button();
            btnDonationHistory = new Button();
            btnBack = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 33, 51);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblPortal);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1105, 80);
            pnlHeader.TabIndex = 5;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(183, 191, 205);
            label1.Location = new Point(846, 25);
            label1.Name = "label1";
            label1.Size = new Size(205, 35);
            label1.TabIndex = 2;
            label1.Text = "Donation Management";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPortal
            // 
            lblPortal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(1605, 25);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(250, 35);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Donor Management";
            lblPortal.TextAlign = ContentAlignment.MiddleRight;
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
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Georgia", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(23, 33, 51);
            lblHeading.Location = new Point(30, 95);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(251, 54);
            lblHeading.TabIndex = 6;
            lblHeading.Text = "Donations.";
            // 
            // btnRecordDonation
            // 
            btnRecordDonation.BackColor = Color.FromArgb(245, 245, 247);
            btnRecordDonation.Cursor = Cursors.Hand;
            btnRecordDonation.FlatAppearance.BorderSize = 0;
            btnRecordDonation.FlatStyle = FlatStyle.Flat;
            btnRecordDonation.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecordDonation.ForeColor = Color.FromArgb(23, 33, 51);
            btnRecordDonation.Location = new Point(30, 170);
            btnRecordDonation.Name = "btnRecordDonation";
            btnRecordDonation.Padding = new Padding(25, 0, 0, 0);
            btnRecordDonation.Size = new Size(920, 80);
            btnRecordDonation.TabIndex = 7;
            btnRecordDonation.Text = "Record Donation →";
            btnRecordDonation.TextAlign = ContentAlignment.MiddleLeft;
            btnRecordDonation.UseVisualStyleBackColor = false;
            btnRecordDonation.Click += btnRecordDonation_Click;
            // 
            // btnViewDonations
            // 
            btnViewDonations.BackColor = Color.FromArgb(245, 245, 247);
            btnViewDonations.Cursor = Cursors.Hand;
            btnViewDonations.FlatAppearance.BorderSize = 0;
            btnViewDonations.FlatStyle = FlatStyle.Flat;
            btnViewDonations.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDonations.ForeColor = Color.FromArgb(23, 33, 51);
            btnViewDonations.Location = new Point(30, 270);
            btnViewDonations.Name = "btnViewDonations";
            btnViewDonations.Padding = new Padding(25, 0, 0, 0);
            btnViewDonations.Size = new Size(920, 80);
            btnViewDonations.TabIndex = 8;
            btnViewDonations.Text = "View All Donations →";
            btnViewDonations.TextAlign = ContentAlignment.MiddleLeft;
            btnViewDonations.UseVisualStyleBackColor = false;
            btnViewDonations.Click += btnViewDonations_Click;
            // 
            // btnDonationHistory
            // 
            btnDonationHistory.BackColor = Color.FromArgb(245, 245, 247);
            btnDonationHistory.Cursor = Cursors.Hand;
            btnDonationHistory.FlatAppearance.BorderSize = 0;
            btnDonationHistory.FlatStyle = FlatStyle.Flat;
            btnDonationHistory.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDonationHistory.ForeColor = Color.FromArgb(23, 33, 51);
            btnDonationHistory.Location = new Point(30, 370);
            btnDonationHistory.Name = "btnDonationHistory";
            btnDonationHistory.Padding = new Padding(25, 0, 0, 0);
            btnDonationHistory.Size = new Size(920, 80);
            btnDonationHistory.TabIndex = 9;
            btnDonationHistory.Text = "Donor Donation History →";
            btnDonationHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnDonationHistory.UseVisualStyleBackColor = false;
            btnDonationHistory.Click += btnDonationHistory_Click;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(23, 33, 51);
            btnBack.Location = new Point(30, 495);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 40);
            btnBack.TabIndex = 18;
            btnBack.Text = "← Back to Dashboard";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ManageDonations
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1105, 636);
            Controls.Add(btnBack);
            Controls.Add(btnDonationHistory);
            Controls.Add(btnViewDonations);
            Controls.Add(btnRecordDonation);
            Controls.Add(lblHeading);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "ManageDonations";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donation Management";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Label lblHeading;
        private Label label1;
        private Button btnRecordDonation;
        private Button btnViewDonations;
        private Button btnDonationHistory;
        private Button btnBack;
    }
}