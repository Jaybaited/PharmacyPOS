using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PharmacyPOS
{
    public partial class MainPos : Form
    {
        private MySqlConnection conn;
        private DataTable dtItems;

        // NEW: to hold the passed-in username
        private readonly string _username;

        // existing parameterless ctor
        public MainPos()
        {
            InitializeComponent();

            // initialize DB and UI
            InitDatabase();
            InitDataGrid();
            LoadProductAutocomplete();
            LoadBarcodeAutocomplete();

            // default customer
            txtCName.Text = "WALK-IN CUSTOMER";
            txtCName.ReadOnly = true;

            // date
            dtpDate.Value = DateTime.Now;
            dtpDate.Enabled = false; // Make the DateTimePicker read-only to fix the date

            // make txtDiscount read-only
            txtDiscount.ReadOnly = true;

            // Make Rate, TP, and Stock non-editable
            txtRate.ReadOnly = true;
            txtTotalPrice.ReadOnly = true;
            txtStock.ReadOnly = true;
            txtChange.ReadOnly = true;
            txtTotalBill.ReadOnly = true;

            // wire up events
            txtDisPercent.TextChanged -= txtDisPercent_TextChanged;
            txtDisPercent.TextChanged += txtDisPercent_TextChanged;
            txtTax.TextChanged -= txtTax_TextChanged;
            txtTax.TextChanged += txtTax_TextChanged;
            txtCash.TextChanged -= txtCash_TextChanged;
            txtCash.TextChanged += txtCash_TextChanged;
            btnEnter.Click -= btnEnter_Click;
            btnEnter.Click += btnEnter_Click;
            btnReport.Click -= btnReports_Click;
            btnReport.Click += btnReports_Click;
            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            // Handle Enter key press on Product and Barcode textboxes
            txtProduct.KeyDown += txtProduct_KeyDown;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            txtBarcode.Leave += txtBarcode_Leave;
            txtProduct.TextChanged += txtProduct_TextChanged;
            txtProduct.Leave += txtProduct_Leave;

            // initial totals
            UpdateTotalBill();
        }

        // NEW: overload that takes the username, chains to the above ctor
        public MainPos(string username)
            : this()
        {
            _username = username;

            // --- BEGIN NEW BLOCK ---
            // fetch first and last name for this username and set txtPName
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (var cmd = new MySqlCommand(
                    "SELECT FirstName, LastName FROM users WHERE username = @u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _username);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fn = reader.GetString("FirstName");
                            string ln = reader.GetString("LastName");
                            txtPName.Text = $"{fn} {ln}";
                        }
                    }
                }
            }
            catch
            {
                // (optional) log or ignore
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            // --- END NEW BLOCK ---
        }

        private void InitDatabase()
        {
            string connStr = "server=localhost;user id=root;password=;database=db_pharmacy;SslMode=None";
            conn = new MySqlConnection(connStr);
        }

        private void InitDataGrid()
        {
            dtItems = new DataTable();
            dtItems.Columns.Add("QTY", typeof(int));
            dtItems.Columns.Add("Name", typeof(string));
            dtItems.Columns.Add("Rate", typeof(decimal));
            dtItems.Columns.Add("Dis%", typeof(decimal));
            dtItems.Columns.Add("Tax%", typeof(decimal));
            dtItems.Columns.Add("Amount", typeof(decimal));
            dtItems.Columns.Add("Barcode", typeof(string)); // Added Barcode Column

            // Add a new column for the Delete button.
            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "Delete";
            deleteButtonColumn.Text = "Delete";
            deleteButtonColumn.UseColumnTextForButtonValue = true; // Display "Delete" in each button.
            dtgItems.Columns.Add(deleteButtonColumn);

            dtgItems.DataSource = dtItems;
            dtgItems.Columns["Amount"].ReadOnly = true;

            // Handle cell click event to detect Delete button clicks.
            dtgItems.CellClick += dtgItems_CellClick;
        }

        private void LoadProductAutocomplete()
        {
            txtProduct.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtProduct.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtProduct.AutoCompleteCustomSource = new AutoCompleteStringCollection();
            UpdateProductList();
        }

        private void LoadBarcodeAutocomplete()
        {
            txtBarcode.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtBarcode.AutoCompleteSource = AutoCompleteSource.CustomSource;
            UpdateBarcodeList();
        }

        // ... rest of your existing MainPos.cs unchanged ...
   

private void UpdateProductList(string filter = "")
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = "SELECT product_name FROM products" +
                            (string.IsNullOrEmpty(filter) ? "" : " WHERE product_name LIKE @search");
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (!string.IsNullOrEmpty(filter))
                        cmd.Parameters.AddWithValue("@search", filter + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = new AutoCompleteStringCollection();
                        while (reader.Read())
                            list.Add(reader.GetString(0));
                        txtProduct.AutoCompleteCustomSource = list;
                    }
                }
            }
            catch (Exception) { /* swallow open errors */ }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void UpdateBarcodeList(string filter = "")
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = "SELECT barcode FROM products" +
                            (string.IsNullOrEmpty(filter) ? "" : " WHERE barcode LIKE @search");
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (!string.IsNullOrEmpty(filter))
                        cmd.Parameters.AddWithValue("@search", filter + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = new AutoCompleteStringCollection();
                        while (reader.Read())
                            list.Add(reader.GetString(0));
                        txtBarcode.AutoCompleteCustomSource = list;
                    }
                }
            }
            catch (Exception) { /* swallow open errors */ }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            UpdateProductList(txtProduct.Text);
            if (string.IsNullOrEmpty(txtProduct.Text))
            {
                ClearProductDetails();
            }
        }

        private void txtProduct_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtProduct.Text))
            {
                LoadSelectedProductDetails(txtProduct.Text);
            }
        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            UpdateBarcodeList(txtBarcode.Text);
        }

        private void txtBarcode_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                LoadProductDetailsByBarcode(txtBarcode.Text);
            }
        }

        private void LoadSelectedProductDetails(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                ClearProductDetails();
                return;
            }

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = "SELECT barcode, stock_quantity, selling_price FROM products WHERE product_name = @name LIMIT 1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtBarcode.Text = reader.GetString("barcode");
                            txtStock.Text = reader.GetInt32("stock_quantity").ToString();
                            txtRate.Text = reader.GetDecimal("selling_price").ToString("0.00");
                            txtTotalPrice.Text = txtRate.Text;
                            txtQuantity.Focus(); // Move focus to quantity after product selection
                        }
                        else
                        {
                            // Clear fields if product not found
                            ClearProductDetails();
                        }
                    }
                }
            }
            catch (Exception) { /* optional logging */ }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void LoadProductDetailsByBarcode(string barcode)
        {
            if (string.IsNullOrEmpty(barcode))
            {
                ClearProductDetails();
                return;
            }

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = "SELECT product_name, stock_quantity, selling_price FROM products WHERE barcode = @barcode LIMIT 1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtProduct.Text = reader.GetString("product_name");
                            txtStock.Text = reader.GetInt32("stock_quantity").ToString();
                            txtRate.Text = reader.GetDecimal("selling_price").ToString("0.00");
                            txtTotalPrice.Text = txtRate.Text;
                            txtQuantity.Focus(); // Move focus to quantity after product selection
                        }
                        else
                        {
                            // Clear fields if product not found
                            ClearProductDetails();
                        }
                    }
                }
            }
            catch (Exception) { /* optional logging */ }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void ClearProductDetails()
        {
            txtBarcode.Text = string.Empty;
            txtStock.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtTotalPrice.Text = string.Empty;
        }

        private void ClearEntryFields()
        {
            ClearProductDetails();
            txtQuantity.Text = string.Empty;
            txtDiscountPercent.Text = string.Empty;
            txtTax.Text = string.Empty;
            txtProduct.Text = string.Empty; // Add this line
            txtProduct.Focus(); // Set focus back to product for next entry
        }

        private void UpdateTotalBill()
        {
            decimal rawTotal = dtItems.AsEnumerable().Sum(r => r.Field<decimal>("Amount"));
            decimal invDiscPct = 0m;
            decimal.TryParse(txtDisPercent.Text, out invDiscPct);

            decimal invDiscAmt = rawTotal * (invDiscPct / 100m);
            decimal netTotal = rawTotal - invDiscAmt;

            // Ensure total bill is not negative
            if (netTotal < 0)
            {
                netTotal = 0;
            }

            txtDiscount.Text = invDiscAmt.ToString("0.00");
            txtTotalBill.Text = netTotal.ToString("0.00");
            lblAmount.Text = "₱ " + netTotal.ToString("0.00");
        }

        private void txtDisPercent_TextChanged(object sender, EventArgs e)
        {
            // Validate Discount Percentage input
            if (decimal.TryParse(txtDisPercent.Text, out decimal discount) && discount < 0)
            {
                MessageBox.Show("Discount percentage cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDisPercent.Text = "0"; // Reset to 0 or previous valid value
                txtDisPercent.SelectionStart = txtDisPercent.Text.Length;
                return;
            }
            UpdateTotalBill();
        }

        private void txtTax_TextChanged(object sender, EventArgs e)
        {
            // Validate Tax Percentage input
            if (decimal.TryParse(txtTax.Text, out decimal tax) && tax < 0)
            {
                MessageBox.Show("Tax percentage cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTax.Text = "0"; // Reset to 0 or previous valid value
                txtTax.SelectionStart = txtTax.Text.Length;
                return;
            }
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTotalBill.Text, out decimal total) &&
                decimal.TryParse(txtCash.Text, out decimal cash))
            {
                // Prevent cash from being negative
                if (cash < 0)
                {
                    MessageBox.Show("Cash paid cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCash.Text = "0";
                    txtCash.SelectionStart = txtCash.Text.Length;
                    txtChange.Text = string.Empty;
                    return;
                }
                decimal change = cash - total;
                //prevent change from being negative.
                txtChange.Text = change < 0 ? "0.00" : change.ToString("0.00");
            }
            else
            {
                txtChange.Text = string.Empty;
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduct.Text) ||
                !int.TryParse(txtQuantity.Text, out int qty) || qty <= 0 || // Prevent zero or negative quantity
                !decimal.TryParse(txtRate.Text, out decimal rate))
            {
                MessageBox.Show("Please select a product and enter a valid positive quantity.",
                                    "Invalid entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stockQty) || qty > stockQty)
            {
                MessageBox.Show("The entered quantity exceeds the available stock.",
                                    "Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal itemDiscPct = 0m, itemTaxPct = 0m;
            decimal.TryParse(txtDiscountPercent.Text, out itemDiscPct);
            decimal.TryParse(txtTax.Text, out itemTaxPct);

            decimal lineTotal = rate * qty;
            decimal discAmount = lineTotal * (itemDiscPct / 100m);
            decimal taxableBase = lineTotal - discAmount;
            decimal taxAmount = taxableBase * (itemTaxPct / 100m);
            decimal netAmount = taxableBase + taxAmount;

            dtItems.Rows.Add(qty,
                                            txtProduct.Text,
                                            rate,
                                            itemDiscPct,
                                            itemTaxPct,
                                            netAmount,
                                            txtBarcode.Text); //added barcode to the row.

            UpdateTotalBill();
            // ClearEntryFields(); // Removed ClearEntryFields()
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtItems.Rows.Count == 0) return;
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string saleSql =
                    "INSERT INTO sales (sale_date, pharmacist_name, pharmacist_cell_id, total_bill, cash_paid, change_amount) " +
                    "VALUES (@date, @cust, @cell, @total, @cash, @change); SELECT LAST_INSERT_ID();";
                using (var saleCmd = new MySqlCommand(saleSql, conn))
                {
                    saleCmd.Parameters.AddWithValue("@date", dtpDate.Value);
                    saleCmd.Parameters.AddWithValue("@cust", txtPName.Text);
                    saleCmd.Parameters.AddWithValue("@cell", txtCell.Text);
                    saleCmd.Parameters.AddWithValue("@total", decimal.Parse(txtTotalBill.Text));
                    saleCmd.Parameters.AddWithValue("@cash", decimal.Parse(txtCash.Text));
                    saleCmd.Parameters.AddWithValue("@change", decimal.Parse(txtChange.Text));

                    long saleId = Convert.ToInt64(saleCmd.ExecuteScalar());

                    foreach (DataRow row in dtItems.Rows)
                    {
                        string prodName = row.Field<string>("Name");
                        int rowQty = row.Field<int>("QTY");
                        decimal rowRate = row.Field<decimal>("Rate");
                        decimal rowDis = row.Field<decimal>("Dis%");
                        decimal rowTax = row.Field<decimal>("Tax%");
                        decimal rowAmt = row.Field<decimal>("Amount");
                        string rowBarcode = row.Field<string>("Barcode"); // Retrieve Barcode

                        string itemSql =
                            "INSERT INTO sale_items (sale_id, product_name, quantity, rate, discount_percent, tax_percent, amount, barcode) " + // Include barcode
                            "VALUES (@sid, @prod, @qty, @rate, @dis, @tax, @amt, @barcode)"; // Include @barcode
                        using (var itemCmd = new MySqlCommand(itemSql, conn))
                        {
                            itemCmd.Parameters.AddWithValue("@sid", saleId);
                            itemCmd.Parameters.AddWithValue("@prod", prodName);
                            itemCmd.Parameters.AddWithValue("@qty", rowQty);
                            itemCmd.Parameters.AddWithValue("@rate", rowRate);
                            itemCmd.Parameters.AddWithValue("@dis", rowDis);
                            itemCmd.Parameters.AddWithValue("@tax", rowTax);
                            itemCmd.Parameters.AddWithValue("@amt", rowAmt);
                            itemCmd.Parameters.AddWithValue("@barcode", rowBarcode); // Set @barcode
                            itemCmd.ExecuteNonQuery();
                        }

                        string updSql =
                            "UPDATE products SET stock_quantity = stock_quantity - @qty WHERE product_name = @prod";
                        using (var updCmd = new MySqlCommand(updSql, conn))
                        {
                            updCmd.Parameters.AddWithValue("@qty", rowQty);
                            updCmd.Parameters.AddWithValue("@prod", prodName);
                            updCmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Sale saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dtItems.Clear();
                UpdateTotalBill();
                txtPName.Text = string.Empty;
                txtCell.Text = string.Empty;
                txtCash.Text = string.Empty;
                txtChange.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        /// <summary>
        /// Saves the current dtItems + customer info into sales, sale_items, and
        /// decrements stock in products. Returns the generated sale_id.
        /// </summary>
        private long SaveCurrentSale()
        {
            if (dtItems.Rows.Count == 0)
                throw new InvalidOperationException("No items to save.");

            long saleId;
            conn.Open();
            using (var tx = conn.BeginTransaction())
            {
                // 1) insert into sales
                string saleSql = @"
          INSERT INTO sales
            (sale_date, pharmacist_name, pharmacist_cell_id, total_bill, cash_paid, change_amount)
          VALUES
            (@date, @cust, @cell, @total, @cash, @change);
          SELECT LAST_INSERT_ID();";
                using (var cmd = new MySqlCommand(saleSql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@cust", txtPName.Text);
                    cmd.Parameters.AddWithValue("@cell", txtCell.Text);
                    cmd.Parameters.AddWithValue("@total", decimal.Parse(txtTotalBill.Text));
                    cmd.Parameters.AddWithValue("@cash", decimal.Parse(txtCash.Text));
                    cmd.Parameters.AddWithValue("@change", decimal.Parse(txtChange.Text));
                    saleId = Convert.ToInt64(cmd.ExecuteScalar());
                }

                // 2) insert each line into sale_items & update stock
                foreach (DataRow row in dtItems.Rows)
                {
                    string prod = row.Field<string>("Name");
                    int qty = row.Field<int>("QTY");
                    decimal rate = row.Field<decimal>("Rate");
                    decimal dis = row.Field<decimal>("Dis%");
                    decimal tax = row.Field<decimal>("Tax%");
                    decimal amt = row.Field<decimal>("Amount");
                    string barcode = row.Field<string>("Barcode");

                    // insert line
                    string itemSql = @"
          INSERT INTO sale_items
            (sale_id, product_name, quantity, rate, discount_percent, tax_percent, amount, barcode)
          VALUES
            (@sid, @prod, @qty, @rate, @dis, @tax, @amt, @barcode);";
                    using (var cmd = new MySqlCommand(itemSql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@sid", saleId);
                        cmd.Parameters.AddWithValue("@prod", prod);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@rate", rate);
                        cmd.Parameters.AddWithValue("@dis", dis);
                        cmd.Parameters.AddWithValue("@tax", tax);
                        cmd.Parameters.AddWithValue("@amt", amt);
                        cmd.Parameters.AddWithValue("@barcode", barcode);
                        cmd.ExecuteNonQuery();
                    }

                    // update stock
                    string updSql = @"
          UPDATE products
            SET stock_quantity = stock_quantity - @qty
          WHERE product_name = @prod;";
                    using (var cmd = new MySqlCommand(updSql, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@prod", prod);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
            conn.Close();
            return saleId;
        }



        private void btnReports_Click(object sender, EventArgs e)
        {
            {
                if (dtItems.Rows.Count == 0)
                {
                    MessageBox.Show("No items to generate a receipt.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to generate the report?",
                                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes)
                    return;

                try
                {
                    // **NEW**: persist the sale & items
                    long newSaleId = SaveCurrentSale();

                    // now generate the PDF as before
                    GenerateReceiptPDF();

                    MessageBox.Show($"Sale #{newSaleId} saved and report generated.",
                                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // clear for next transaction
                    dtItems.Clear();
                    UpdateTotalBill();
                    txtPName.Text = "";
                    txtCell.Text = "";
                    txtCash.Text = "";
                    txtChange.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving/generating report: " + ex.Message,
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void GenerateReceiptPDF()
        {
            // Now using iTextSharp to generate a proper PDF
            Document doc = new Document();
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Receipt.pdf");
            try
            {
                // Initialize the PDF writer
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                if (writer == null)
                {
                    MessageBox.Show("Failed to create PDF writer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Exit if the writer is not created.
                }

                doc.Open();

                // Base Font
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                if (baseFont == null)
                {
                    MessageBox.Show("Failed to create base font.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    doc.Close();
                    return; // Exit if the font is not created.
                }
                // Use the correct iTextSharp Font constructor.
                Font font = new Font(baseFont, 12);
                Font titleFont = new Font(baseFont, 18);
                Font smallFont = new Font(baseFont, 8); // Added a smaller font

                // Add title
                Paragraph title = new Paragraph("FORTU DRUG STORE", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                Paragraph address = new Paragraph("41 INTERIOR ILAYA STREET\nALABANG MUNTINLUPA CITY\nTEL NO: (02) 1234-567", font);
                address.Alignment = Element.ALIGN_CENTER;
                doc.Add(address);
                doc.Add(Chunk.NEWLINE);

                // Add customer and transaction details
                doc.Add(new Paragraph($"Date: {dtpDate.Value.ToShortDateString()}", font));
                doc.Add(new Paragraph($"Pharmacist Name: {txtPName.Text}", font));
                doc.Add(new Paragraph($"Contact No: {txtCell.Text}", font));
                doc.Add(Chunk.NEWLINE);

                // Add items without a table
                int totalQuantity = 0; // Variable to store the total quantity
                foreach (DataRow row in dtItems.Rows)
                {
                    int quantity = Convert.ToInt32(row["QTY"]);
                    totalQuantity += quantity; // Accumulate the quantity
                    doc.Add(new Paragraph($"PRODUCT NAME: {row["Name"]}", font));
                    doc.Add(new Paragraph($"BARCODE: {row["Barcode"]}", font));
                    doc.Add(new Paragraph($"AMOUNT @ PRICE: {quantity} x {Convert.ToDecimal(row["Rate"]):0.00}", font));
                    doc.Add(new Paragraph($"TOTAL PRICE: {Convert.ToDecimal(row["Amount"]):0.00}", font));
                    doc.Add(Chunk.NEWLINE); // Add a newline after each item
                }

                doc.Add(Chunk.NEWLINE);

                // Add totals
                doc.Add(new Paragraph($"TOTAL: {txtTotalBill.Text}", font));
                doc.Add(new Paragraph($"CASH: {txtCash.Text}", font));
                doc.Add(new Paragraph($"TOTAL PAYMENT: {txtCash.Text}", font)); //added total payment
                doc.Add(new Paragraph($"CHANGE: {txtChange.Text}", font));
                doc.Add(Chunk.NEWLINE);

                // Add footer
                Paragraph footer = new Paragraph($"** {totalQuantity} ITEM(S) **", smallFont); // Use the calculated totalQuantity
                footer.Alignment = Element.ALIGN_CENTER;
                doc.Add(footer);

                doc.Close();
                MessageBox.Show("Receipt generated successfully! File saved to " + filePath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating receipt: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrWhiteSpace(txtProduct.Text))
                {
                    LoadSelectedProductDetails(txtProduct.Text);
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
                {
                    LoadProductDetailsByBarcode(txtBarcode.Text);
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear all fields?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearEntryFields();
                txtPName.Text = string.Empty;
                txtCell.Text = string.Empty;
                txtCash.Text = string.Empty;
                txtChange.Text = string.Empty;
                dtItems.Clear();
                UpdateTotalBill();
            }
        }

        private void dtgItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the Delete button column.
            if (e.ColumnIndex == dtgItems.Columns["Delete"].Index && e.RowIndex >= 0)
            {
                // Remove the row from the DataTable.
                dtItems.Rows.RemoveAt(e.RowIndex);
                UpdateTotalBill(); // Update the total after deleting an item.
            }
        }

        private void btnPClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear all fields?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtBarcode.Text = string.Empty;
                txtStock.Text = string.Empty;
                txtRate.Text = string.Empty;
                txtTotalPrice.Text = string.Empty;
                txtDiscountPercent.Text = string.Empty;
                txtQuantity.Text = string.Empty;
                txtProduct.Text = string.Empty;
                txtProduct.Focus();
            }
        }

   

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide(); // Hide the current form (MainPos)
                LoginPage loginForm = new LoginPage(); // Create a new instance of the LoginPage
                loginForm.Show(); // Show the LoginPage
            }
        }


        private void btnPView_Click(object sender, EventArgs e)
        {

        }
    }
}

