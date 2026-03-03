namespace SedapMakanIOOP
{
    partial class EWalletReportForm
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
            label1 = new Label();
            dgvWallet = new DataGridView();
            btnViewUsage = new Button();
            btnViewTopup = new Button();
            cboCustomer = new ComboBox();
            cboMonth = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvWallet).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(933, 632);
            btnExit.Margin = new Padding(4, 5, 4, 5);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(126, 53);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.Location = new Point(346, 82);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(473, 60);
            label1.TabIndex = 20;
            label1.Text = "E-Wallet Report Form";
            // 
            // dgvWallet
            // 
            dgvWallet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWallet.Location = new Point(17, 207);
            dgvWallet.Margin = new Padding(4, 5, 4, 5);
            dgvWallet.Name = "dgvWallet";
            dgvWallet.RowHeadersWidth = 62;
            dgvWallet.Size = new Size(646, 392);
            dgvWallet.TabIndex = 19;
            // 
            // btnViewUsage
            // 
            btnViewUsage.Location = new Point(714, 494);
            btnViewUsage.Margin = new Padding(4, 5, 4, 5);
            btnViewUsage.Name = "btnViewUsage";
            btnViewUsage.Size = new Size(154, 72);
            btnViewUsage.TabIndex = 18;
            btnViewUsage.Text = "View Usage Amount";
            btnViewUsage.UseVisualStyleBackColor = true;
            btnViewUsage.Click += btnViewUsage_Click;
            // 
            // btnViewTopup
            // 
            btnViewTopup.Location = new Point(714, 396);
            btnViewTopup.Margin = new Padding(4, 5, 4, 5);
            btnViewTopup.Name = "btnViewTopup";
            btnViewTopup.Size = new Size(154, 72);
            btnViewTopup.TabIndex = 17;
            btnViewTopup.Text = "View Topup Amount";
            btnViewTopup.UseVisualStyleBackColor = true;
            btnViewTopup.Click += btnViewTopup_Click;
            // 
            // cboCustomer
            // 
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(691, 329);
            cboCustomer.Margin = new Padding(4, 5, 4, 5);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(203, 33);
            cboCustomer.TabIndex = 16;
            cboCustomer.Text = "Choose The Customer";
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            // 
            // cboMonth
            // 
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new Point(691, 261);
            cboMonth.Margin = new Padding(4, 5, 4, 5);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(203, 33);
            cboMonth.TabIndex = 14;
            cboMonth.Text = "Choose The Month";
            cboMonth.SelectedIndexChanged += cboMonth_SelectedIndexChanged;
            // 
            // EWalletReportForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1079, 708);
            Controls.Add(btnExit);
            Controls.Add(label1);
            Controls.Add(dgvWallet);
            Controls.Add(btnViewUsage);
            Controls.Add(btnViewTopup);
            Controls.Add(cboCustomer);
            Controls.Add(cboMonth);
            DoubleBuffered = true;
            Margin = new Padding(4, 5, 4, 5);
            Name = "EWalletReportForm";
            Text = "EWalletReportForm";
            ((System.ComponentModel.ISupportInitialize)dgvWallet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Label label1;
        private DataGridView dgvWallet;
        private Button btnViewUsage;
        private Button btnViewTopup;
        private ComboBox cboCustomer;
        private ComboBox cboMonth;
    }
}