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
using Microsoft.VisualBasic.ApplicationServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

#pragma warning disable
namespace SedapMakanIOOP
{
    public partial class CartForm : Form
    {
        private List<CartItem> cartItems;
        private string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=sedapmakandbcustomer;Trusted_Connection=True;Connect Timeout=30;";
        private int userId;
        private CustomerHomePage homePage;

        public CartForm(List<CartItem> cart, int userId, CustomerHomePage homePage)
        {
            InitializeComponent();
            cartItems = cart;
            this.userId = userId;
            this.homePage = homePage;

            btnCheckout.Click += btnCheckout_Click;
            this.homePage = homePage;
        }


        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "Remove")
            {
                // Remove the clicked item from the cart list
                CartItem itemToRemove = cartItems[e.RowIndex];
                var result = MessageBox.Show($"Remove {itemToRemove.ItemName} from cart?", "Confirm Remove", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    cartItems.RemoveAt(e.RowIndex);
                    // Refresh DataGridView
                    dgvCart.DataSource = null;
                    dgvCart.DataSource = cartItems;
                }
            }
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            dgvCart.Columns.Clear();                // Clear existing columns
            dgvCart.AutoGenerateColumns = false;    // Disable auto column generation BEFORE setting DataSource

            // Add custom columns
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ItemName",
                HeaderText = "Item Name",
                DataPropertyName = "ItemName",
                ReadOnly = true
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                DataPropertyName = "Quantity",
                ReadOnly = true
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Price",
                HeaderText = "Price",
                DataPropertyName = "Price",
                ReadOnly = true,
                DefaultCellStyle = { Format = "C2" }
            });

            // Add Remove button column
            dgvCart.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "Remove",
                HeaderText = "Action",
                Text = "Remove",
                UseColumnTextForButtonValue = true
            });

            // ✅ Bind data AFTER setting up columns
            dgvCart.DataSource = cartItems;
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide the cart form
            BrowseMenuForm menuForm = new BrowseMenuForm(userId, homePage); // Pass userId if needed
            menuForm.Show();
        }

        private void Checkout()
        {
            if (cartItems == null || cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                
                string balanceQuery = "SELECT Balance FROM CustomerUsers WHERE Id = @UserId"; // <-- Changed here
                SqlCommand balanceCmd = new SqlCommand(balanceQuery, conn, transaction);
                balanceCmd.Parameters.AddWithValue("@UserId", userId);
                object result = balanceCmd.ExecuteScalar();
                decimal walletBalance = 0;

                if (result != DBNull.Value && result != null)
                {
                    walletBalance = Convert.ToDecimal(result);
                }
                else
                {
                    MessageBox.Show("Cannot retrieve wallet balance. Please contact support.");
                    transaction.Rollback();
                    return;
                }

                // Calculate total price
                decimal totalAmount = cartItems.Sum(item => item.Price * item.Quantity);

                // Check if balance is enough
                if (walletBalance <= 0 || totalAmount > walletBalance)
                {
                    MessageBox.Show("Insufficient e-wallet balance. Please top up to place this order.");
                    transaction.Rollback();
                    return;
                }

                
                string deductSql = "UPDATE CustomerUsers SET Balance = Balance - @Amount WHERE Id = @UserId"; // <-- Changed here
                SqlCommand deductCmd = new SqlCommand(deductSql, conn, transaction);
                deductCmd.Parameters.AddWithValue("@Amount", totalAmount);
                deductCmd.Parameters.AddWithValue("@UserId", userId);
                deductCmd.ExecuteNonQuery();

                try
                {
                    // Insert into Orders table and get new OrderId
                    string insertOrderSql = "INSERT INTO Orders (UserId, OrderDate, TotalAmount) OUTPUT INSERTED.OrderId VALUES (@UserId, @OrderDate, @TotalAmount)";
                    SqlCommand orderCmd = new SqlCommand(insertOrderSql, conn, transaction);

                    orderCmd.Parameters.AddWithValue("@UserId", userId);
                    orderCmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                    orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                    int newOrderId = (int)orderCmd.ExecuteScalar();

                    // Insert each cart item into OrderDetails
                    string insertDetailSql = "INSERT INTO OrderDetails (OrderId, ItemId, Quantity, Price) VALUES (@OrderId, @ItemId, @Quantity, @Price)";
                    SqlCommand detailCmd = new SqlCommand(insertDetailSql, conn, transaction);

                    detailCmd.Parameters.Add("@OrderId", System.Data.SqlDbType.Int);
                    detailCmd.Parameters.Add("@ItemId", System.Data.SqlDbType.Int);
                    detailCmd.Parameters.Add("@Quantity", System.Data.SqlDbType.Int);
                    detailCmd.Parameters.Add("@Price", System.Data.SqlDbType.Decimal);

                    foreach (var item in cartItems)
                    {
                        detailCmd.Parameters["@OrderId"].Value = newOrderId;
                        detailCmd.Parameters["@ItemId"].Value = item.ItemId;
                        detailCmd.Parameters["@Quantity"].Value = item.Quantity;
                        detailCmd.Parameters["@Price"].Value = item.Price;

                        detailCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Order placed successfully!");

                    // Clear cart after successful checkout
                    cartItems.Clear();

                    // Optionally, close CartForm or navigate elsewhere
                    this.Close();
                    homePage.Show();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error during checkout: " + ex.Message);
                }
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            Checkout();
        }
    }
}
