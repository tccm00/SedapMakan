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
    public partial class CustomerHomePage : Form
    {
        private int userId;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";

        public CustomerHomePage(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            lblWelcome.Text = "Welcome! Your user ID is " + userId;
        }

        public void RefreshBalance()
        {
            Balance();
        }
        private void CustomerHomePage_Load(object sender, EventArgs e)
        {
            Balance();
        }

        private void Balance()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Balance FROM CustomerUsers WHERE Id = @UserId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    decimal balance = Convert.ToDecimal(result);
                    lblBalance.Text = $"Wallet Balance: RM{balance:F2}";
                }
                else
                {
                    lblBalance.Text = "Wallet Balance: Not Found";
                }
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowseMenu_Click(object sender, EventArgs e)
        {
            BrowseMenuForm browseForm = new BrowseMenuForm(userId, this);
            this.Hide();
            browseForm.Show();
        }

        private void btnTopUp_Click(object sender, EventArgs e)
        {
            new TopUpForm(userId, this).Show();
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            OrderHistoryForm orderHistoryForm = new OrderHistoryForm(userId, this);
            orderHistoryForm.Show();
            this.Hide();
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            FeedbackForm feedbackForm = new FeedbackForm(userId, this); // Pass the reference
            feedbackForm.Show(); // Show the feedback form
            this.Hide(); // Hide the current CustomerHomePage
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            EditProfileForm editForm = new EditProfileForm(userId, this);
            this.Hide();
            editForm.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnRequestRefund_Click(object sender, EventArgs e)
        {
            RefundRequest refundForm = new RefundRequest(userId);
            refundForm.ShowDialog();
        }
    }
}
