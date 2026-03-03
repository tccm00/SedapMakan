using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class UpdateUserProfileForm : Form
    {
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";
        private string adminEmail;

        public UpdateUserProfileForm()
        {
            InitializeComponent();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string email = txtSearchEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter an email to search.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Role, WalletBalance FROM Users WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtEditName.Text = reader["Name"].ToString();
                        txtEditRole.Text = reader["Role"].ToString();
                        txtEditWallet.Text = reader["WalletBalance"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("User not found.");
                        txtEditName.Clear();
                        txtEditRole.Clear();
                        txtEditWallet.Clear();
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching for user: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string email = txtSearchEmail.Text.Trim();
            string name = txtEditName.Text.Trim();
            string role = txtEditRole.Text.Trim();
            string walletInput = txtEditWallet.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(walletInput))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!decimal.TryParse(walletInput, out decimal walletBalance))
            {
                MessageBox.Show("Invalid wallet balance.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name = @Name, Role = @Role, WalletBalance = @WalletBalance WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@WalletBalance", walletBalance);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("User updated successfully.");
                    else
                        MessageBox.Show("User not found or not updated.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating user: " + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard dashboard = new AdminDashboard(adminEmail);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();
        }
    }
}