namespace FirstDesktopApp
{
    partial class DonorPortal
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
            pnlDivider = new Panel();
            lblFooter = new Label();
            lblDescription = new Label();
            lblAdminTitle = new Label();
            lblLogo = new Label();
            pnlSidebar = new Panel();
            paneldivider = new Panel();
            btnBack = new Button();
            btnDonorRegister = new Button();
            btnDonorLogin = new Button();
            lblInstruction = new Label();
            lblWelcome = new Label();
            lblAccess = new Label();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(67, 80, 102);
            pnlDivider.Location = new Point(35, 566);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(0, 0);
            pnlDivider.TabIndex = 4;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.ForeColor = Color.FromArgb(183, 191, 205);
            lblFooter.Location = new Point(35, 579);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(194, 20);
            lblFooter.TabIndex = 3;
            lblFooter.Text = "Donor Management System";
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(183, 191, 205);
            lblDescription.Location = new Point(35, 320);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(280, 65);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Make a difference through donations.";
            // 
            // lblAdminTitle
            // 
            lblAdminTitle.BackColor = Color.Transparent;
            lblAdminTitle.Font = new Font("Georgia", 31.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdminTitle.ForeColor = Color.White;
            lblAdminTitle.Location = new Point(30, 165);
            lblAdminTitle.Name = "lblAdminTitle";
            lblAdminTitle.Size = new Size(280, 140);
            lblAdminTitle.TabIndex = 1;
            lblAdminTitle.Text = "Donor Portal.";
            lblAdminTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 31.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(40, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(164, 62);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "dms.";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(23, 33, 51);
            pnlSidebar.Controls.Add(paneldivider);
            pnlSidebar.Controls.Add(pnlDivider);
            pnlSidebar.Controls.Add(lblFooter);
            pnlSidebar.Controls.Add(lblDescription);
            pnlSidebar.Controls.Add(lblAdminTitle);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(350, 553);
            pnlSidebar.TabIndex = 7;
            // 
            // paneldivider
            // 
            paneldivider.BackColor = Color.FromArgb(67, 80, 102);
            paneldivider.Location = new Point(35, 566);
            paneldivider.Name = "paneldivider";
            paneldivider.Size = new Size(280, 2);
            paneldivider.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(23, 33, 51);
            btnBack.Location = new Point(410, 455);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 40);
            btnBack.TabIndex = 13;
            btnBack.Text = "← Back to Home";
            btnBack.TextAlign = ContentAlignment.MiddleLeft;
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnDonorRegister
            // 
            btnDonorRegister.BackColor = Color.FromArgb(84, 28, 48);
            btnDonorRegister.Cursor = Cursors.Hand;
            btnDonorRegister.FlatAppearance.BorderSize = 0;
            btnDonorRegister.FlatStyle = FlatStyle.Flat;
            btnDonorRegister.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDonorRegister.ForeColor = Color.White;
            btnDonorRegister.Location = new Point(410, 325);
            btnDonorRegister.Name = "btnDonorRegister";
            btnDonorRegister.Size = new Size(500, 65);
            btnDonorRegister.TabIndex = 12;
            btnDonorRegister.Text = "Register as Donor";
            btnDonorRegister.UseVisualStyleBackColor = false;
            btnDonorRegister.Click += btnDonorRegister_Click;
            // 
            // btnDonorLogin
            // 
            btnDonorLogin.BackColor = Color.FromArgb(23, 33, 51);
            btnDonorLogin.Cursor = Cursors.Hand;
            btnDonorLogin.FlatAppearance.BorderSize = 0;
            btnDonorLogin.FlatStyle = FlatStyle.Flat;
            btnDonorLogin.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDonorLogin.ForeColor = Color.White;
            btnDonorLogin.Location = new Point(410, 240);
            btnDonorLogin.Name = "btnDonorLogin";
            btnDonorLogin.Size = new Size(500, 65);
            btnDonorLogin.TabIndex = 11;
            btnDonorLogin.Text = "Donor Login";
            btnDonorLogin.UseVisualStyleBackColor = false;
            btnDonorLogin.Click += btnDonorLogin_Click;
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.BackColor = Color.Transparent;
            lblInstruction.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.FromArgb(82, 102, 117);
            lblInstruction.Location = new Point(410, 203);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(319, 28);
            lblInstruction.TabIndex = 10;
            lblInstruction.Text = "Please select an option to continue.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Georgia", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(23, 33, 51);
            lblWelcome.Location = new Point(410, 145);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(409, 58);
            lblWelcome.TabIndex = 9;
            lblWelcome.Text = "Welcome, Donor.";
            // 
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.BackColor = Color.Transparent;
            lblAccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.FromArgb(84, 28, 48);
            lblAccess.Location = new Point(410, 110);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(196, 23);
            lblAccess.TabIndex = 8;
            lblAccess.Text = "D O N O R   A C C E S S";
            // 
            // DonorPortal
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(pnlSidebar);
            Controls.Add(btnBack);
            Controls.Add(btnDonorRegister);
            Controls.Add(btnDonorLogin);
            Controls.Add(lblInstruction);
            Controls.Add(lblWelcome);
            Controls.Add(lblAccess);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DonorPortal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donor Portal";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDivider;
        private Label lblFooter;
        private Label lblDescription;
        private Label lblAdminTitle;
        private Label lblLogo;
        private Panel pnlSidebar;
        private Panel paneldivider;
        private Button btnBack;
        private Button btnDonorRegister;
        private Button btnDonorLogin;
        private Label lblInstruction;
        private Label lblWelcome;
        private Label lblAccess;
    }
}