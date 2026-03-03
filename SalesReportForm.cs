using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class SalesReportForm : Form
    {
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";

        public SalesReportForm()
        {
            InitializeComponent();
        }
        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            LoadChefs();
            LoadMonths();
        }

        private void LoadMonths()
        {
            cboMonth.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT Month FROM Sales";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cboMonth.Items.Add(reader["Month"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load months: " + ex.Message);
                }
            }
        }

        private void LoadChefs()
        {
            cboChef.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT ChefName FROM Sales";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cboChef.Items.Add(reader["ChefName"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load chefs: " + ex.Message);
                }
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            string selectedChef = cboChef.Text.Trim();
            string selectedMonth = cboMonth.Text.Trim();

            dgvSales.Rows.Clear();

            if (dgvSales.Columns.Count == 0)
            {
                dgvSales.Columns.Add("Month", "Month");
                dgvSales.Columns.Add("Cuisine", "Cuisine");
                dgvSales.Columns.Add("ChefName", "Chef Name");
                dgvSales.Columns.Add("TotalSales", "Total Sales");
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Month, Cuisine, ChefName, TotalSales FROM Sales WHERE ChefName = @ChefName AND Month = @Month";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ChefName", selectedChef);
                cmd.Parameters.AddWithValue("@Month", selectedMonth);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string month = reader["Month"].ToString();
                        string cuisine = reader["Cuisine"].ToString();
                        string chef = reader["ChefName"].ToString();
                        string totalSales = "RM" + Convert.ToDecimal(reader["TotalSales"]).ToString("0.00");

                        dgvSales.Rows.Add(month, cuisine, chef, totalSales);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load report: " + ex.Message);
                }
            }
        }

        private void cboChef_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Auto-load report on selection
            // btnViewReport.PerformClick();
        }

        private AdminDashboard dashboardForm;

        public SalesReportForm(AdminDashboard dashboard)
        {
            InitializeComponent();
            dashboardForm = dashboard;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            dashboardForm.Show();
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboChef_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
