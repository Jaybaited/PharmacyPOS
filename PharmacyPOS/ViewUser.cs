using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
// ← MySQL Connector/NET namespace
using MySql.Data.MySqlClient;

namespace PharmacyPOS
{
    public partial class ViewUser : UserControl
    {
        // ← adjust if your XAMPP MySQL port/user/pass differ
        private readonly string connStr = "Server=127.0.0.1;Database=db_pharmacy;Uid=root;Pwd=;";

        public ViewUser()
        {
            InitializeComponent();

            // wire up events
            this.Load += ViewUser_Load;
            pbRefresh.Click += pbRefresh_Click;
            dtgAdmin.CellClick += dtgGrid_CellClick;
            dtgPharmacist.CellClick += dtgGrid_CellClick;
            txtAccount.ReadOnly = true;
            txtName.ReadOnly = true;
            txtUsername.ReadOnly = true;
        }

        private void ViewUser_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void pbRefresh_Click(object sender, EventArgs e)
        {
            // clear selection & fields
            dtgAdmin.ClearSelection();
            dtgPharmacist.ClearSelection();
            PictureBoxProfile.Image = null;
            txtName.Clear();
            txtUsername.Clear();
            txtAccount.Clear();

            LoadUsers();
        }

        /// <summary>
        /// Queries Admin & Pharmacist accounts (including the Image BLOB)
        /// and binds them to the two DataGridViews.
        /// </summary>
        private void LoadUsers()
        {
            var dtAdmin = new DataTable();
            var dtPharm = new DataTable();

            using (var conn = new MySqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            using (var da = new MySqlDataAdapter(cmd))
            {
                conn.Open();

                // --- Admins ---
                cmd.CommandText = @"
                    SELECT 
                        ID, FirstName, LastName, Username, AccountType, Image
                    FROM users
                    WHERE AccountType = 'Admin'";
                da.Fill(dtAdmin);

                // --- Pharmacists ---
                cmd.CommandText = @"
                    SELECT 
                        ID, FirstName, LastName, Username, AccountType, Image
                    FROM users
                    WHERE AccountType = 'Pharmacist'";
                da.Fill(dtPharm);
            }

            // bind to grids
            dtgAdmin.DataSource = dtAdmin;
            dtgPharmacist.DataSource = dtPharm;

            // pretty-up both grids
            foreach (var dg in new[] { dtgAdmin, dtgPharmacist })
            {
                dg.ReadOnly = true;
                dg.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dg.MultiSelect = false;
                dg.RowHeadersVisible = false;

                // hide the raw BLOB column
                if (dg.Columns.Contains("Image"))
                    dg.Columns["Image"].Visible = false;
            }
        }

        /// <summary>
        /// Shared handler for clicking either grid.
        /// </summary>
        private void dtgGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadSelectedRow((DataGridView)sender, e.RowIndex);
        }

        /// <summary>
        /// Populates the text boxes and PictureBox with the selected row.
        /// </summary>
        private void LoadSelectedRow(DataGridView dg, int rowIndex)
        {
            try
            {
                var row = dg.Rows[rowIndex];

                // Combine First + Last name
                string first = row.Cells["FirstName"].Value?.ToString();
                string last = row.Cells["LastName"].Value?.ToString();
                txtName.Text = $"{first} {last}".Trim();

                txtUsername.Text = row.Cells["Username"].Value?.ToString();
                txtAccount.Text = row.Cells["AccountType"].Value?.ToString();

                // Load the Image blob into the PictureBox
                var cellVal = row.Cells["Image"].Value;
                if (cellVal != DBNull.Value && cellVal is byte[] blob && blob.Length > 0)
                {
                    using (var ms = new MemoryStream(blob))
                    {
                        PictureBoxProfile.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    // no image → clear or set default
                    PictureBoxProfile.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading user data: " + ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
