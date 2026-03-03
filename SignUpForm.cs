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
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnGoToLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            string connStr = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if email exists
                string checkEmailQuery = "SELECT COUNT(*) FROM CustomerUsers WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkEmailQuery, conn);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This email is already registered.");
                    return;
                }

                // Insert user
                string insertQuery = "INSERT INTO CustomerUsers (Name, Email, Password, Role) VALUES (@Name, @Email, @Password, 'Customer')";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                insertCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                insertCmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                int rows = insertCmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Sign up successful! You can now log in.");
                    this.Hide();
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                }
                else
                {
                    MessageBox.Show("Sign up failed. Please try again.");
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMainPage mainPage = new MainMainPage();
            mainPage.FormClosed += (s, args) => this.Close();
            mainPage.Show();
        }
    }

}