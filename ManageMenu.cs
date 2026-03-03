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
    public partial class ManageMenu : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=MSI\MSSQLSERVER01;Initial Catalog=sedapmakandbcustomer;Integrated Security=True");

        public ManageMenu()
        {
            InitializeComponent();
            LoadMenu();
            dgvMenu.CellClick += dgvMenu_CellClick;
        }

        void LoadMenu()
        {
            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandbcustomer;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Menu";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dgvMenu.DataSource = dt;

                conn.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandbcustomer;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Menu (ItemName, Category, Price) VALUES (@ItemName, @Category, @Price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ItemName", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Menu item added successfully!");
                LoadMenu();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvMenu.CurrentRow.Cells["MenuID"].Value);

            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandbIntegrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Menu SET Name=@Name, Category=@Category, Price=@Price, IsAvailable=@IsAvailable WHERE MenuID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@IsAvailable", chkAvailable.Checked);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Menu item updated!");
                LoadMenu();
            }
        }
        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMenu.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                DataGridViewRow row = dgvMenu.Rows[e.RowIndex];
                txtName.Text = row.Cells["ItemName"].Value.ToString();
                txtCategory.Text = row.Cells["Category"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvMenu.CurrentRow.Cells["MenuID"].Value);

            // ASK first
            var confirmResult = MessageBox.Show("Are you sure to delete this item?",
                                 "Confirm Delete",
                                 MessageBoxButtons.YesNo);
            if (confirmResult != DialogResult.Yes)
                return;

            // THEN delete
            string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=sedapmakandb;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Menu WHERE MenuId=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Menu item deleted!");
            LoadMenu();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChefDashboard chefDashboard = new ChefDashboard();
            chefDashboard.FormClosed += (s, args) => this.Close();
            chefDashboard.Show();
        }
    }
}
