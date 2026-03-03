using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SedapMakanIOOP
{
    public partial class MainMainPage : Form
    {
        public MainMainPage()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLoginForm loginForm = new AdminLoginForm();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.FormClosed += (s, args) => this.Close();
            signUpForm.Show();
        }

        private void btnChef_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChefLoginForm chefLoginForm = new ChefLoginForm();
            chefLoginForm.FormClosed += (s, args) => this.Close();
            chefLoginForm.Show();
        }
    }
}
