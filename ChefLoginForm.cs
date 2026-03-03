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
    public partial class ChefLoginForm : Form
    {
        private string connStr = @"Data Source=BRYAN\MSSQLSERVER01;Initial Catalog=SedapMakanDBChef;Integrated Security=True";
        public static string LoggedInChefID;

        public ChefLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string inputID = txtID.Text.Trim();
            string inputPassword = txtPassword.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT COUNT(*) FROM Chef WHERE ChefID = @ChefID AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ChefID", inputID);
                cmd.Parameters.AddWithValue("@Password", inputPassword);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                {
                    LoggedInChefID = inputID;
                    ChefDashboard dashboard = new ChefDashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid credentials");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMainPage mainPage = new MainMainPage();
            mainPage.FormClosed += (s, args) => this.Close();
            mainPage.Show();
        }
    }
}
