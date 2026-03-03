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
    public partial class OrderHistoryForm : Form
    {
        private int userId;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";
        private CustomerHomePage homePage;

        public OrderHistoryForm(int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            this.userId = userId;
            this.homePage = homePage;
        }

        private void OrderHistoryForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT OrderId, OrderDate, TotalAmount, Status FROM Orders WHERE UserId = @UserId ORDER BY OrderDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable ordersTable = new DataTable();
                adapter.Fill(ordersTable);
                dgvOrders.DataSource = ordersTable;
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderId"].Value);
                LoadOrderDetails(orderId);
            }
        }

        private void LoadOrderDetails(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT m.ItemName, od.Quantity, od.Price
                    FROM OrderDetails od
                    JOIN Menu m ON od.ItemId = m.Id
                    WHERE od.OrderId = @OrderId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderId", orderId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable detailsTable = new DataTable();
                adapter.Fill(detailsTable);
                dgvOrderDetails.DataSource = detailsTable;
            }
        }

        private void btnBackToHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            homePage.Show();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}