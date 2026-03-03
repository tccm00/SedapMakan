namespace SedapMakanIOOP
{
    partial class RefundRequest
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
            dgvOrders = new DataGridView();
            btnRequestRefund = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(47, 73);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.Size = new Size(429, 302);
            dgvOrders.TabIndex = 0;
            // 
            // btnRequestRefund
            // 
            btnRequestRefund.Location = new Point(516, 129);
            btnRequestRefund.Name = "btnRequestRefund";
            btnRequestRefund.Size = new Size(105, 41);
            btnRequestRefund.TabIndex = 1;
            btnRequestRefund.Text = "Refund";
            btnRequestRefund.UseVisualStyleBackColor = true;
            btnRequestRefund.Click += btnRequestRefund_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(128, 255, 128);
            lblStatus.Location = new Point(521, 188);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(12, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "-";
            // 
            // RefundRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnRequestRefund);
            Controls.Add(dgvOrders);
            DoubleBuffered = true;
            Name = "RefundRequest";
            Text = "RefundRequest";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private Button btnRequestRefund;
        private Label lblStatus;
    }
}