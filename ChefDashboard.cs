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
    public partial class ChefDashboard : Form
    {
        public ChefDashboard()
        {
            InitializeComponent();
        }

        private void btnManageMenu_Click(object sender, EventArgs e)
        {
            var dashboard = new ManageMenu();
            dashboard.Show();
            this.Hide();
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            var dashboard = new ViewOrders();
            dashboard.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var updateForm = new UpdateProfile(ChefLoginForm.LoggedInChefID);
            updateForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChefLoginForm chefLoginForm = new ChefLoginForm();
            chefLoginForm.FormClosed += (s, args) => this.Close();
            chefLoginForm.Show();
        }
    }
}
