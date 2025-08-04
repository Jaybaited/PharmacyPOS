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
    public partial class RemoveUser : UserControl
    {
        // Connection string for MySQL database
        private string connectionString = "server=localhost;database=db_pharmacy;uid=root;pwd=;charset=utf8;";

        public RemoveUser()
        {
            InitializeComponent();

            // Make grid read-only and enable full-row selection
            dtgList.ReadOnly = true;
            dtgList.AllowUserToAddRows = false;
            dtgList.AllowUserToDeleteRows = false;
            dtgList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgList.MultiSelect = false;

            // Hook up events (Only hook once to avoid duplicate handlers)
            this.Load += RemoveUser_Load;
            btnRefresh.Click += btnRefresh_Click;
            // btnRemove.Click should be wired in the designer to avoid duplicate event calls
            pbSearch.Click += pbSearch_Click;
        }

        private void RemoveUser_Load(object sender, EventArgs e)
        {
            // Load all user data when control loads
            LoadData();
        }

        /// <summary>
        /// Loads all user records from the database into the DataGridView.
        /// </summary>
        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ID, username AS Username, FirstName AS FirstName, LastName AS LastName, Birthday, Gender, AccountType FROM users";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dtgList.DataSource = dt;
                        dtgList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Clear search box and reload all data
            txtSearch.Clear();
            LoadData();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dtgList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to remove.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Assume the first cell in the selected row is the ID
            int userId = Convert.ToInt32(dtgList.SelectedRows[0].Cells["ID"].Value);
            string username = dtgList.SelectedRows[0].Cells["Username"].Value.ToString();

            var confirm = MessageBox.Show($"Are you sure you want to remove user '{username}' (ID: {userId})?",
                "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM users WHERE ID = @id";
                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("User removed successfully.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("No user was removed. Please try again.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadData();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string searchQuery = @"
                        SELECT ID, username AS Username, FirstName AS FirstName, LastName AS LastName, Birthday, Gender, AccountType
                        FROM users
                        WHERE CAST(ID AS CHAR) LIKE @search
                           OR username LIKE @search
                           OR FirstName LIKE @search
                           OR LastName LIKE @search";

                    using (MySqlCommand cmd = new MySqlCommand(searchQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dtgList.DataSource = dt;
                            dtgList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
