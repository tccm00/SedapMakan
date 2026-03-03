namespace SedapMakanIOOP
{
    partial class ChefDashboard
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
            btnUpdate = new Button();
            btnViewOrder = new Button();
            btnManageMenu = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(342, 118);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(146, 47);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update Profile";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnViewOrder
            // 
            btnViewOrder.Location = new Point(172, 190);
            btnViewOrder.Margin = new Padding(3, 2, 3, 2);
            btnViewOrder.Name = "btnViewOrder";
            btnViewOrder.Size = new Size(146, 47);
            btnViewOrder.TabIndex = 4;
            btnViewOrder.Text = "View Order";
            btnViewOrder.UseVisualStyleBackColor = true;
            btnViewOrder.Click += btnViewOrder_Click;
            // 
            // btnManageMenu
            // 
            btnManageMenu.Location = new Point(172, 118);
            btnManageMenu.Margin = new Padding(3, 2, 3, 2);
            btnManageMenu.Name = "btnManageMenu";
            btnManageMenu.Size = new Size(146, 47);
            btnManageMenu.TabIndex = 3;
            btnManageMenu.Text = "Manage Menu";
            btnManageMenu.UseVisualStyleBackColor = true;
            btnManageMenu.Click += btnManageMenu_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(342, 190);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(146, 47);
            btnExit.TabIndex = 6;
            btnExit.Text = "Log Out";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // ChefDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(688, 371);
            Controls.Add(btnExit);
            Controls.Add(btnUpdate);
            Controls.Add(btnViewOrder);
            Controls.Add(btnManageMenu);
            DoubleBuffered = true;
            Name = "ChefDashboard";
            Text = "ChefDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnUpdate;
        private Button btnViewOrder;
        private Button btnManageMenu;
        private Button btnExit;
    }
}