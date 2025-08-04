using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PharmacyPOS
{
    public partial class TransactionHistory : UserControl
    {
        // your connection string — tweak user/password if needed
        private readonly string connString = "Server=localhost;Database=db_pharmacy;Uid=root;Pwd=;Charset=utf8;";

        public TransactionHistory()
        {
            InitializeComponent();

            // wire up the load and refresh events
            this.Load += TransactionHistory_Load;
            pbRefresh.Click += pbRefresh_Click;
            dtgList.ReadOnly = true;
        }

        private void TransactionHistory_Load(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void pbRefresh_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand("SELECT sale_id, sale_date, pharmacist_name, pharmacist_cell_id, total_bill, cash_paid, change_amount FROM sales ORDER BY sale_date DESC", conn))
                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    dtgList.DataSource = table;

                    // optional: some basic formatting
                    dtgList.Columns["sale_id"].HeaderText = "ID";
                    dtgList.Columns["sale_date"].HeaderText = "Date";
                    dtgList.Columns["pharmacist_name"].HeaderText = "Pharmacist";
                    dtgList.Columns["pharmacist_cell_id"].HeaderText = "Cell/ID";
                    dtgList.Columns["total_bill"].HeaderText = "Total";
                    dtgList.Columns["cash_paid"].HeaderText = "Paid";
                    dtgList.Columns["change_amount"].HeaderText = "Change";
                    dtgList.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transactions:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // if you need to handle clicks on certain cells (e.g. View Details button), do it here
        }
    }
}
