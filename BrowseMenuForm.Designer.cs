namespace SedapMakanIOOP
{
    partial class BrowseMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BrowseMenuForm));
            dgvMenu = new DataGridView();
            btnViewCart = new Button();
            btnBackCustomerHomePage = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvMenu
            // 
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Location = new Point(94, 52);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.Size = new Size(616, 320);
            dgvMenu.TabIndex = 0;
            dgvMenu.CellContentClick += dgvMenu_CellContentClick;
            // 
            // btnViewCart
            // 
            btnViewCart.Location = new Point(628, 378);
            btnViewCart.Name = "btnViewCart";
            btnViewCart.Size = new Size(82, 23);
            btnViewCart.TabIndex = 1;
            btnViewCart.Text = "View Cart";
            btnViewCart.UseVisualStyleBackColor = true;
            btnViewCart.Click += btnViewCart_Click;
            // 
            // btnBackCustomerHomePage
            // 
            btnBackCustomerHomePage.Location = new Point(94, 378);
            btnBackCustomerHomePage.Name = "btnBackCustomerHomePage";
            btnBackCustomerHomePage.Size = new Size(144, 23);
            btnBackCustomerHomePage.TabIndex = 2;
            btnBackCustomerHomePage.Text = "Back To Home Page";
            btnBackCustomerHomePage.UseVisualStyleBackColor = true;
            btnBackCustomerHomePage.Click += btnBackCustomerHomePage_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(801, 455);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // BrowseMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBackCustomerHomePage);
            Controls.Add(btnViewCart);
            Controls.Add(dgvMenu);
            Controls.Add(pictureBox1);
            Name = "BrowseMenuForm";
            Text = "BrowseMenuForm";
            Load += BrowseMenuForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMenu;
        private Button btnViewCart;
        private Button btnBackCustomerHomePage;
        private PictureBox pictureBox1;
    }
}