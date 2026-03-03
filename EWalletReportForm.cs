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
    public partial class EWalletReportForm : Form
    {
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";
        private string adminEmail;
        public EWalletReportForm(string adminEmail)
        {
            InitializeComponent();
            this.adminEmail = adminEmail;
            this.Load += EWalletReportForm_Load;

        }
        private void EWalletReportForm_Load(object sender, EventArgs e)
        {
            LoadTransactions(); // Load all transactions on form load
            LoadFilterComboboxes(); // Populate filter comboboxes
        }

        private void dgvWalletReport_Load(object sender, EventArgs e)
        {
            LoadTransactions(); // Optional: Load all transactions on form load
            LoadFilterComboboxes(); // Populate filters
        }

        private void LoadTransactions(string typeFilter = "")
        {
            dgvWallet.Rows.Clear();

            if (dgvWallet.Columns.Count == 0)
            {
                dgvWallet.Columns.Add("UserName", "Customer Name");
                dgvWallet.Columns.Add("Month", "Month");
                dgvWallet.Columns.Add("TransactionType", "Type");
                dgvWallet.Columns.Add("Amount", "Amount");
            }

            string query = @"SELECT u.Name AS UserName, 
                        FORMAT(wt.TransactionDate, 'MMMM') AS Month, 
                        wt.TransactionType, 
                        wt.Amount
                 FROM WalletTransactions wt
                 INNER JOIN Users u ON wt.UserID = u.ID";

            if (!string.IsNullOrEmpty(typeFilter))
            {
                query += " WHERE wt.TransactionType = @type";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (!string.IsNullOrEmpty(typeFilter))
                {
                    cmd.Parameters.AddWithValue("@type", typeFilter);
                }

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string name = reader["UserName"].ToString();
                        string month = reader["Month"].ToString();
                        string type = reader["TransactionType"].ToString();
                        string amount = "RM" + Convert.ToDecimal(reader["Amount"]).ToString("F2");

                        dgvWallet.Rows.Add(name, month, type, amount);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading transactions: " + ex.Message);
                }
            }
        }

        private void LoadFilterComboboxes()
        {
            cboMonth.Items.Clear();
            cboCustomer.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Populate Month
                    SqlCommand cmdMonth = new SqlCommand("SELECT DISTINCT FORMAT(TransactionDate, 'MMMM') AS Month FROM WalletTransactions", conn);
                    SqlDataReader readerMonth = cmdMonth.ExecuteReader();
                    while (readerMonth.Read())
                    {
                        cboMonth.Items.Add(readerMonth["Month"].ToString());
                    }
                    readerMonth.Close();


                    // Populate Customer
                    SqlCommand cmdCustomer = new SqlCommand("SELECT DISTINCT u.Name FROM WalletTransactions wt INNER JOIN Users u ON wt.UserID = u.ID", conn);
                    SqlDataReader readerCustomer = cmdCustomer.ExecuteReader();
                    while (readerCustomer.Read())
                    {
                        cboCustomer.Items.Add(readerCustomer["Name"].ToString());
                    }
                    readerCustomer.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading filters: " + ex.Message);
                }
            }
        }


        private void btnViewTopup_Click(object sender, EventArgs e)
        {
            LoadTransactions("Top-Up");
        }

        private void btnViewUsage_Click(object sender, EventArgs e)
        {
            LoadTransactions("Purchase");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard dashboard = new AdminDashboard(adminEmail);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

        }

        private void cboYear_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}