namespace FirstDesktopApp
{
    partial class ManageDonors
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
            lblPortal = new Label();
            lblLogo = new Label();
            lblHeading = new Label();
            btnRegisterDonor = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnViewAll = new Button();
            btnBloodGroups = new Button();
            btnSort = new Button();
            dgvDonors = new DataGridView();
            btnBack = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            donorid = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            age = new DataGridViewTextBoxColumn();
            bloodgrp = new DataGridViewTextBoxColumn();
            contact = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonors).BeginInit();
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
            pnlHeader.TabIndex = 4;
            // 
            // lblPortal
            // 
            lblPortal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(700, 25);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(250, 35);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Donor Management";
            lblPortal.TextAlign = ContentAlignment.MiddleRight;
            lblPortal.Click += lblPortal_Click;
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
            lblHeading.Size = new Size(188, 54);
            lblHeading.TabIndex = 5;
            lblHeading.Text = "Donors.";
            // 
            // btnRegisterDonor
            // 
            btnRegisterDonor.BackColor = Color.FromArgb(23, 33, 51);
            btnRegisterDonor.Cursor = Cursors.Hand;
            btnRegisterDonor.FlatAppearance.BorderSize = 0;
            btnRegisterDonor.FlatStyle = FlatStyle.Flat;
            btnRegisterDonor.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterDonor.ForeColor = Color.White;
            btnRegisterDonor.Location = new Point(760, 105);
            btnRegisterDonor.Name = "btnRegisterDonor";
            btnRegisterDonor.Size = new Size(190, 40);
            btnRegisterDonor.TabIndex = 6;
            btnRegisterDonor.Text = "+ Register Donor";
            btnRegisterDonor.UseVisualStyleBackColor = false;
            btnRegisterDonor.Click += btnRegisterDonor_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(23, 33, 51);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(790, 160);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(160, 30);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(23, 33, 51);
            txtSearch.Location = new Point(30, 161);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(735, 31);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnViewAll
            // 
            btnViewAll.BackColor = Color.FromArgb(245, 245, 247);
            btnViewAll.Cursor = Cursors.Hand;
            btnViewAll.FlatAppearance.BorderSize = 0;
            btnViewAll.FlatStyle = FlatStyle.Flat;
            btnViewAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewAll.ForeColor = Color.FromArgb(23, 33, 51);
            btnViewAll.Location = new Point(30, 205);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(290, 35);
            btnViewAll.TabIndex = 9;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // btnBloodGroups
            // 
            btnBloodGroups.BackColor = Color.FromArgb(245, 245, 247);
            btnBloodGroups.Cursor = Cursors.Hand;
            btnBloodGroups.FlatAppearance.BorderSize = 0;
            btnBloodGroups.FlatStyle = FlatStyle.Flat;
            btnBloodGroups.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBloodGroups.ForeColor = Color.FromArgb(23, 33, 51);
            btnBloodGroups.Location = new Point(660, 205);
            btnBloodGroups.Name = "btnBloodGroups";
            btnBloodGroups.Size = new Size(290, 35);
            btnBloodGroups.TabIndex = 13;
            btnBloodGroups.Text = "Blood Groups";
            btnBloodGroups.UseVisualStyleBackColor = false;
            btnBloodGroups.Click += btnBloodGroups_Click;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(245, 245, 247);
            btnSort.Cursor = Cursors.Hand;
            btnSort.FlatAppearance.BorderSize = 0;
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSort.ForeColor = Color.FromArgb(23, 33, 51);
            btnSort.Location = new Point(345, 205);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(290, 35);
            btnSort.TabIndex = 15;
            btnSort.Text = "Sort by Age";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // dgvDonors
            // 
            dgvDonors.AllowUserToAddRows = false;
            dgvDonors.AllowUserToDeleteRows = false;
            dgvDonors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonors.BackgroundColor = Color.White;
            dgvDonors.BorderStyle = BorderStyle.None;
            dgvDonors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonors.Columns.AddRange(new DataGridViewColumn[] { donorid, name, age, bloodgrp, contact });
            dgvDonors.EnableHeadersVisualStyles = false;
            dgvDonors.GridColor = Color.Gainsboro;
            dgvDonors.Location = new Point(30, 255);
            dgvDonors.MultiSelect = false;
            dgvDonors.Name = "dgvDonors";
            dgvDonors.ReadOnly = true;
            dgvDonors.RowHeadersVisible = false;
            dgvDonors.RowHeadersWidth = 51;
            dgvDonors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonors.Size = new Size(920, 220);
            dgvDonors.TabIndex = 16;
            dgvDonors.CellContentClick += dgvDonors_CellContentClick;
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
            btnBack.TabIndex = 17;
            btnBack.Text = "← Back to Dashboard";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(84, 28, 48);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(780, 495);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(170, 40);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete Donor";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(23, 33, 51);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(590, 495);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(170, 40);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "Update Donor";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // donorid
            // 
            donorid.HeaderText = "DonorID";
            donorid.MinimumWidth = 6;
            donorid.Name = "donorid";
            donorid.ReadOnly = true;
            // 
            // name
            // 
            name.HeaderText = "Name";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // age
            // 
            age.HeaderText = "Age";
            age.MinimumWidth = 6;
            age.Name = "age";
            age.ReadOnly = true;
            // 
            // bloodgrp
            // 
            bloodgrp.HeaderText = "Blood Group";
            bloodgrp.MinimumWidth = 6;
            bloodgrp.Name = "bloodgrp";
            bloodgrp.ReadOnly = true;
            // 
            // contact
            // 
            contact.HeaderText = "Contact";
            contact.MinimumWidth = 6;
            contact.Name = "contact";
            contact.ReadOnly = true;
            // 
            // ManageDonors
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnBack);
            Controls.Add(dgvDonors);
            Controls.Add(btnSort);
            Controls.Add(btnBloodGroups);
            Controls.Add(btnViewAll);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnRegisterDonor);
            Controls.Add(lblHeading);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ManageDonors";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donor Management";
            Load += ManageDonors_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Label lblHeading;
        private Button btnRegisterDonor;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnViewAll;
        private Button btnBloodGroups;
        private Button btnSort;
        private DataGridView dgvDonors;
        private Button btnBack;
        private Button btnDelete;
        private Button btnUpdate;
        private DataGridViewTextBoxColumn donorid;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn age;
        private DataGridViewTextBoxColumn bloodgrp;
        private DataGridViewTextBoxColumn contact;
    }
}