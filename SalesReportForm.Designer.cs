namespace SedapMakanIOOP
{
    partial class SalesReportForm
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
            dgvSales = new DataGridView();
            btnViewReport = new Button();
            cboChef = new ComboBox();
            cboMonth = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Location = new Point(951, 635);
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
            label1.Location = new Point(367, 83);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(404, 60);
            label1.TabIndex = 20;
            label1.Text = "Sales Report Form";
            // 
            // dgvSales
            // 
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Location = new Point(87, 182);
            dgvSales.Margin = new Padding(4, 5, 4, 5);
            dgvSales.Name = "dgvSales";
            dgvSales.RowHeadersWidth = 62;
            dgvSales.Size = new Size(603, 428);
            dgvSales.TabIndex = 19;
            dgvSales.CellContentClick += dgvSales_CellContentClick;
            // 
            // btnViewReport
            // 
            btnViewReport.Location = new Point(730, 455);
            btnViewReport.Margin = new Padding(4, 5, 4, 5);
            btnViewReport.Name = "btnViewReport";
            btnViewReport.Size = new Size(193, 63);
            btnViewReport.TabIndex = 18;
            btnViewReport.Text = "View Report";
            btnViewReport.UseVisualStyleBackColor = true;
            btnViewReport.Click += btnViewReport_Click;
            // 
            // cboChef
            // 
            cboChef.FormattingEnabled = true;
            cboChef.Location = new Point(730, 365);
            cboChef.Margin = new Padding(4, 5, 4, 5);
            cboChef.Name = "cboChef";
            cboChef.Size = new Size(204, 33);
            cboChef.TabIndex = 17;
            cboChef.Text = "Choose The Chef";
            cboChef.SelectedIndexChanged += cboChef_SelectedIndexChanged_1;
            // 
            // cboMonth
            // 
            cboMonth.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new Point(730, 277);
            cboMonth.Margin = new Padding(4, 5, 4, 5);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(204, 33);
            cboMonth.TabIndex = 14;
            cboMonth.Text = "Choose The Month";
            // 
            // SalesReportForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_06_12_184301;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1094, 708);
            Controls.Add(btnExit);
            Controls.Add(label1);
            Controls.Add(dgvSales);
            Controls.Add(btnViewReport);
            Controls.Add(cboChef);
            Controls.Add(cboMonth);
            DoubleBuffered = true;
            Margin = new Padding(4, 5, 4, 5);
            Name = "SalesReportForm";
            Text = "SalesReportForm";
            Load += SalesReportForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Label label1;
        private DataGridView dgvSales;
        private Button btnViewReport;
        private ComboBox cboChef;
        private ComboBox cboMonth;
    }
}