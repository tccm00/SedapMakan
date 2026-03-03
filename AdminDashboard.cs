using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class AdminDashboard : Form
    {
        string adminEmail;
        public AdminDashboard(string email)
        {
            InitializeComponent();
            adminEmail = email;
        }

        private void btnAddRemoveUser_Click(object sender, EventArgs e)
        {
            AddRemoveUserForm form = new AddRemoveUserForm();
            form.ShowDialog();
            this.Close();
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            this.Hide();
            SalesReportForm reportForm = new SalesReportForm(this);
            reportForm.Show();
        }

        private void btnUpdateUserProfile_Click(object sender, EventArgs e)
        {
            UpdateUserProfileForm form = new UpdateUserProfileForm();
            form.ShowDialog();
            this.Close();
        }

        private void btnEWalletReport_Click(object sender, EventArgs e)
        {
            EWalletReportForm form = new EWalletReportForm(adminEmail);
            form.ShowDialog();
            this.Close();
        }

        private void btnUpdateOwnProfile_Click(object sender, EventArgs e)
        {
            UpdateOwnProfileForm f = new UpdateOwnProfileForm(adminEmail);
            f.ShowDialog();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AdminLoginForm loginForm = new AdminLoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}
