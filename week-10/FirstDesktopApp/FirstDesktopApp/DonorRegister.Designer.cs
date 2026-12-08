namespace FirstDesktopApp
{
    partial class DonorRegister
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
            pnlLoginCard = new Panel();
            cmbBloodGroup = new ComboBox();
            txtPassword = new TextBox();
            btnBack = new Button();
            txtContact = new TextBox();
            txtAge = new TextBox();
            txtName = new TextBox();
            lblBloodGroup = new Label();
            lblAge = new Label();
            lblName = new Label();
            btnRegister = new Button();
            lblPassword = new Label();
            lblContact = new Label();
            lblHeading = new Label();
            lblAccess = new Label();
            pnlHeader.SuspendLayout();
            pnlLoginCard.SuspendLayout();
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
            pnlHeader.TabIndex = 6;
            // 
            // lblPortal
            // 
            lblPortal.AutoSize = true;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(782, 29);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(188, 28);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Donor Registeration";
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
            // pnlLoginCard
            // 
            pnlLoginCard.BackColor = Color.FromArgb(245, 245, 247);
            pnlLoginCard.Controls.Add(cmbBloodGroup);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(btnBack);
            pnlLoginCard.Controls.Add(txtContact);
            pnlLoginCard.Controls.Add(txtAge);
            pnlLoginCard.Controls.Add(txtName);
            pnlLoginCard.Controls.Add(lblBloodGroup);
            pnlLoginCard.Controls.Add(lblAge);
            pnlLoginCard.Controls.Add(lblName);
            pnlLoginCard.Controls.Add(btnRegister);
            pnlLoginCard.Controls.Add(lblPassword);
            pnlLoginCard.Controls.Add(lblContact);
            pnlLoginCard.Controls.Add(lblHeading);
            pnlLoginCard.Controls.Add(lblAccess);
            pnlLoginCard.Location = new Point(142, 100);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(700, 440);
            pnlLoginCard.TabIndex = 7;
            // 
            // cmbBloodGroup
            // 
            cmbBloodGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodGroup.FormattingEnabled = true;
            cmbBloodGroup.Items.AddRange(new object[] { "A+", "", "A-", "", "B+", "", "B-", "", "AB+", "", "AB-", "", "O+", "", "O-" });
            cmbBloodGroup.Location = new Point(40, 205);
            cmbBloodGroup.Name = "cmbBloodGroup";
            cmbBloodGroup.Size = new Size(290, 28);
            cmbBloodGroup.TabIndex = 17;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(23, 33, 51);
            txtPassword.Location = new Point(40, 285);
            txtPassword.MaxLength = 30;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(620, 34);
            txtPassword.TabIndex = 16;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.FromArgb(84, 28, 48);
            btnBack.Location = new Point(164, 392);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(360, 35);
            btnBack.TabIndex = 9;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.White;
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContact.ForeColor = Color.FromArgb(23, 33, 51);
            txtContact.Location = new Point(370, 205);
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
            txtAge.Location = new Point(370, 125);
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
            txtName.Location = new Point(40, 125);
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
            lblBloodGroup.Location = new Point(40, 175);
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
            lblAge.Location = new Point(370, 95);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(45, 25);
            lblAge.TabIndex = 11;
            lblAge.Text = "Age";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(23, 33, 51);
            lblName.Location = new Point(40, 95);
            lblName.Name = "lblName";
            lblName.Size = new Size(96, 25);
            lblName.TabIndex = 10;
            lblName.Text = "Full Name";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(84, 28, 48);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(40, 335);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(620, 40);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register Donor";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(23, 33, 51);
            lblPassword.Location = new Point(40, 255);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(90, 25);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.BackColor = Color.Transparent;
            lblContact.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContact.ForeColor = Color.FromArgb(23, 33, 51);
            lblContact.Location = new Point(370, 175);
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
            lblHeading.Location = new Point(14, 35);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(380, 60);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Create account.";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAccess
            // 
            lblAccess.BackColor = Color.Transparent;
            lblAccess.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.FromArgb(84, 28, 48);
            lblAccess.Location = new Point(3, 10);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(199, 25);
            lblAccess.TabIndex = 0;
            lblAccess.Text = "Registration";
            lblAccess.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DonorRegister
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(pnlHeader);
            Controls.Add(pnlLoginCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DonorRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donor Registration";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Panel pnlLoginCard;
        private Button btnBack;
        private Button btnRegister;
        private Label lblPassword;
        private Label lblContact;
        private Label lblHeading;
        private Label lblAccess;
        private Label lblName;
        private TextBox txtAge;
        private TextBox txtName;
        private Label lblBloodGroup;
        private Label lblAge;
        private ComboBox cmbBloodGroup;
        private TextBox txtPassword;
        private TextBox txtContact;
    }
}