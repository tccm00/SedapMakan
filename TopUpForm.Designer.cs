namespace SedapMakanIOOP
{
    partial class TopUpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TopUpForm));
            label2 = new Label();
            txtAmount = new TextBox();
            cmbTopUpMethod = new ComboBox();
            label1 = new Label();
            btnTopUp = new Button();
            pictureBox1 = new PictureBox();
            btnBackCustomerHomePage = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(225, 157);
            label2.Name = "label2";
            label2.Size = new Size(152, 15);
            label2.TabIndex = 0;
            label2.Text = "Enter Amount to Top Up ：";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(407, 154);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(121, 23);
            txtAmount.TabIndex = 1;
            // 
            // cmbTopUpMethod
            // 
            cmbTopUpMethod.FormattingEnabled = true;
            cmbTopUpMethod.Location = new Point(407, 209);
            cmbTopUpMethod.Name = "cmbTopUpMethod";
            cmbTopUpMethod.Size = new Size(121, 23);
            cmbTopUpMethod.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(225, 209);
            label1.Name = "label1";
            label1.Size = new Size(132, 15);
            label1.TabIndex = 4;
            label1.Text = "Select Top-Up Method :";
            // 
            // btnTopUp
            // 
            btnTopUp.Location = new Point(441, 270);
            btnTopUp.Name = "btnTopUp";
            btnTopUp.Size = new Size(75, 23);
            btnTopUp.TabIndex = 5;
            btnTopUp.Text = "Top-Up";
            btnTopUp.UseVisualStyleBackColor = true;
            btnTopUp.Click += btnTopUp_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(801, 455);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnBackCustomerHomePage
            // 
            btnBackCustomerHomePage.Location = new Point(225, 270);
            btnBackCustomerHomePage.Name = "btnBackCustomerHomePage";
            btnBackCustomerHomePage.Size = new Size(132, 23);
            btnBackCustomerHomePage.TabIndex = 7;
            btnBackCustomerHomePage.Text = "Back To Home Page";
            btnBackCustomerHomePage.UseVisualStyleBackColor = true;
            btnBackCustomerHomePage.Click += btnBackCustomerHomePage_Click;
            // 
            // TopUpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBackCustomerHomePage);
            Controls.Add(btnTopUp);
            Controls.Add(label1);
            Controls.Add(cmbTopUpMethod);
            Controls.Add(txtAmount);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Name = "TopUpForm";
            Text = "TopUpForm";
            Load += TopUpForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtAmount;
        private ComboBox cmbTopUpMethod;
        private Label label1;
        private Button btnTopUp;
        private PictureBox pictureBox1;
        private Button btnBackCustomerHomePage;
    }
}