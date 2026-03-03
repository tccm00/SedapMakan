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
    public partial class EditProfileForm : Form
    {
        private int userId;
        private CustomerHomePage customerHomePage;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";

        public EditProfileForm(int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            this.userId = userId;
            this.customerHomePage = homePage;
        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void LoadUserData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Name, Email FROM CustomerUsers WHERE Id = @UserId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Name and Email cannot be empty.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Verify current password
                string checkQuery = "SELECT Password FROM CustomerUsers WHERE Id = @UserId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                string currentPassInDb = checkCmd.ExecuteScalar()?.ToString();

                if (!string.IsNullOrEmpty(currentPassword) && currentPassInDb != currentPassword)
                {
                    MessageBox.Show("Current password is incorrect.");
                    return;
                }

                // Update query
                string updateQuery = string.IsNullOrEmpty(newPassword)
                    ? "UPDATE CustomerUsers SET Name = @Name, Email = @Email WHERE Id = @UserId"
                    : "UPDATE CustomerUsers SET Name = @Name, Email = @Email, Password = @Password WHERE Id = @UserId";

                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@Name", name);
                updateCmd.Parameters.AddWithValue("@Email", email);
                updateCmd.Parameters.AddWithValue("@UserId", userId);

                if (!string.IsNullOrEmpty(newPassword))
                {
                    updateCmd.Parameters.AddWithValue("@Password", newPassword);
                }

                int rowsAffected = updateCmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Profile updated successfully.");
                    this.Close();
                    customerHomePage.Show();
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            customerHomePage.Show();
        }

        private void btnSave_Click1(object sender, EventArgs e)
        {
            // Example logic, customize as needed
            string name = txtName.Text;
            string email = txtEmail.Text;
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrEmpty(currentPassword))
            {
                MessageBox.Show("Please enter your current password.");
                return;
            }

            // You can add verification here for current password, then update
            MessageBox.Show("Profile saved (this is placeholder logic).");

            // You can close or refresh the form after saving
            this.Close();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
