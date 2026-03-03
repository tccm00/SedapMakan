namespace SedapMakanIOOP
{
    partial class ManageMenu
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
            btnDelete = new Button();
            btnEdit = new Button();
            chkAvailable = new CheckBox();
            dgvMenu = new DataGridView();
            btnAdd = new Button();
            lblPrice = new Label();
            lblCategory = new Label();
            lblName = new Label();
            txtPrice = new TextBox();
            txtCategory = new TextBox();
            txtName = new TextBox();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(620, 277);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 22);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(508, 277);
            btnEdit.Margin = new Padding(3, 2, 3, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 22);
            btnEdit.TabIndex = 20;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.FlatStyle = FlatStyle.Popup;
            chkAvailable.Location = new Point(416, 230);
            chkAvailable.Margin = new Padding(3, 2, 3, 2);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(72, 19);
            chkAvailable.TabIndex = 19;
            chkAvailable.Text = "Available";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // dgvMenu
            // 
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Location = new Point(73, 77);
            dgvMenu.Margin = new Padding(3, 2, 3, 2);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.RowHeadersWidth = 51;
            dgvMenu.Size = new Size(304, 296);
            dgvMenu.TabIndex = 18;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(394, 277);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(82, 22);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(416, 193);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(33, 15);
            lblPrice.TabIndex = 16;
            lblPrice.Text = "Price";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(416, 146);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(55, 15);
            lblCategory.TabIndex = 15;
            lblCategory.Text = "Category";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(416, 102);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 14;
            lblName.Text = "Name";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(495, 188);
            txtPrice.Margin = new Padding(3, 2, 3, 2);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(160, 23);
            txtPrice.TabIndex = 13;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(495, 141);
            txtCategory.Margin = new Padding(3, 2, 3, 2);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(160, 23);
            txtCategory.TabIndex = 12;
            // 
            // txtName
            // 
            txtName.Location = new Point(495, 97);
            txtName.Margin = new Padding(3, 2, 3, 2);
            txtName.Name = "txtName";
            txtName.Size = new Size(160, 23);
            txtName.TabIndex = 11;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(701, 402);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 22;
            btnExit.Text = "Back";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // ManageMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(788, 437);
            Controls.Add(btnExit);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(chkAvailable);
            Controls.Add(dgvMenu);
            Controls.Add(btnAdd);
            Controls.Add(lblPrice);
            Controls.Add(lblCategory);
            Controls.Add(lblName);
            Controls.Add(txtPrice);
            Controls.Add(txtCategory);
            Controls.Add(txtName);
            DoubleBuffered = true;
            Name = "ManageMenu";
            Text = "ManageMenu";
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnEdit;
        private CheckBox chkAvailable;
        private DataGridView dgvMenu;
        private Button btnAdd;
        private Label lblPrice;
        private Label lblCategory;
        private Label lblName;
        private TextBox txtPrice;
        private TextBox txtCategory;
        private TextBox txtName;
        private Button btnExit;
    }
}