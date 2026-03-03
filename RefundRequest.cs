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
    public partial class RefundRequest : Form
    {
        private int userId;
        private string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandbcustomer;Integrated Security=True";

        public RefundRequest(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            LoadOrders();
        }
        private void LoadOrders()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT OrderId, OrderDate, TotalAmount FROM Orders WHERE UserId = @UserId";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@UserId", userId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }

        private void btnRequestRefund_Click(object sender, EventArgs e)
        {
            lblStatus.Visible = false;

            if (dgvOrders.SelectedRows.Count == 0)
            {
                lblStatus.Text = "Please select an order.";
                lblStatus.ForeColor = Color.Red;
                lblStatus.Visible = true;
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderId"].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if refund already requested
                string checkQuery = "SELECT COUNT(*) FROM RefundRequests WHERE OrderId = @OrderId AND UserId = @UserId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@OrderId", orderId);
                checkCmd.Parameters.AddWithValue("@UserId", userId);

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    lblStatus.Text = "Refund already requested for this order.";
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Visible = true;
                    return;
                }

                // Insert refund request
                string insertQuery = "INSERT INTO RefundRequests (OrderId, UserId) VALUES (@OrderId, @UserId)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@OrderId", orderId);
                insertCmd.Parameters.AddWithValue("@UserId", userId);

                insertCmd.ExecuteNonQuery();

                lblStatus.Text = "Refund request submitted successfully.";
                lblStatus.ForeColor = Color.Green;
                lblStatus.Visible = true;
            }
        }
    }
}
