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
    public partial class BrowseMenuForm : Form
    {

        string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";

        private int userId;

        private List<CartItem> cart = new List<CartItem>();

        private CustomerHomePage homePage;

        public BrowseMenuForm(int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            this.userId = userId;
            this.homePage = homePage;
        }
        private void BrowseMenuForm_Load(object sender, EventArgs e)
        {
            LoadMenuItems();
        }
        private void LoadMenuItems()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, ItemName, Category, Price FROM Menu";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dgvMenu.DataSource = table;

                // Add Quantity column if not exists
                if (dgvMenu.Columns["Quantity"] == null)
                {
                    DataGridViewTextBoxColumn qtyColumn = new DataGridViewTextBoxColumn();
                    qtyColumn.Name = "Quantity";
                    qtyColumn.HeaderText = "Quantity";
                    qtyColumn.Width = 60;
                    dgvMenu.Columns.Add(qtyColumn);
                }

                // Add AddToCart button column if not exists
                if (dgvMenu.Columns["AddToCart"] == null)
                {
                    DataGridViewButtonColumn addButton = new DataGridViewButtonColumn();
                    addButton.HeaderText = "Action";
                    addButton.Name = "AddToCart";
                    addButton.Text = "Add to Cart";
                    addButton.UseColumnTextForButtonValue = true;
                    dgvMenu.Columns.Add(addButton);
                }

                dgvMenu.ReadOnly = false; // Allow editing Quantity column
                                          // Make all columns except Quantity and AddToCart read-only
                foreach (DataGridViewColumn col in dgvMenu.Columns)
                {
                    if (col.Name != "Quantity" && col.Name != "AddToCart")
                        col.ReadOnly = true;
                }
            }
        }


        private void dgvMenu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvMenu.Columns["AddToCart"].Index && e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMenu.Rows[e.RowIndex];
                int itemId = Convert.ToInt32(row.Cells["Id"].Value);
                string itemName = row.Cells["ItemName"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                // Validate quantity input
                int quantity = 1;
                if (row.Cells["Quantity"].Value != null &&
                    int.TryParse(row.Cells["Quantity"].Value.ToString(), out int qty) &&
                    qty > 0)
                {
                    quantity = qty;
                }
                else
                {
                    MessageBox.Show("Please enter a valid quantity (1 or more).", "Invalid Quantity");
                    return;
                }

                // Add to cart: update quantity if item exists
                var existingItem = cart.FirstOrDefault(c => c.ItemId == itemId);
                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ItemId = itemId,
                        ItemName = itemName,
                        Price = price,
                        Quantity = quantity
                    });
                }
            }
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(cart,userId, homePage);
            cartForm.Show();
            this.Hide();
        }

        private void btnBackCustomerHomePage_Click(object sender, EventArgs e)
        {
            this.Hide();
            homePage.Show();

        }
    }
}
