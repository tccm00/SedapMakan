namespace SedapMakanIOOP
{
    partial class MainMainPage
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
            btnAdmin = new Button();
            btnCustomer = new Button();
            btnManager = new Button();
            btnChef = new Button();
            SuspendLayout();
            // 
            // btnAdmin
            // 
            btnAdmin.Location = new Point(245, 190);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(123, 72);
            btnAdmin.TabIndex = 0;
            btnAdmin.Text = "Admin";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Location = new Point(245, 313);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(123, 72);
            btnCustomer.TabIndex = 1;
            btnCustomer.Text = "Customer";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnManager
            // 
            btnManager.Location = new Point(410, 190);
            btnManager.Name = "btnManager";
            btnManager.Size = new Size(123, 72);
            btnManager.TabIndex = 2;
            btnManager.Text = "Manager";
            btnManager.UseVisualStyleBackColor = true;
            // 
            // btnChef
            // 
            btnChef.Location = new Point(410, 313);
            btnChef.Name = "btnChef";
            btnChef.Size = new Size(123, 72);
            btnChef.TabIndex = 3;
            btnChef.Text = "Chef";
            btnChef.UseVisualStyleBackColor = true;
            btnChef.Click += btnChef_Click;
            // 
            // MainMainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_18_25_19_3109a97f;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(794, 461);
            Controls.Add(btnChef);
            Controls.Add(btnManager);
            Controls.Add(btnCustomer);
            Controls.Add(btnAdmin);
            Name = "MainMainPage";
            Text = "MainMainPage";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAdmin;
        private Button btnCustomer;
        private Button btnManager;
        private Button btnChef;
    }
}