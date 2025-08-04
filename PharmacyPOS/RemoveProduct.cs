using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PharmacyPOS
{
    public partial class RemoveProduct : UserControl
    {
        private const string ConnectionString = "Server=localhost;Database=db_pharmacy;Uid=root;Pwd=;";

        public RemoveProduct()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void RemoveProduct_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void InitializeDataGridView()
        {
            dtgList.AutoGenerateColumns = false;
            dtgList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgList.AllowUserToAddRows = false;
            dtgList.AllowUserToDeleteRows = false;
            dtgList.ReadOnly = true;

            dtgList.Columns.Add("product_id", "Product ID");
            dtgList.Columns.Add("product_name", "Product Name");
            dtgList.Columns.Add("generic_name", "Generic Name");
            dtgList.Columns.Add("description", "Description");
            dtgList.Columns.Add("barcode", "Barcode");
            dtgList.Columns.Add("manufacturer", "Manufacturer");
            dtgList.Columns.Add("category", "Category");
            dtgList.Columns.Add("expiry_date", "Expiry Date");
            dtgList.Columns.Add("selling_price", "Selling Price");
            dtgList.Columns.Add("stock_quantity", "Stock Quantity");

            dtgList.Columns["product_id"].Visible = true;
            dtgList.Columns["product_name"].Visible = true;
            dtgList.Columns["generic_name"].Visible = true;
            dtgList.Columns["description"].Visible = true;
            dtgList.Columns["barcode"].Visible = true;
            dtgList.Columns["manufacturer"].Visible = true;
            dtgList.Columns["category"].Visible = true;
            dtgList.Columns["expiry_date"].Visible = true;
            dtgList.Columns["selling_price"].Visible = true;
            dtgList.Columns["stock_quantity"].Visible = true;

            dtgList.Columns["selling_price"].DefaultCellStyle.Format = "₱#,##0.00";
            dtgList.Columns["expiry_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void LoadProducts()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT product_id, product_name, generic_name, description, barcode, manufacturer, category, expiry_date, selling_price, stock_quantity FROM products";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();

                    dtgList.Rows.Clear();
                    while (reader.Read())
                    {
                        dtgList.Rows.Add(
                            reader["product_id"],
                            reader["product_name"],
                            reader["generic_name"],
                            reader["description"],
                            reader["barcode"],
                            reader["manufacturer"],
                            reader["category"],
                            reader["expiry_date"],
                            reader["selling_price"],
                            reader["stock_quantity"]
                        );
                    }
                    reader.Close();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            txtSearch.Text = "";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dtgList.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dtgList.SelectedRows[0];
                int productId = Convert.ToInt32(selectedRow.Cells["product_id"].Value);
                string productName = selectedRow.Cells["product_name"].Value.ToString();

                DialogResult result = MessageBox.Show($"Are you sure you want to remove the product: {productName}?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                        {
                            connection.Open();
                            string query = "DELETE FROM products WHERE product_id = @productId";
                            MySqlCommand command = new MySqlCommand(query, connection);
                            command.Parameters.AddWithValue("@productId", productId);

                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadProducts();
                            }
                            else
                            {
                                MessageBox.Show("Failed to remove product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error removing product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to remove.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dtgList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            {
                string searchTerm = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    LoadProducts();
                    return;
                }

                try
                {
                    using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                    {
                        connection.Open();
                        string query = "SELECT product_id, product_name, generic_name, description, barcode, manufacturer, category, expiry_date, selling_price, stock_quantity FROM products WHERE product_name LIKE @searchTerm OR generic_name LIKE @searchTerm OR description LIKE @searchTerm OR barcode LIKE @searchTerm";
                        MySqlCommand command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                        MySqlDataReader reader = command.ExecuteReader();
                        dtgList.Rows.Clear();
                        while (reader.Read())
                        {
                            dtgList.Rows.Add(
                               reader["product_id"],
                               reader["product_name"],
                               reader["generic_name"],
                               reader["description"],
                               reader["barcode"],
                               reader["manufacturer"],
                               reader["category"],
                               reader["expiry_date"],
                               reader["selling_price"],
                               reader["stock_quantity"]
                            );
                        }
                        reader.Close();
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error searching products: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
