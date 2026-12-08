namespace FirstDesktopApp
{
    partial class RecordDonation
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
            label2 = new Label();
            label1 = new Label();
            lblPortal = new Label();
            lblLogo = new Label();
            lblHeading = new Label();
            pnlDonorInfo = new Panel();
            btnFindDonor = new Button();
            txtDonorID = new TextBox();
            lblBloodValue = new Label();
            lblBloodGroup = new Label();
            lblNameValue = new Label();
            lblDonorName = new Label();
            lblDonorID = new Label();
            lblDonorInfo = new Label();
            pnlDonationDetails = new Panel();
            btnConfirmDonation = new Button();
            txtAmount = new TextBox();
            cmbDonationType = new ComboBox();
            lblAmountNote = new Label();
            lblAmount = new Label();
            lblDonationType = new Label();
            lblDonationDetails = new Label();
            btnBack = new Button();
            pnlHeader.SuspendLayout();
            pnlDonorInfo.SuspendLayout();
            pnlDonationDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 33, 51);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblPortal);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(982, 80);
            pnlHeader.TabIndex = 6;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(183, 191, 205);
            label2.Location = new Point(738, 23);
            label2.Name = "label2";
            label2.Size = new Size(195, 35);
            label2.TabIndex = 3;
            label2.Text = "Donation Management";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(183, 191, 205);
            label1.Location = new Point(1482, 25);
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
            lblPortal.Location = new Point(2387, 25);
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
            lblHeading.Size = new Size(390, 54);
            lblHeading.TabIndex = 7;
            lblHeading.Text = "Record Donation.";
            // 
            // pnlDonorInfo
            // 
            pnlDonorInfo.BackColor = Color.FromArgb(245, 245, 247);
            pnlDonorInfo.Controls.Add(btnFindDonor);
            pnlDonorInfo.Controls.Add(txtDonorID);
            pnlDonorInfo.Controls.Add(lblBloodValue);
            pnlDonorInfo.Controls.Add(lblBloodGroup);
            pnlDonorInfo.Controls.Add(lblNameValue);
            pnlDonorInfo.Controls.Add(lblDonorName);
            pnlDonorInfo.Controls.Add(lblDonorID);
            pnlDonorInfo.Controls.Add(lblDonorInfo);
            pnlDonorInfo.Location = new Point(30, 165);
            pnlDonorInfo.Name = "pnlDonorInfo";
            pnlDonorInfo.Size = new Size(445, 320);
            pnlDonorInfo.TabIndex = 8;
            // 
            // btnFindDonor
            // 
            btnFindDonor.BackColor = Color.FromArgb(23, 33, 51);
            btnFindDonor.FlatAppearance.BorderSize = 0;
            btnFindDonor.FlatStyle = FlatStyle.Flat;
            btnFindDonor.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFindDonor.ForeColor = Color.White;
            btnFindDonor.Location = new Point(310, 100);
            btnFindDonor.Name = "btnFindDonor";
            btnFindDonor.Size = new Size(110, 30);
            btnFindDonor.TabIndex = 7;
            btnFindDonor.Text = "Find";
            btnFindDonor.UseVisualStyleBackColor = false;
            btnFindDonor.Click += btnFindDonor_Click;
            // 
            // txtDonorID
            // 
            txtDonorID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonorID.ForeColor = Color.Black;
            txtDonorID.Location = new Point(25, 100);
            txtDonorID.MaxLength = 8;
            txtDonorID.Name = "txtDonorID";
            txtDonorID.Size = new Size(265, 31);
            txtDonorID.TabIndex = 6;
            // 
            // lblBloodValue
            // 
            lblBloodValue.AutoSize = true;
            lblBloodValue.BackColor = Color.Transparent;
            lblBloodValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBloodValue.ForeColor = Color.FromArgb(23, 33, 51);
            lblBloodValue.Location = new Point(25, 265);
            lblBloodValue.Name = "lblBloodValue";
            lblBloodValue.Size = new Size(111, 25);
            lblBloodValue.TabIndex = 5;
            lblBloodValue.Text = "Not selected";
            // 
            // lblBloodGroup
            // 
            lblBloodGroup.AutoSize = true;
            lblBloodGroup.BackColor = Color.Transparent;
            lblBloodGroup.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBloodGroup.ForeColor = Color.FromArgb(23, 33, 51);
            lblBloodGroup.Location = new Point(25, 235);
            lblBloodGroup.Name = "lblBloodGroup";
            lblBloodGroup.Size = new Size(114, 25);
            lblBloodGroup.TabIndex = 4;
            lblBloodGroup.Text = "Blood Group";
            // 
            // lblNameValue
            // 
            lblNameValue.AutoSize = true;
            lblNameValue.BackColor = Color.Transparent;
            lblNameValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNameValue.ForeColor = Color.FromArgb(23, 33, 51);
            lblNameValue.Location = new Point(25, 185);
            lblNameValue.Name = "lblNameValue";
            lblNameValue.Size = new Size(111, 25);
            lblNameValue.TabIndex = 3;
            lblNameValue.Text = "Not selected";
            // 
            // lblDonorName
            // 
            lblDonorName.AutoSize = true;
            lblDonorName.BackColor = Color.Transparent;
            lblDonorName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonorName.ForeColor = Color.FromArgb(23, 33, 51);
            lblDonorName.Location = new Point(25, 155);
            lblDonorName.Name = "lblDonorName";
            lblDonorName.Size = new Size(115, 25);
            lblDonorName.TabIndex = 2;
            lblDonorName.Text = "Donor Name";
            // 
            // lblDonorID
            // 
            lblDonorID.AutoSize = true;
            lblDonorID.BackColor = Color.Transparent;
            lblDonorID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonorID.ForeColor = Color.FromArgb(23, 33, 51);
            lblDonorID.Location = new Point(25, 70);
            lblDonorID.Name = "lblDonorID";
            lblDonorID.Size = new Size(86, 25);
            lblDonorID.TabIndex = 1;
            lblDonorID.Text = "Donor ID";
            // 
            // lblDonorInfo
            // 
            lblDonorInfo.AutoSize = true;
            lblDonorInfo.BackColor = Color.Transparent;
            lblDonorInfo.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonorInfo.ForeColor = Color.FromArgb(23, 33, 51);
            lblDonorInfo.Location = new Point(25, 20);
            lblDonorInfo.Name = "lblDonorInfo";
            lblDonorInfo.Size = new Size(236, 35);
            lblDonorInfo.TabIndex = 0;
            lblDonorInfo.Text = "Donor Information";
            // 
            // pnlDonationDetails
            // 
            pnlDonationDetails.BackColor = Color.FromArgb(245, 245, 247);
            pnlDonationDetails.Controls.Add(btnConfirmDonation);
            pnlDonationDetails.Controls.Add(txtAmount);
            pnlDonationDetails.Controls.Add(cmbDonationType);
            pnlDonationDetails.Controls.Add(lblAmountNote);
            pnlDonationDetails.Controls.Add(lblAmount);
            pnlDonationDetails.Controls.Add(lblDonationType);
            pnlDonationDetails.Controls.Add(lblDonationDetails);
            pnlDonationDetails.Location = new Point(505, 165);
            pnlDonationDetails.Name = "pnlDonationDetails";
            pnlDonationDetails.Size = new Size(445, 320);
            pnlDonationDetails.TabIndex = 9;
            // 
            // btnConfirmDonation
            // 
            btnConfirmDonation.BackColor = Color.FromArgb(84, 28, 48);
            btnConfirmDonation.Cursor = Cursors.Hand;
            btnConfirmDonation.FlatAppearance.BorderSize = 0;
            btnConfirmDonation.FlatStyle = FlatStyle.Flat;
            btnConfirmDonation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConfirmDonation.ForeColor = Color.White;
            btnConfirmDonation.Location = new Point(25, 260);
            btnConfirmDonation.Name = "btnConfirmDonation";
            btnConfirmDonation.Size = new Size(395, 40);
            btnConfirmDonation.TabIndex = 8;
            btnConfirmDonation.Text = "Confirm Donation";
            btnConfirmDonation.UseVisualStyleBackColor = false;
            btnConfirmDonation.Click += btnConfirmDonation_Click;
            // 
            // txtAmount
            // 
            txtAmount.Enabled = false;
            txtAmount.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(25, 185);
            txtAmount.MaxLength = 8;
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(395, 31);
            txtAmount.TabIndex = 5;
            // 
            // cmbDonationType
            // 
            cmbDonationType.BackColor = Color.White;
            cmbDonationType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDonationType.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDonationType.FormattingEnabled = true;
            cmbDonationType.Items.AddRange(new object[] { "Cash", "", "Blood" });
            cmbDonationType.Location = new Point(25, 100);
            cmbDonationType.Name = "cmbDonationType";
            cmbDonationType.Size = new Size(395, 33);
            cmbDonationType.TabIndex = 4;
            cmbDonationType.SelectedIndexChanged += cmbDonationType_SelectedIndexChanged;
            // 
            // lblAmountNote
            // 
            lblAmountNote.AutoSize = true;
            lblAmountNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmountNote.Location = new Point(25, 225);
            lblAmountNote.Name = "lblAmountNote";
            lblAmountNote.Size = new Size(237, 20);
            lblAmountNote.TabIndex = 3;
            lblAmountNote.Text = "Applicable to cash donations only.";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(25, 155);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(123, 25);
            lblAmount.TabIndex = 2;
            lblAmount.Text = "Amount (PKR)";
            // 
            // lblDonationType
            // 
            lblDonationType.AutoSize = true;
            lblDonationType.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonationType.Location = new Point(25, 70);
            lblDonationType.Name = "lblDonationType";
            lblDonationType.Size = new Size(128, 25);
            lblDonationType.TabIndex = 1;
            lblDonationType.Text = "Donation Type";
            // 
            // lblDonationDetails
            // 
            lblDonationDetails.AutoSize = true;
            lblDonationDetails.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonationDetails.Location = new Point(25, 20);
            lblDonationDetails.Name = "lblDonationDetails";
            lblDonationDetails.Size = new Size(210, 35);
            lblDonationDetails.TabIndex = 0;
            lblDonationDetails.Text = "Donation Details";
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(23, 33, 51);
            btnBack.Location = new Point(30, 501);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 40);
            btnBack.TabIndex = 19;
            btnBack.Text = "← Back to Donations";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // RecordDonation
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(pnlDonationDetails);
            Controls.Add(pnlDonorInfo);
            Controls.Add(lblHeading);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RecordDonation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Record Donation";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDonorInfo.ResumeLayout(false);
            pnlDonorInfo.PerformLayout();
            pnlDonationDetails.ResumeLayout(false);
            pnlDonationDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Label lblPortal;
        private Label lblLogo;
        private Label label2;
        private Label lblHeading;
        private Panel pnlDonorInfo;
        private Panel pnlDonationDetails;
        private Label lblBloodValue;
        private Label lblBloodGroup;
        private Label lblNameValue;
        private Label lblDonorName;
        private Label lblDonorID;
        private Label lblDonorInfo;
        private TextBox txtDonorID;
        private Button btnFindDonor;
        private Label lblAmountNote;
        private Label lblAmount;
        private Label lblDonationType;
        private Label lblDonationDetails;
        private ComboBox cmbDonationType;
        private TextBox txtAmount;
        private Button btnConfirmDonation;
        private Button btnBack;
    }
}