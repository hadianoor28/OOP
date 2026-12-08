namespace FirstDesktopApp
{
    partial class AdminRegister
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
            pnlRegisterCard = new Panel();
            btnBack = new Button();
            btnRegister = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblPassword = new Label();
            lblUsername = new Label();
            lblInstruction = new Label();
            lblSignIn = new Label();
            lblAccess = new Label();
            pnlHeader = new Panel();
            lblPortal = new Label();
            lblLogo = new Label();
            lblFooter = new Label();
            pnlRegisterCard.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRegisterCard
            // 
            pnlRegisterCard.BackColor = Color.FromArgb(245, 245, 247);
            pnlRegisterCard.Controls.Add(btnBack);
            pnlRegisterCard.Controls.Add(btnRegister);
            pnlRegisterCard.Controls.Add(txtPassword);
            pnlRegisterCard.Controls.Add(txtUsername);
            pnlRegisterCard.Controls.Add(lblPassword);
            pnlRegisterCard.Controls.Add(lblUsername);
            pnlRegisterCard.Controls.Add(lblInstruction);
            pnlRegisterCard.Controls.Add(lblSignIn);
            pnlRegisterCard.Controls.Add(lblAccess);
            pnlRegisterCard.Location = new Point(322, 110);
            pnlRegisterCard.Name = "pnlRegisterCard";
            pnlRegisterCard.Size = new Size(440, 490);
            pnlRegisterCard.TabIndex = 4;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.FromArgb(84, 28, 48);
            btnBack.Location = new Point(40, 435);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(360, 35);
            btnBack.TabIndex = 9;
            btnBack.Text = "← Back to Admin Portal";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(84, 28, 48);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(40, 365);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(360, 45);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register Admin";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(23, 33, 51);
            txtPassword.Location = new Point(40, 280);
            txtPassword.MaxLength = 30;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(360, 34);
            txtPassword.TabIndex = 6;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.FromArgb(23, 33, 51);
            txtUsername.Location = new Point(41, 200);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(360, 34);
            txtUsername.TabIndex = 5;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(23, 33, 51);
            lblPassword.Location = new Point(40, 250);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(90, 25);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(23, 33, 51);
            lblUsername.Location = new Point(40, 170);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(96, 25);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username";
            // 
            // lblInstruction
            // 
            lblInstruction.BackColor = Color.Transparent;
            lblInstruction.ForeColor = Color.FromArgb(104, 113, 130);
            lblInstruction.Location = new Point(30, 120);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(380, 30);
            lblInstruction.TabIndex = 2;
            lblInstruction.Text = "Enter your details to register.";
            lblInstruction.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSignIn
            // 
            lblSignIn.BackColor = Color.Transparent;
            lblSignIn.Font = new Font("Georgia", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignIn.ForeColor = Color.FromArgb(23, 33, 51);
            lblSignIn.Location = new Point(30, 55);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(380, 60);
            lblSignIn.TabIndex = 1;
            lblSignIn.Text = "Create account.";
            lblSignIn.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAccess
            // 
            lblAccess.BackColor = Color.Transparent;
            lblAccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.FromArgb(84, 28, 48);
            lblAccess.Location = new Point(30, 25);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(380, 25);
            lblAccess.TabIndex = 0;
            lblAccess.Text = "R E G I S T R A T I O N";
            lblAccess.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 33, 51);
            pnlHeader.Controls.Add(lblPortal);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1082, 80);
            pnlHeader.TabIndex = 3;
            // 
            // lblPortal
            // 
            lblPortal.AutoSize = true;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(920, 28);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(156, 23);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Admin Registration";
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
            // lblFooter
            // 
            lblFooter.BackColor = Color.Transparent;
            lblFooter.ForeColor = Color.FromArgb(82, 102, 117);
            lblFooter.Location = new Point(327, 550);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(440, 30);
            lblFooter.TabIndex = 5;
            lblFooter.Text = "Donor Management System | Version 1.0";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AdminRegister
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1082, 733);
            Controls.Add(pnlRegisterCard);
            Controls.Add(pnlHeader);
            Controls.Add(lblFooter);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "AdminRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Registration";
            pnlRegisterCard.ResumeLayout(false);
            pnlRegisterCard.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRegisterCard;
        private Button btnBack;
        private Button btnRegister;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label lblPassword;
        private Label lblUsername;
        private Label lblInstruction;
        private Label lblSignIn;
        private Label lblAccess;
        private Panel pnlHeader;
        private Label lblPortal;
        private Label lblLogo;
        private Label lblFooter;
    }
}