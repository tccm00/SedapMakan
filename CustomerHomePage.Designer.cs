namespace SedapMakanIOOP
{
    partial class CustomerHomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerHomePage));
            lblWelcome = new Label();
            btnBrowseMenu = new Button();
            btnTopUp = new Button();
            btnViewOrders = new Button();
            btnFeedback = new Button();
            btnLogout = new Button();
            lblBalance = new Label();
            btnEditProfile = new Button();
            pictureBox1 = new PictureBox();
            btnRequestRefund = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(320, 144);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(60, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // btnBrowseMenu
            // 
            btnBrowseMenu.Location = new Point(272, 198);
            btnBrowseMenu.Name = "btnBrowseMenu";
            btnBrowseMenu.Size = new Size(91, 23);
            btnBrowseMenu.TabIndex = 1;
            btnBrowseMenu.Text = "Browse Menu";
            btnBrowseMenu.UseVisualStyleBackColor = true;
            btnBrowseMenu.Click += btnBrowseMenu_Click;
            // 
            // btnTopUp
            // 
            btnTopUp.Location = new Point(417, 198);
            btnTopUp.Name = "btnTopUp";
            btnTopUp.Size = new Size(103, 23);
            btnTopUp.TabIndex = 2;
            btnTopUp.Text = "Top-Up Wallet";
            btnTopUp.UseVisualStyleBackColor = true;
            btnTopUp.Click += btnTopUp_Click;
            // 
            // btnViewOrders
            // 
            btnViewOrders.Location = new Point(272, 247);
            btnViewOrders.Name = "btnViewOrders";
            btnViewOrders.Size = new Size(91, 23);
            btnViewOrders.TabIndex = 3;
            btnViewOrders.Text = "My Orders";
            btnViewOrders.UseVisualStyleBackColor = true;
            btnViewOrders.Click += btnViewOrders_Click;
            // 
            // btnFeedback
            // 
            btnFeedback.Location = new Point(417, 247);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(103, 23);
            btnFeedback.TabIndex = 4;
            btnFeedback.Text = "Send Feedback";
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(417, 298);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 23);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(530, 117);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(132, 15);
            lblBalance.TabIndex = 6;
            lblBalance.Text = "Wallet Ballance: RM0.00";
            // 
            // btnEditProfile
            // 
            btnEditProfile.Location = new Point(539, 140);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(113, 23);
            btnEditProfile.TabIndex = 7;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = true;
            btnEditProfile.Click += btnEditProfile_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(801, 451);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnRequestRefund
            // 
            btnRequestRefund.Location = new Point(272, 298);
            btnRequestRefund.Name = "btnRequestRefund";
            btnRequestRefund.Size = new Size(91, 23);
            btnRequestRefund.TabIndex = 9;
            btnRequestRefund.Text = "Refund";
            btnRequestRefund.UseVisualStyleBackColor = true;
            btnRequestRefund.Click += btnRequestRefund_Click;
            // 
            // CustomerHomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRequestRefund);
            Controls.Add(btnEditProfile);
            Controls.Add(lblBalance);
            Controls.Add(btnLogout);
            Controls.Add(btnFeedback);
            Controls.Add(btnViewOrders);
            Controls.Add(btnTopUp);
            Controls.Add(btnBrowseMenu);
            Controls.Add(lblWelcome);
            Controls.Add(pictureBox1);
            Name = "CustomerHomePage";
            Text = "CustomerHomePage";
            Load += CustomerHomePage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnBrowseMenu;
        private Button btnTopUp;
        private Button btnViewOrders;
        private Button btnFeedback;
        private Button btnLogout;
        private Label lblBalance;
        private Button btnEditProfile;
        private PictureBox pictureBox1;
        private Button btnRequestRefund;
    }
}