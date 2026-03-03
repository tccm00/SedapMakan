using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class FeedbackForm : Form
    {
        private int userId;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";
        public FeedbackForm(int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            this.userId = userId;
            this.customerHomePage = homePage; 
        }
        private CustomerHomePage customerHomePage;

        private void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            string feedbackText = txtFeedback.Text.Trim();
            if (string.IsNullOrWhiteSpace(feedbackText))
            {
                MessageBox.Show("Please enter your feedback before submitting.", "Feedback Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SubmitFeedback(feedbackText);
        }

        private void SubmitFeedback(string feedback)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Feedback (UserId, FeedbackText, FeedbackDate) VALUES (@UserId, @FeedbackText, @FeedbackDate)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@FeedbackText", feedback);
                    cmd.Parameters.AddWithValue("@FeedbackDate", DateTime.Now);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thank you for your feedback!", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtFeedback.Clear(); // Clear the feedback textbox after submission
                    }
                    else
                    {
                        MessageBox.Show("Failed to submit feedback. Please try again.", "Feedback Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void FeedbackForm_Load(object sender, EventArgs e)
        {
            
        }

        private void txtFeedback_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnSubmitFeedback_Click_1(object sender, EventArgs e)
        {
            string feedbackText = txtFeedback.Text.Trim();
            if (string.IsNullOrWhiteSpace(feedbackText))
            {
                MessageBox.Show("Please enter your feedback before submitting.", "Feedback Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SubmitFeedback(feedbackText);
        }

        private void btnBackCustomerHomePage_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            customerHomePage.Show(); 
        }
    }
}
