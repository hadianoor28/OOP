namespace FirstDesktopApp
{
    partial class ViewDonations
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
            txtDonorID = new TextBox();
            btnSearchHistory = new Button();
            btnViewAll = new Button();
            btnBack = new Button();
            dgvDonations = new DataGridView();
            lblDonorID = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonations).BeginInit();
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
            pnlHeader.Size = new Size(982, 80);
            pnlHeader.TabIndex = 5;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(183, 191, 205);
            label1.Location = new Point(366, 23);
            label1.Name = "label1";
            label1.Size = new Size(250, 35);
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
            lblPortal.Location = new Point(1482, 25);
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
            lblHeading.Size = new Size(410, 54);
            lblHeading.TabIndex = 6;
            lblHeading.Text = "Donation Records.";
            // 
            // txtDonorID
            // 
            txtDonorID.BackColor = Color.White;
            txtDonorID.BorderStyle = BorderStyle.FixedSingle;
            txtDonorID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonorID.ForeColor = Color.FromArgb(23, 33, 51);
            txtDonorID.Location = new Point(30, 185);
            txtDonorID.Name = "txtDonorID";
            txtDonorID.Size = new Size(510, 31);
            txtDonorID.TabIndex = 9;
            // 
            // btnSearchHistory
            // 
            btnSearchHistory.BackColor = Color.FromArgb(23, 33, 51);
            btnSearchHistory.Cursor = Cursors.Hand;
            btnSearchHistory.FlatAppearance.BorderSize = 0;
            btnSearchHistory.FlatStyle = FlatStyle.Flat;
            btnSearchHistory.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearchHistory.ForeColor = Color.White;
            btnSearchHistory.Location = new Point(560, 185);
            btnSearchHistory.Name = "btnSearchHistory";
            btnSearchHistory.Size = new Size(190, 30);
            btnSearchHistory.TabIndex = 10;
            btnSearchHistory.Text = "Search History";
            btnSearchHistory.UseVisualStyleBackColor = false;
            btnSearchHistory.Click += btnSearchHistory_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.BackColor = Color.FromArgb(245, 245, 247);
            btnViewAll.Cursor = Cursors.Hand;
            btnViewAll.FlatAppearance.BorderSize = 0;
            btnViewAll.FlatStyle = FlatStyle.Flat;
            btnViewAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewAll.ForeColor = Color.FromArgb(23, 33, 51);
            btnViewAll.Location = new Point(770, 185);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(180, 30);
            btnViewAll.TabIndex = 11;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.Click += btnViewAll_Click;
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
            btnBack.Text = "← Back to Donations";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvDonations
            // 
            dgvDonations.AllowUserToAddRows = false;
            dgvDonations.AllowUserToDeleteRows = false;
            dgvDonations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonations.BackgroundColor = Color.White;
            dgvDonations.BorderStyle = BorderStyle.None;
            dgvDonations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonations.EnableHeadersVisualStyles = false;
            dgvDonations.GridColor = Color.Gainsboro;
            dgvDonations.Location = new Point(30, 235);
            dgvDonations.MultiSelect = false;
            dgvDonations.Name = "dgvDonations";
            dgvDonations.ReadOnly = true;
            dgvDonations.RowHeadersVisible = false;
            dgvDonations.RowHeadersWidth = 51;
            dgvDonations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonations.Size = new Size(920, 240);
            dgvDonations.TabIndex = 19;
            // 
            // lblDonorID
            // 
            lblDonorID.AutoSize = true;
            lblDonorID.BackColor = Color.Transparent;
            lblDonorID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonorID.ForeColor = Color.FromArgb(23, 33, 51);
            lblDonorID.Location = new Point(30, 155);
            lblDonorID.Name = "lblDonorID";
            lblDonorID.Size = new Size(86, 25);
            lblDonorID.TabIndex = 20;
            lblDonorID.Text = "Donor ID";
            // 
            // ViewDonations
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(lblDonorID);
            Controls.Add(dgvDonations);
            Controls.Add(btnBack);
            Controls.Add(btnViewAll);
            Controls.Add(btnSearchHistory);
            Controls.Add(txtDonorID);
            Controls.Add(lblHeading);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ViewDonations";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donation Records";
            Load += ViewDonations_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Label label1;
        private Label lblHeading;
        private TextBox txtDonorID;
        private Button btnSearchHistory;
        private Button btnViewAll;
        private Button btnBack;
        private DataGridView dgvDonations;
        private Label lblDonorID;
    }
}