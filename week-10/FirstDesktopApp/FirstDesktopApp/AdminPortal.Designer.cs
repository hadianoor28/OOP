namespace FirstDesktopApp
{
    partial class AdminPortal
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
            lblLogo = new Label();
            lblAdminTitle = new Label();
            lblDescription = new Label();
            lblFooter = new Label();
            pnlDivider = new Panel();
            pnlAdminSidebar = new Panel();
            paneldivider = new Panel();
            lblAccess = new Label();
            lblWelcome = new Label();
            lblInstruction = new Label();
            btnAdminLogin = new Button();
            btnRegisterAdmin = new Button();
            btnBack = new Button();
            pnlAdminSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 31.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(30, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(164, 62);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "dms.";
            // 
            // lblAdminTitle
            // 
            lblAdminTitle.BackColor = Color.Transparent;
            lblAdminTitle.Font = new Font("Georgia", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdminTitle.ForeColor = Color.White;
            lblAdminTitle.Location = new Point(30, 165);
            lblAdminTitle.Name = "lblAdminTitle";
            lblAdminTitle.Size = new Size(280, 140);
            lblAdminTitle.TabIndex = 1;
            lblAdminTitle.Text = "Admin Portal.";
            lblAdminTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblAdminTitle.Click += label2_Click;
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
            lblDescription.Text = "Manage donors and donations.";
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.ForeColor = Color.FromArgb(183, 191, 205);
            lblFooter.Location = new Point(35, 579);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(224, 23);
            lblFooter.TabIndex = 3;
            lblFooter.Text = "Donor Management System";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(67, 80, 102);
            pnlDivider.Location = new Point(35, 566);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(0, 0);
            pnlDivider.TabIndex = 4;
            // 
            // pnlAdminSidebar
            // 
            pnlAdminSidebar.BackColor = Color.FromArgb(23, 33, 51);
            pnlAdminSidebar.Controls.Add(paneldivider);
            pnlAdminSidebar.Controls.Add(pnlDivider);
            pnlAdminSidebar.Controls.Add(lblFooter);
            pnlAdminSidebar.Controls.Add(lblDescription);
            pnlAdminSidebar.Controls.Add(lblAdminTitle);
            pnlAdminSidebar.Controls.Add(lblLogo);
            pnlAdminSidebar.Dock = DockStyle.Left;
            pnlAdminSidebar.Location = new Point(0, 0);
            pnlAdminSidebar.Name = "pnlAdminSidebar";
            pnlAdminSidebar.Size = new Size(350, 636);
            pnlAdminSidebar.TabIndex = 0;
            pnlAdminSidebar.Paint += pnlAdminSidebar_Paint;
            // 
            // paneldivider
            // 
            paneldivider.BackColor = Color.FromArgb(67, 80, 102);
            paneldivider.Location = new Point(35, 566);
            paneldivider.Name = "paneldivider";
            paneldivider.Size = new Size(280, 2);
            paneldivider.TabIndex = 5;
            // 
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.BackColor = Color.Transparent;
            lblAccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.FromArgb(84, 28, 48);
            lblAccess.Location = new Point(500, 100);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(192, 23);
            lblAccess.TabIndex = 1;
            lblAccess.Text = "A D M I N   A C C E S S";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Georgia", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(23, 33, 51);
            lblWelcome.Location = new Point(495, 140);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(420, 58);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome, Admin.";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.BackColor = Color.Transparent;
            lblInstruction.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.FromArgb(82, 102, 117);
            lblInstruction.Location = new Point(500, 210);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(319, 28);
            lblInstruction.TabIndex = 3;
            lblInstruction.Text = "Please select an option to continue.";
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.BackColor = Color.FromArgb(23, 33, 51);
            btnAdminLogin.Cursor = Cursors.Hand;
            btnAdminLogin.FlatAppearance.BorderSize = 0;
            btnAdminLogin.FlatStyle = FlatStyle.Flat;
            btnAdminLogin.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminLogin.ForeColor = Color.White;
            btnAdminLogin.Location = new Point(500, 280);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(460, 65);
            btnAdminLogin.TabIndex = 4;
            btnAdminLogin.Text = "Admin Login";
            btnAdminLogin.UseVisualStyleBackColor = false;
            btnAdminLogin.Click += btnAdminLogin_Click;
            // 
            // btnRegisterAdmin
            // 
            btnRegisterAdmin.BackColor = Color.FromArgb(84, 28, 48);
            btnRegisterAdmin.Cursor = Cursors.Hand;
            btnRegisterAdmin.FlatAppearance.BorderSize = 0;
            btnRegisterAdmin.FlatStyle = FlatStyle.Flat;
            btnRegisterAdmin.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterAdmin.ForeColor = Color.White;
            btnRegisterAdmin.Location = new Point(500, 365);
            btnRegisterAdmin.Name = "btnRegisterAdmin";
            btnRegisterAdmin.Size = new Size(460, 65);
            btnRegisterAdmin.TabIndex = 5;
            btnRegisterAdmin.Text = "Register Admin";
            btnRegisterAdmin.UseVisualStyleBackColor = false;
            btnRegisterAdmin.Click += btnRegisterAdmin_Click;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(23, 33, 51);
            btnBack.Location = new Point(500, 543);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 40);
            btnBack.TabIndex = 6;
            btnBack.Text = "← Back to Home";
            btnBack.TextAlign = ContentAlignment.MiddleLeft;
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // AdminPortal
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1105, 636);
            Controls.Add(btnBack);
            Controls.Add(btnRegisterAdmin);
            Controls.Add(btnAdminLogin);
            Controls.Add(lblInstruction);
            Controls.Add(lblWelcome);
            Controls.Add(lblAccess);
            Controls.Add(pnlAdminSidebar);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "AdminPortal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Portal";
            pnlAdminSidebar.ResumeLayout(false);
            pnlAdminSidebar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogo;
        private Label lblAdminTitle;
        private Label lblDescription;
        private Label lblFooter;
        private Panel pnlDivider;
        private Panel pnlAdminSidebar;
        private Panel paneldivider;
        private Label lblAccess;
        private Label lblWelcome;
        private Label lblInstruction;
        private Button btnAdminLogin;
        private Button btnRegisterAdmin;
        private Button btnBack;
    }
}