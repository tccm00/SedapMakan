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
    public partial class UpdateProfile : Form
    {
        private string currentChefID;

        private string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=SedapMakanDBChef;Integrated Security=True";

        public UpdateProfile(string ChefID)
        {
            InitializeComponent();
            currentChefID = ChefID;
            LoadProfile();
        }
        private void LoadProfile()
        {

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Name, Email, Phone, Password FROM Chef WHERE ChefID = @ChefID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ChefID", currentChefID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();
                    txtPassword.Text = reader["Password"].ToString();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"UPDATE Chef 
                             SET Name = @Name, Email = @Email, Phone = @Phone, Password = @Password 
                             WHERE ChefID = @ChefID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@ChefID", currentChefID);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Profile updated successfully.");
                else
                    MessageBox.Show("Update failed.");
            }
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
