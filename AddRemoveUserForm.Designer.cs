namespace SedapMakanIOOP
{
    partial class AddRemoveUserForm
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
            label6 = new Label();
            txtPassword = new TextBox();
            btnExit = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnRemove = new Button();
            btnAdd = new Button();
            txtWallet = new TextBox();
            cboRole = new ComboBox();
            txtEmail = new TextBox();
            txtName = new TextBox();
            lstUsers = new ListBox();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(411, 186);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 29;
            label6.Text = "Password :";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(505, 184);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(121, 23);
            txtPassword.TabIndex = 28;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(652, 378);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(88, 32);
            btnExit.TabIndex = 27;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveBorder;
            label5.Location = new Point(220, 53);
            label5.Name = "label5";
            label5.Size = new Size(340, 40);
            label5.TabIndex = 26;
            label5.Text = "Add Or Remove A User ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(440, 261);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 25;
            label4.Text = "Role :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(430, 224);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 24;
            label3.Text = "Wallet :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(430, 145);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 23;
            label2.Text = "Email :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(430, 106);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 22;
            label1.Text = "Name :";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(538, 301);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(99, 46);
            btnRemove.TabIndex = 21;
            btnRemove.Text = "Remove An Existing User";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(426, 301);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(99, 46);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Add A New User";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtWallet
            // 
            txtWallet.Location = new Point(505, 221);
            txtWallet.Name = "txtWallet";
            txtWallet.Size = new Size(121, 23);
            txtWallet.TabIndex = 18;
            // 
            // cboRole
            // 
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(505, 256);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(121, 23);
            cboRole.TabIndex = 17;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(505, 142);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(121, 23);
            txtEmail.TabIndex = 16;
            // 
            // txtName
            // 
            txtName.Location = new Point(505, 103);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 23);
            txtName.TabIndex = 15;
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.ItemHeight = 15;
            lstUsers.Location = new Point(47, 106);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(347, 244);
            lstUsers.TabIndex = 30;
            lstUsers.SelectedIndexChanged += lstUser_SelectedIndexChanged;
            // 
            // AddRemoveUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(752, 422);
            Controls.Add(lstUsers);
            Controls.Add(label6);
            Controls.Add(txtPassword);
            Controls.Add(btnExit);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(txtWallet);
            Controls.Add(cboRole);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            DoubleBuffered = true;
            Name = "AddRemoveUserForm";
            Text = "AddRemoveUserForm";
            Load += AddRemoveUserForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private TextBox txtPassword;
        private Button btnExit;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnRemove;
        private Button btnAdd;
        private TextBox txtWallet;
        private ComboBox cboRole;
        private TextBox txtEmail;
        private TextBox txtName;
        private ListBox lstUsers;
    }
}