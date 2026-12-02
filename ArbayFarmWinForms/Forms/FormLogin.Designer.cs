namespace ArbayFarmWinForms.Forms
{
    partial class FormLogin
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
            panel1 = new Panel();
            panelBody = new Panel();
            lblError = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            label4 = new Label();
            txtUsername = new TextBox();
            label3 = new Label();
            panelHeader = new Panel();
            label1 = new Label();
            label2 = new Label();
            lblStatus = new Label();
            panel1.SuspendLayout();
            panelBody.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panelBody);
            panel1.Controls.Add(panelHeader);
            panel1.Location = new Point(267, 214);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 421);
            panel1.TabIndex = 0;
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.White;
            panelBody.Controls.Add(lblError);
            panelBody.Controls.Add(btnLogin);
            panelBody.Controls.Add(txtPassword);
            panelBody.Controls.Add(label4);
            panelBody.Controls.Add(txtUsername);
            panelBody.Controls.Add(label3);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(0, 124);
            panelBody.Margin = new Padding(3, 4, 3, 4);
            panelBody.Name = "panelBody";
            panelBody.Padding = new Padding(21, 16, 21, 16);
            panelBody.Size = new Size(384, 297);
            panelBody.TabIndex = 1;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(186, 26, 26);
            lblError.Location = new Point(21, 168);
            lblError.Name = "lblError";
            lblError.Size = new Size(343, 29);
            lblError.TabIndex = 4;
            lblError.Text = "Username atau password salah.";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 43, 18);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(21, 211);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(343, 48);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Masuk ke Sistem   →";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(255, 248, 248);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9F);
            txtPassword.Location = new Point(21, 131);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(343, 27);
            txtPassword.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(20, 30, 24);
            label4.Location = new Point(21, 103);
            label4.Name = "label4";
            label4.Size = new Size(73, 19);
            label4.TabIndex = 2;
            label4.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(235, 247, 236);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(21, 47);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(343, 27);
            txtUsername.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(20, 30, 24);
            label3.Location = new Point(21, 19);
            label3.Name = "label3";
            label3.Size = new Size(141, 19);
            label3.TabIndex = 0;
            label3.Text = "Username / ID Kasir";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 43, 18);
            panelHeader.Controls.Add(label1);
            panelHeader.Controls.Add(label2);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(384, 124);
            panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 33);
            label1.Name = "label1";
            label1.Size = new Size(384, 44);
            label1.TabIndex = 0;
            label1.Text = "ARBAY FARM POS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 8.5F);
            label2.ForeColor = Color.FromArgb(188, 239, 196);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(384, 33);
            label2.TabIndex = 1;
            label2.Text = "Masuk ke Sistem Kasir & Inventori";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Font = new Font("Segoe UI", 8F);
            lblStatus.ForeColor = Color.FromArgb(41, 107, 60);
            lblStatus.Location = new Point(0, 728);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1264, 43);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Arbay Farm POS     ·     Database PostgreSQL";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1264, 771);
            Controls.Add(lblStatus);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1264, 681);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ARBAY FARM POS — WORKSTATION AUTHENTICATION";
            panel1.ResumeLayout(false);
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panelHeader;
        private Panel panelBody;
        private Label lblStatus;
        private Label label1;
        private Label label3;
        private Label label2;
        private Button btnLogin;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtUsername;
        private Label lblError;
    }
}