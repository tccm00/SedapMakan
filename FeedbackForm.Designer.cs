namespace SedapMakanIOOP
{
    partial class FeedbackForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeedbackForm));
            txtFeedback = new TextBox();
            label1 = new Label();
            btnSubmitFeedback = new Button();
            btnBackToHomePage = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(385, 220);
            txtFeedback.Name = "txtFeedback";
            txtFeedback.Size = new Size(145, 23);
            txtFeedback.TabIndex = 0;
            txtFeedback.TextChanged += txtFeedback_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(252, 223);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 1;
            label1.Text = "FeedBack Form: ";
            // 
            // btnSubmitFeedback
            // 
            btnSubmitFeedback.Location = new Point(440, 306);
            btnSubmitFeedback.Name = "btnSubmitFeedback";
            btnSubmitFeedback.Size = new Size(75, 23);
            btnSubmitFeedback.TabIndex = 2;
            btnSubmitFeedback.Text = "Submit";
            btnSubmitFeedback.UseVisualStyleBackColor = true;
            btnSubmitFeedback.Click += btnSubmitFeedback_Click_1;
            // 
            // btnBackToHomePage
            // 
            btnBackToHomePage.Location = new Point(240, 306);
            btnBackToHomePage.Name = "btnBackToHomePage";
            btnBackToHomePage.Size = new Size(141, 23);
            btnBackToHomePage.TabIndex = 3;
            btnBackToHomePage.Text = "Back To Home Page";
            btnBackToHomePage.UseVisualStyleBackColor = true;
            btnBackToHomePage.Click += btnBackCustomerHomePage_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(804, 451);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // FeedbackForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBackToHomePage);
            Controls.Add(btnSubmitFeedback);
            Controls.Add(label1);
            Controls.Add(txtFeedback);
            Controls.Add(pictureBox1);
            Name = "FeedbackForm";
            Text = "FeedbackForm";
            Load += FeedbackForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFeedback;
        private Label label1;
        private Button btnSubmitFeedback;
        private Button btnBackToHomePage;
        private PictureBox pictureBox1;
    }
}