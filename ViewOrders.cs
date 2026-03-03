using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class ViewOrders : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakancustomer;Integrated Security=True");

        public ViewOrders()
        {
            InitializeComponent();
            LoadOrders();
            LoadStatusOptions();
        }
        private void LoadStatusOptions()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        void LoadOrders()
        {
            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandbcustomer;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT 
                Orders.OrderID, 
                OrderDetails.ItemID, 
                Orders.Status, 
                OrderDetails.Quantity, 
                OrderDetails.Price
                FROM Orders
                INNER JOIN OrderDetails ON Orders.OrderID = OrderDetails.OrderID";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt; // Assuming dgvOrders is your DataGridView
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select an order and a new status.");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();

            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandb;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE CustomerOrders SET Status = @status WHERE OrderID = @orderId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Order status updated.");
            LoadOrders();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChefDashboard chefDashboard = new ChefDashboard();
            chefDashboard.FormClosed += (s, args) => this.Close();
            chefDashboard.Show();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
