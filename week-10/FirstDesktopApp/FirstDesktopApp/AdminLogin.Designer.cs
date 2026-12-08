namespace FirstDesktopApp
{
    partial class AdminLogin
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
            btnBack = new Button();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblPassword = new Label();
            lblUsername = new Label();
            lblInstruction = new Label();
            lblSignIn = new Label();
            lblAccess = new Label();
            lblFooter = new Label();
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
            pnlHeader.Size = new Size(1105, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblPortal
            // 
            lblPortal.AutoSize = true;
            lblPortal.BackColor = Color.Transparent;
            lblPortal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPortal.ForeColor = Color.FromArgb(183, 191, 205);
            lblPortal.Location = new Point(920, 28);
            lblPortal.Name = "lblPortal";
            lblPortal.Size = new Size(126, 28);
            lblPortal.TabIndex = 1;
            lblPortal.Text = "Admin Portal";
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
            pnlLoginCard.Controls.Add(btnBack);
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(txtUsername);
            pnlLoginCard.Controls.Add(lblPassword);
            pnlLoginCard.Controls.Add(lblUsername);
            pnlLoginCard.Controls.Add(lblInstruction);
            pnlLoginCard.Controls.Add(lblSignIn);
            pnlLoginCard.Controls.Add(lblAccess);
            pnlLoginCard.Location = new Point(327, 125);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(440, 490);
            pnlLoginCard.TabIndex = 1;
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
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(23, 33, 51);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 365);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(360, 45);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(23, 33, 51);
            txtPassword.Location = new Point(40, 280);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(360, 34);
            txtPassword.TabIndex = 6;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.FromArgb(23, 33, 51);
            txtUsername.Location = new Point(41, 200);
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
            lblInstruction.Text = "Enter your credentials to continue.";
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
            lblSignIn.Text = "Sign in.";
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
            lblAccess.Text = "A D M I N   A C C E S S";
            lblAccess.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFooter
            // 
            lblFooter.BackColor = Color.Transparent;
            lblFooter.ForeColor = Color.FromArgb(82, 102, 117);
            lblFooter.Location = new Point(327, 680);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(440, 30);
            lblFooter.TabIndex = 2;
            lblFooter.Text = "Donor Management System | Version 1.0";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AdminLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1105, 751);
            Controls.Add(lblFooter);
            Controls.Add(pnlLoginCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Login";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlLoginCard;
        private Label lblPortal;
        private Label lblLogo;
        private Label lblInstruction;
        private Label lblSignIn;
        private Label lblAccess;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label lblPassword;
        private Label lblUsername;
        private Button btnBack;
        private Button btnLogin;
        private Label lblFooter;
    }
}