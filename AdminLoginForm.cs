using System;
using System.Drawing;
using System.Windows.Forms;

namespace SedapMakanIOOP
{
    public partial class AdminLoginForm : Form
    {
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";
        private UserAuthenticator authenticator;

        public AdminLoginForm()
        {
            InitializeComponent();
            authenticator = new UserAuthenticator(connectionString);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            try
            {
                string userRole = authenticator.AuthenticateUser(email, password);

                if (userRole != null)
                {
                    lblStatus.Text = "Login successful";
                    lblStatus.ForeColor = Color.Green;

                    if (userRole == "Admin")
                    {
                        AdminDashboard dashboard = new AdminDashboard(email);
                        this.Hide();
                        dashboard.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Login succeeded, but this app is for admins only.", "Access Denied");
                    }
                }
                else
                {
                    lblStatus.Text = "Invalid email or password.";
                    lblStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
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
