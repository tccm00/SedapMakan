namespace SedapMakanIOOP
{
    partial class UpdateOwnProfileForm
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
            btnExit = new Button();
            txtEmail = new TextBox();
            label6 = new Label();
            btnSaveChanges = new Button();
            lblEmail = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPassword = new TextBox();
            txtName = new TextBox();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(541, 329);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(88, 32);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(302, 125);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 23);
            txtEmail.TabIndex = 20;
            txtEmail.Text = " ";
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveBorder;
            label6.Location = new Point(154, 64);
            label6.Name = "label6";
            label6.Size = new Size(358, 40);
            label6.TabIndex = 19;
            label6.Text = "Update Your Own Profile";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Location = new Point(274, 259);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(117, 51);
            btnSaveChanges.TabIndex = 18;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(224, 128);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(69, 15);
            lblEmail.TabIndex = 17;
            lblEmail.Text = "Your Email :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(142, 204);
            label4.Name = "label4";
            label4.Size = new Size(147, 15);
            label4.TabIndex = 16;
            label4.Text = "Enter Your New Password :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 166);
            label2.Name = "label2";
            label2.Size = new Size(129, 15);
            label2.TabIndex = 14;
            label2.Text = "Enter Your New Name :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(194, 166);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 15;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(302, 203);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 23);
            txtPassword.TabIndex = 13;
            // 
            // txtName
            // 
            txtName.Location = new Point(304, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 23);
            txtName.TabIndex = 12;
            // 
            // UpdateOwnProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(641, 373);
            Controls.Add(btnExit);
            Controls.Add(txtEmail);
            Controls.Add(label6);
            Controls.Add(btnSaveChanges);
            Controls.Add(lblEmail);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtName);
            DoubleBuffered = true;
            Name = "UpdateOwnProfileForm";
            Text = "UpdateOwnProfileForm";
            Load += UpdateOwnProfileForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private TextBox txtEmail;
        private Label label6;
        private Button btnSaveChanges;
        private Label lblEmail;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox txtPassword;
        private TextBox txtName;
    }
}