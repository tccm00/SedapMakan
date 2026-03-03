namespace SedapMakanIOOP
{
    partial class UpdateUserProfileForm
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
            label4 = new Label();
            btnUpdate = new Button();
            btnSearch = new Button();
            Edot = new Label();
            txtEditWallet = new TextBox();
            label3 = new Label();
            txtEditRole = new TextBox();
            label2 = new Label();
            txtEditName = new TextBox();
            label1 = new Label();
            txtSearchEmail = new TextBox();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(692, 404);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(88, 32);
            btnExit.TabIndex = 24;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveBorder;
            label4.Location = new Point(266, 69);
            label4.Name = "label4";
            label4.Size = new Size(274, 40);
            label4.TabIndex = 23;
            label4.Text = "Update Users Here";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(421, 318);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(119, 45);
            btnUpdate.TabIndex = 22;
            btnUpdate.Text = "Update User";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(276, 318);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(119, 45);
            btnSearch.TabIndex = 21;
            btnSearch.Text = "Search For User";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Edot
            // 
            Edot.AutoSize = true;
            Edot.Location = new Point(152, 266);
            Edot.Name = "Edot";
            Edot.Size = new Size(243, 15);
            Edot.TabIndex = 20;
            Edot.Text = "Please Enter The New Wallet Amount Here :  ";
            // 
            // txtEditWallet
            // 
            txtEditWallet.Location = new Point(421, 263);
            txtEditWallet.Name = "txtEditWallet";
            txtEditWallet.Size = new Size(147, 23);
            txtEditWallet.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(212, 214);
            label3.Name = "label3";
            label3.Size = new Size(183, 15);
            label3.TabIndex = 18;
            label3.Text = "Please Enter The New Role Here : ";
            // 
            // txtEditRole
            // 
            txtEditRole.Location = new Point(421, 212);
            txtEditRole.Name = "txtEditRole";
            txtEditRole.Size = new Size(147, 23);
            txtEditRole.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 171);
            label2.Name = "label2";
            label2.Size = new Size(192, 15);
            label2.TabIndex = 16;
            label2.Text = "Please Enter The New Name Here : ";
            // 
            // txtEditName
            // 
            txtEditName.Location = new Point(421, 170);
            txtEditName.Name = "txtEditName";
            txtEditName.Size = new Size(147, 23);
            txtEditName.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(129, 131);
            label1.Name = "label1";
            label1.Size = new Size(273, 15);
            label1.TabIndex = 14;
            label1.Text = "Please Enter Email For The User You  Want To Edit :";
            // 
            // txtSearchEmail
            // 
            txtSearchEmail.Location = new Point(421, 130);
            txtSearchEmail.Name = "txtSearchEmail";
            txtSearchEmail.Size = new Size(147, 23);
            txtSearchEmail.TabIndex = 13;
            // 
            // UpdateUserProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(792, 448);
            Controls.Add(btnExit);
            Controls.Add(label4);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(Edot);
            Controls.Add(txtEditWallet);
            Controls.Add(label3);
            Controls.Add(txtEditRole);
            Controls.Add(label2);
            Controls.Add(txtEditName);
            Controls.Add(label1);
            Controls.Add(txtSearchEmail);
            DoubleBuffered = true;
            Name = "UpdateUserProfileForm";
            Text = "UpdateUserProfileForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Label label4;
        private Button btnUpdate;
        private Button btnSearch;
        private Label Edot;
        private TextBox txtEditWallet;
        private Label label3;
        private TextBox txtEditRole;
        private Label label2;
        private TextBox txtEditName;
        private Label label1;
        private TextBox txtSearchEmail;
    }
}