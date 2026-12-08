namespace FirstDesktopApp
{
    partial class UpdateDonor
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
            cmbBloodGroup = new ComboBox();
            btnBack = new Button();
            txtContact = new TextBox();
            txtAge = new TextBox();
            txtName = new TextBox();
            lblBloodGroup = new Label();
            lblAge = new Label();
            lblDonorID = new Label();
            btnUpdate = new Button();
            lblContact = new Label();
            lblHeading = new Label();
            pnlUpdateDonor = new Panel();
            lblName = new Label();
            lblIDValue = new Label();
            lblAccess = new Label();
            lblPortal = new Label();
            lblLogo = new Label();
            pnlHeader = new Panel();
            pnlUpdateDonor.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // cmbBloodGroup
            // 
            cmbBloodGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodGroup.FormattingEnabled = true;
            cmbBloodGroup.Items.AddRange(new object[] { "A+", "", "A-", "", "B+", "", "B-", "", "AB+", "", "AB-", "", "O+", "", "O-" });
            cmbBloodGroup.Location = new Point(40, 265);
            cmbBloodGroup.Name = "cmbBloodGroup";
            cmbBloodGroup.Size = new Size(290, 28);
            cmbBloodGroup.TabIndex = 17;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.FromArgb(23, 33, 51);
            btnBack.Location = new Point(40, 385);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(620, 35);
            btnBack.TabIndex = 9;
            btnBack.Text = "← Back to Donors";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.White;
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContact.ForeColor = Color.FromArgb(23, 33, 51);
            txtContact.Location = new Point(370, 265);
            txtContact.MaxLength = 11;
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(290, 34);
            txtContact.TabIndex = 15;
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.White;
            txtAge.BorderStyle = BorderStyle.FixedSingle;
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.ForeColor = Color.FromArgb(23, 33, 51);
            txtAge.Location = new Point(370, 185);
            txtAge.MaxLength = 2;
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(290, 34);
            txtAge.TabIndex = 14;
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.ForeColor = Color.FromArgb(23, 33, 51);
            txtName.Location = new Point(40, 185);
            txtName.Name = "txtName";
            txtName.Size = new Size(290, 34);
            txtName.TabIndex = 13;
            // 
            // lblBloodGroup
            // 
            lblBloodGroup.AutoSize = true;
            lblBloodGroup.BackColor = Color.Transparent;
            lblBloodGroup.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBloodGroup.ForeColor = Color.FromArgb(23, 33, 51);
            lblBloodGroup.Location = new Point(40, 235);
            lblBloodGroup.Name = "lblBloodGroup";
            lblBloodGroup.Size = new Size(119, 25);
            lblBloodGroup.TabIndex = 12;
            lblBloodGroup.Text = "Blood Group";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.BackColor = Color.Transparent;
            lblAge.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.ForeColor = Color.FromArgb(23, 33, 51);
            lblAge.Location = new Point(370, 155);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(45, 25);
            lblAge.TabIndex = 11;
            lblAge.Text = "Age";
            // 
            // lblDonorID
            // 
            lblDonorID.AutoSize = true;
            lblDonorID.BackColor = Color.Transparent;
            lblDonorID.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonorID.ForeColor = Color.FromArgb(23, 33, 51);
            lblDonorID.Location = new Point(40, 105);
            lblDonorID.Name = "lblDonorID";
            lblDonorID.Size = new Size(88, 25);
            lblDonorID.TabIndex = 10;
            lblDonorID.Text = "Donor ID";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(23, 33, 51);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(40, 330);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(620, 40);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Save Changes";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.BackColor = Color.Transparent;
            lblContact.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContact.ForeColor = Color.FromArgb(23, 33, 51);
            lblContact.Location = new Point(370, 235);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(150, 25);
            lblContact.TabIndex = 3;
            lblContact.Text = "Contact Number";
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Georgia", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(23, 33, 51);
            lblHeading.Location = new Point(3, 45);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(380, 60);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Update Donor.";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlUpdateDonor
            // 
            pnlUpdateDonor.BackColor = Color.FromArgb(245, 245, 247);
            pnlUpdateDonor.Controls.Add(lblName);
            pnlUpdateDonor.Controls.Add(lblIDValue);
            pnlUpdateDonor.Controls.Add(cmbBloodGroup);
            pnlUpdateDonor.Controls.Add(btnBack);
            pnlUpdateDonor.Controls.Add(txtContact);
            pnlUpdateDonor.Controls.Add(txtAge);
            pnlUpdateDonor.Controls.Add(txtName);
            pnlUpdateDonor.Controls.Add(lblBloodGroup);
            pnlUpdateDonor.Controls.Add(lblAge);
            pnlUpdateDonor.Controls.Add(lblDonorID);
            pnlUpdateDonor.Controls.Add(btnUpdate);
            pnlUpdateDonor.Controls.Add(lblContact);
            pnlUpdateDonor.Controls.Add(lblHeading);
            pnlUpdateDonor.Controls.Add(lblAccess);
            pnlUpdateDonor.Location = new Point(142, 100);
            pnlUpdateDonor.Name = "pnlUpdateDonor";
            pnlUpdateDonor.Size = new Size(700, 440);
            pnlUpdateDonor.TabIndex = 9;
            pnlUpdateDonor.Paint += pnlUpdateDonor_Paint;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(23, 33, 51);
            lblName.Location = new Point(40, 155);
            lblName.Name = "lblName";
            lblName.Size = new Size(96, 25);
            lblName.TabIndex = 18;
            lblName.Text = "Full Name";
            // 
            // lblIDValue
            // 
            lblIDValue.AutoSize = true;
            lblIDValue.BackColor = Color.Transparent;
            lblIDValue.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIDValue.ForeColor = Color.DarkGray;
            lblIDValue.Location = new Point(140, 105);
            lblIDValue.Name = "lblIDValue";
            lblIDValue.Size = new Size(118, 25);
            lblIDValue.TabIndex = 11;
            lblIDValue.Text = "Not selected";
            // 
            // lblAccess
            // 
            lblAccess.BackColor = Color.Transparent;
            lblAccess.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.FromArgb(84, 28, 48);
            lblAccess.Location = new Point(3, 20);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(177, 25);
            lblAccess.TabIndex = 0;
            lblAccess.Text = "Donor Details";
            lblAccess.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPortal
            // 
            lblPortal.AutoSize = true;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(782, 29);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(189, 28);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Donor Management";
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
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 33, 51);
            pnlHeader.Controls.Add(lblPortal);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(982, 80);
            pnlHeader.TabIndex = 8;
            // 
            // UpdateDonor
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(pnlUpdateDonor);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UpdateDonor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Update Donor";
            pnlUpdateDonor.ResumeLayout(false);
            pnlUpdateDonor.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbBloodGroup;
        private TextBox txtPassword;
        private Button btnBack;
        private TextBox txtContact;
        private TextBox txtAge;
        private TextBox txtName;
        private Label lblBloodGroup;
        private Label lblAge;
        private Label lblDonorID;
        private Button btnUpdate;
        private Label lblPassword;
        private Label lblContact;
        private Label lblHeading;
        private Panel pnlUpdateDonor;
        private Label lblAccess;
        private Label lblPortal;
        private Label lblLogo;
        private Panel pnlHeader;
        private Label lblIDValue;
        private Label lblName;
    }
}