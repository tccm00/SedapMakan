using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class UpdateOwnProfileForm : Form
    {
        private string email;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";

        public UpdateOwnProfileForm(string adminEmail)
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                MessageBox.Show("No email provided. Cannot load profile.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            email = adminEmail;
            lblEmail.Text = email;
        }

        private void UpdateOwnProfileForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Password, Email FROM Users WHERE LTRIM(RTRIM(Email)) = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email.Trim());

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        txtPassword.Text = reader["Password"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Profile not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load profile: " + ex.Message);
                }
            }
        }


        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string newName = txtName.Text.Trim();
            string newPassword = txtPassword.Text.Trim();
            string newEmail = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(newEmail))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!newEmail.Contains("@") || !newEmail.EndsWith(".com"))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name = @Name, Password = @Password, Email = @NewEmail WHERE Email = @CurrentEmail";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@Password", newPassword);
                cmd.Parameters.AddWithValue("@NewEmail", newEmail);
                cmd.Parameters.AddWithValue("@CurrentEmail", email);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Profile updated successfully.");
                        email = newEmail;
                        lblEmail.Text = newEmail;
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating profile: " + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard dashboard = new AdminDashboard(email);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            // No action needed
        }
    }
}
