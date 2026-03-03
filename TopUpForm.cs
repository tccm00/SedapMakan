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
    public partial class TopUpForm : Form
    {
        private int userId;
        private CustomerHomePage homePage;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";



        public TopUpForm(int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            this.userId = userId;
            this.homePage = homePage;


            cmbTopUpMethod.Items.Add("Touch n Go");
            cmbTopUpMethod.Items.Add("Online Banking");
            cmbTopUpMethod.Items.Add("ShopeePay");
            cmbTopUpMethod.Items.Add("Boost");
            cmbTopUpMethod.SelectedIndex = 0;
        }

        private void btnTopUp_Click(object sender, EventArgs e)
        {
            if (cmbTopUpMethod.SelectedItem == null)
            {
                MessageBox.Show("Please select a top-up method.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal topUpAmount) || topUpAmount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.");
                return;
            }

            string selectedMethod = cmbTopUpMethod.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string updateBalanceSql = "UPDATE CustomerUsers SET Balance = Balance + @Amount WHERE Id = @UserId";
                using (SqlCommand cmd = new SqlCommand(updateBalanceSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Amount", topUpAmount);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Top-up successful via {selectedMethod}! Added RM{topUpAmount:F2} to your wallet.");


                        homePage.RefreshBalance();

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Top-up failed. Please try again.");
                    }
                }
            }
        }

        private void TopUpForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBackCustomerHomePage_Click(object sender, EventArgs e)
        {
            this.Hide();
            homePage.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}