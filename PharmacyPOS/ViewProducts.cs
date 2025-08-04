using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
// add this:
using MySql.Data.MySqlClient;

namespace PharmacyPOS
{
    public partial class ViewProducts : UserControl
    {
        // 1) Class-level connection and data-table
        private readonly string connStr = "Server=127.0.0.1;Database=db_pharmacy;Uid=root;Pwd=;";
        private DataTable productsTable = new DataTable();

        public ViewProducts()
        {
            InitializeComponent();

            // 2) Setup grid once
            dtgList.ReadOnly = true;
            dtgList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgList.MultiSelect = false;
            dtgList.AllowUserToAddRows = false;
            txtDescription.ReadOnly = true;
            txtGName.ReadOnly = true;
            txtPName.ReadOnly = true;
            txtManufacturer.ReadOnly = true;

            // 3) handle the CellClick instead of CellContentClick
            dtgList.CellClick += dtgList_CellClick;
        }

        // 4) Refresh button loads everything
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            productsTable.Clear();
            using (var conn = new MySqlConnection(connStr))
            using (var da = new MySqlDataAdapter(
                @"SELECT 
                    product_id, 
                    product_name, 
                    generic_name, 
                    barcode, 
                    manufacturer, 
                    description, 
                    expiry_date, 
                    stock_quantity, 
                    selling_price,
                    product_image
                  FROM products
                  ORDER BY product_id", conn))
            {
                da.Fill(productsTable);
            }

            // bind to grid, but hide the image column in view
            dtgList.DataSource = productsTable;
            if (dtgList.Columns["product_image"] != null)
                dtgList.Columns["product_image"].Visible = false;
        }

        // 5) On row click populate controls
        private void dtgList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header

            var row = productsTable.Rows[e.RowIndex];
            txtPName.Text = row["product_name"]?.ToString();
            txtGName.Text = row["generic_name"]?.ToString();
            txtManufacturer.Text = row["manufacturer"]?.ToString();
            txtDescription.Text = row["description"]?.ToString();

            // load image
            if (row["product_image"] != DBNull.Value)
            {
                byte[] imgBytes = (byte[])row["product_image"];
                using (var ms = new MemoryStream(imgBytes))
                {
                    pbProductImage.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pbProductImage.Image = null;
            }
        }

        // (you can leave this empty or remove)
        private void pbProductImage_Click(object sender, EventArgs e) { }
    }
}
