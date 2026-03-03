namespace SedapMakanIOOP
{
    partial class AdminDashboard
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
            btnLogout = new Button();
            lblOptions = new Label();
            btnUpdateOwnProfile = new Button();
            btnEWalletReport = new Button();
            btnSalesReport = new Button();
            btnUpdateUserProfile = new Button();
            btnAddRemoveUser = new Button();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(413, 289);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(173, 48);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Log Out";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblOptions
            // 
            lblOptions.AutoSize = true;
            lblOptions.BackColor = Color.Transparent;
            lblOptions.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOptions.ForeColor = SystemColors.ActiveBorder;
            lblOptions.Location = new Point(197, 107);
            lblOptions.Name = "lblOptions";
            lblOptions.Size = new Size(384, 37);
            lblOptions.TabIndex = 12;
            lblOptions.Text = "Select Your Preferred Option";
            // 
            // btnUpdateOwnProfile
            // 
            btnUpdateOwnProfile.Location = new Point(209, 289);
            btnUpdateOwnProfile.Name = "btnUpdateOwnProfile";
            btnUpdateOwnProfile.Size = new Size(173, 48);
            btnUpdateOwnProfile.TabIndex = 11;
            btnUpdateOwnProfile.Text = "Edit Own Profile";
            btnUpdateOwnProfile.UseVisualStyleBackColor = true;
            btnUpdateOwnProfile.Click += btnUpdateOwnProfile_Click;
            // 
            // btnEWalletReport
            // 
            btnEWalletReport.Location = new Point(413, 225);
            btnEWalletReport.Name = "btnEWalletReport";
            btnEWalletReport.Size = new Size(173, 48);
            btnEWalletReport.TabIndex = 10;
            btnEWalletReport.Text = "E - Wallet Report";
            btnEWalletReport.UseVisualStyleBackColor = true;
            btnEWalletReport.Click += btnEWalletReport_Click;
            // 
            // btnSalesReport
            // 
            btnSalesReport.Location = new Point(413, 157);
            btnSalesReport.Name = "btnSalesReport";
            btnSalesReport.Size = new Size(173, 48);
            btnSalesReport.TabIndex = 9;
            btnSalesReport.Text = "View Sales Report";
            btnSalesReport.UseVisualStyleBackColor = true;
            btnSalesReport.Click += btnSalesReport_Click;
            // 
            // btnUpdateUserProfile
            // 
            btnUpdateUserProfile.Location = new Point(209, 220);
            btnUpdateUserProfile.Name = "btnUpdateUserProfile";
            btnUpdateUserProfile.Size = new Size(173, 48);
            btnUpdateUserProfile.TabIndex = 8;
            btnUpdateUserProfile.Text = "Update Existing User Profiles";
            btnUpdateUserProfile.UseVisualStyleBackColor = true;
            btnUpdateUserProfile.Click += btnUpdateUserProfile_Click;
            // 
            // btnAddRemoveUser
            // 
            btnAddRemoveUser.Location = new Point(209, 157);
            btnAddRemoveUser.Name = "btnAddRemoveUser";
            btnAddRemoveUser.Size = new Size(173, 48);
            btnAddRemoveUser.TabIndex = 7;
            btnAddRemoveUser.Text = "Add Or Remove User";
            btnAddRemoveUser.UseVisualStyleBackColor = true;
            btnAddRemoveUser.Click += btnAddRemoveUser_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(lblOptions);
            Controls.Add(btnUpdateOwnProfile);
            Controls.Add(btnEWalletReport);
            Controls.Add(btnSalesReport);
            Controls.Add(btnUpdateUserProfile);
            Controls.Add(btnAddRemoveUser);
            DoubleBuffered = true;
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogout;
        private Label lblOptions;
        private Button btnUpdateOwnProfile;
        private Button btnEWalletReport;
        private Button btnSalesReport;
        private Button btnUpdateUserProfile;
        private Button btnAddRemoveUser;
    }
}