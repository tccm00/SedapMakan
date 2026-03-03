using System;
using System.Data.SqlClient;
using System.Windows.Forms;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class AddRemoveUserForm : Form
    {
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";

        private string adminEmail;
        public AddRemoveUserForm()
        {
            InitializeComponent();
        }

        private void AddRemoveUserForm_Load(object sender, EventArgs e)
        {
            LoadUsersFromDatabase();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string role = cboRole.Text.Trim();
            string password = txtWallet.Text.Trim();  // ✅ NEW
            double balance = double.TryParse(txtWallet.Text, out double result) ? result : 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(password))  // ✅ INCLUDE password
            {
                MessageBox.Show("Please fill in all fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains(".com"))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Name, Email, Role, Password, WalletBalance) VALUES (@name, @email, @role, @password, @balance)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@password", password); // ✅ Add password parameter
                cmd.Parameters.AddWithValue("@balance", balance);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User successfully added to database.");
                    LoadUsersFromDatabase();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding user: " + ex.Message);
                }
            }
        }


        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem != null)
            {
                string selectedEmail = lstUsers.SelectedItem.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Users WHERE Email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", selectedEmail);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User successfully removed from database.");
                        }
                        else
                        {
                            MessageBox.Show("User not found.");
                        }

                        LoadUsersFromDatabase();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error removing user: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user to remove.");
            }
        }

        private void LoadUsersFromDatabase()
        {
            lstUsers.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Email FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lstUsers.Items.Add(reader["Email"].ToString());
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading users: " + ex.Message);
                }
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtEmail.Clear();
            cboRole.SelectedIndex = -1;
            txtWallet.Clear();  // ✅ Clear password too
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboard = new AdminDashboard(adminEmail);
            dashboard.Show();
            this.Close();
        }

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstUser_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
