namespace SedapMakanIOOP
{
    partial class AdminLoginForm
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
            lblStatus = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            lblAPassword = new Label();
            lblAEmail = new Label();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(348, 223);
            lblStatus.Margin = new Padding(2, 0, 2, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(72, 15);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Login Status";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(221, 215);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(105, 30);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(303, 181);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(153, 23);
            txtPassword.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(303, 155);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(153, 23);
            txtEmail.TabIndex = 8;
            // 
            // lblAPassword
            // 
            lblAPassword.AutoSize = true;
            lblAPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAPassword.Location = new Point(221, 182);
            lblAPassword.Name = "lblAPassword";
            lblAPassword.Size = new Size(60, 15);
            lblAPassword.TabIndex = 7;
            lblAPassword.Text = "Password:";
            // 
            // lblAEmail
            // 
            lblAEmail.AutoSize = true;
            lblAEmail.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAEmail.Location = new Point(204, 157);
            lblAEmail.Name = "lblAEmail";
            lblAEmail.Size = new Size(78, 15);
            lblAEmail.TabIndex = 6;
            lblAEmail.Text = "Admin Email:";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(542, 321);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(118, 23);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back To Main Page";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // AdminLoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_18_25_19_3109a97f;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(672, 356);
            Controls.Add(btnBack);
            Controls.Add(lblStatus);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblAPassword);
            Controls.Add(lblAEmail);
            Name = "AdminLoginForm";
            Text = "AdminLoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private Button btnLogin;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private Label lblAPassword;
        private Label lblAEmail;
        private Button btnBack;
    }
}