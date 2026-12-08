namespace FirstDesktopApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAdmin = new Button();
            lblHeading = new Label();
            lblTagline = new Label();
            btnDonor = new Button();
            pnlSidebar = new Panel();
            lblVersion = new Label();
            btnExit = new Button();
            btnHome = new Button();
            pnlDivider = new Panel();
            lblSubtitle = new Label();
            lblLogo = new Label();
            lblWelcome = new Label();
            lblInstruction = new Label();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.FromArgb(23, 33, 51);
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.Location = new Point(270, 290);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(280, 145);
            btnAdmin.TabIndex = 0;
            btnAdmin.Text = "ADMIN PORTAL";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += button1_Click;
            btnAdmin.MouseLeave += button1_MouseLeave;
            btnAdmin.MouseHover += button1_MouseHover;
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Georgia", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.FromArgb(23, 33, 51);
            lblHeading.Location = new Point(260, 90);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(680, 65);
            lblHeading.TabIndex = 2;
            lblHeading.Text = "Donor Management System";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = Color.Transparent;
            lblTagline.ForeColor = Color.FromArgb(104, 113, 130);
            lblTagline.Location = new Point(270, 160);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(242, 23);
            lblTagline.TabIndex = 3;
            lblTagline.Text = "Small acts. Meaningful impact.";
            lblTagline.Click += label2_Click;
            // 
            // btnDonor
            // 
            btnDonor.BackColor = Color.FromArgb(84, 28, 48);
            btnDonor.Cursor = Cursors.Hand;
            btnDonor.FlatAppearance.BorderSize = 0;
            btnDonor.FlatStyle = FlatStyle.Flat;
            btnDonor.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDonor.ForeColor = Color.White;
            btnDonor.Location = new Point(580, 290);
            btnDonor.Name = "btnDonor";
            btnDonor.Size = new Size(280, 145);
            btnDonor.TabIndex = 4;
            btnDonor.Text = "DONOR PORTAL";
            btnDonor.UseVisualStyleBackColor = false;
            btnDonor.Click += button2_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(23, 33, 51);
            pnlSidebar.Controls.Add(lblVersion);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(pnlDivider);
            pnlSidebar.Controls.Add(lblSubtitle);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 553);
            pnlSidebar.TabIndex = 5;
            pnlSidebar.Paint += panel1_Paint;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.Transparent;
            lblVersion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = Color.FromArgb(183, 191, 205);
            lblVersion.Location = new Point(25, 510);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(80, 20);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "Version 1.0";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(84, 28, 48);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(25, 467);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(170, 40);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(48, 61, 82);
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(25, 190);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(170, 45);
            btnHome.TabIndex = 3;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(67, 80, 102);
            pnlDivider.Location = new Point(25, 165);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(170, 2);
            pnlDivider.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(183, 191, 205);
            lblSubtitle.Location = new Point(25, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(181, 50);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Donor Management System";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 31.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(25, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(164, 62);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "dms.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(84, 28, 48);
            lblWelcome.Location = new Point(270, 60);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(124, 23);
            lblWelcome.TabIndex = 6;
            lblWelcome.Text = "W E L C O M E";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.FromArgb(23, 33, 51);
            lblInstruction.Location = new Point(270, 250);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(250, 25);
            lblInstruction.TabIndex = 7;
            lblInstruction.Text = "Select your portal to continue.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(982, 553);
            Controls.Add(lblInstruction);
            Controls.Add(lblWelcome);
            Controls.Add(pnlSidebar);
            Controls.Add(btnDonor);
            Controls.Add(lblTagline);
            Controls.Add(lblHeading);
            Controls.Add(btnAdmin);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Donor Management System";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdmin;
        private Label lblHeading;
        private Label lblTagline;
        private Button btnDonor;
        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblSubtitle;
        private Panel pnlDivider;
        private Button btnHome;
        private Label lblWelcome;
        private Label lblInstruction;
        private Button btnExit;
        private Label lblVersion;
    }
}
