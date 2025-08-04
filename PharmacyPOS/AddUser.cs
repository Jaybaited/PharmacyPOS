using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

// new usings for file + image handling:
using System.IO;
using System.Drawing;

namespace PharmacyPOS
{
    public partial class AddUser : UserControl
    {
        // your XAMPP/MySQL connection string
        private string connString = "server=127.0.0.1;database=db_pharmacy;uid=root;pwd=;";

        // *** NEW FIELD to hold the uploaded image bytes ***
        private byte[] imageData = null;

        public AddUser()
        {
            InitializeComponent();

            // hook up Load
            this.Load += ViewUsers_Load;
            btnClear.Click += btnClear_Click;

            // ← RE-ADDED: wire your Upload button here
            btnUpload.Click += btnUpload_Click;
        }

        private void ViewUsers_Load(object sender, EventArgs e)
        {
            // populate gender combo
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.SelectedIndex = 0;  // default
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // clear all inputs
            txtFName.Clear();
            txtLName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            dtpBirthday.Value = DateTime.Today;
            if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
            rdbAdmin.Checked = false;
            rdbPharmacist.Checked = false;

            // *** clear the image too ***
            PictureBoxProfile.Image = null;
            imageData = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // basic validation
            if (string.IsNullOrWhiteSpace(txtFName.Text) ||
                string.IsNullOrWhiteSpace(txtLName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                (!rdbAdmin.Checked && !rdbPharmacist.Checked))
            {
                MessageBox.Show("Please fill in all fields and select an account type.", "Validation Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // NEW: check if username already exists
            using (var connCheck = new MySqlConnection(connString))
            using (var cmdCheck = new MySqlCommand(
                       "SELECT COUNT(*) FROM users WHERE username = @username", connCheck))
            {
                cmdCheck.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                connCheck.Open();
                long count = (long)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("That username is already taken. Please choose another.",
                                     "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // determine account type
            string accountType = rdbAdmin.Checked ? "Admin" : "Pharmacist";

            // *** UPDATED SQL to include Image ***
            string sql = @"
                INSERT INTO users
                  (username, password, FirstName, LastName, Birthday, Gender, AccountType, Image)
                VALUES
                  (@username, @password, @fname, @lname, @bday, @gender, @acctType, @image);
            ";

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);      // consider hashing
                    cmd.Parameters.AddWithValue("@fname", txtFName.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", txtLName.Text.Trim());
                    cmd.Parameters.AddWithValue("@bday", dtpBirthday.Value.Date);
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@acctType", accountType);

                    // *** add the image parameter from our field ***
                    if (imageData != null)
                        cmd.Parameters.Add("@image", MySqlDbType.LongBlob).Value = imageData;
                    else
                        cmd.Parameters.Add("@image", MySqlDbType.LongBlob).Value = new byte[0];

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("User saved successfully!", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnClear.PerformClick();  // reset form
                    }
                    else
                    {
                        MessageBox.Show("No rows affected. Please try again.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "DB Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // *** IMPLEMENTATION FOR YOUR UPLOAD BUTTON ***
        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select profile image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // load bytes for later save
                    imageData = File.ReadAllBytes(ofd.FileName);

                    // preview it
                    PictureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom;
                    PictureBoxProfile.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void AddUser_Load(object sender, EventArgs e)
        {
            // (no changes here)
        }
    }
}
