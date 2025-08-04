using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
// make sure you have installed the MySql.Data NuGet package
using MySql.Data.MySqlClient;

namespace PharmacyPOS
{
    public partial class LoginPage : Form
    {
        // ← your DB connection settings here
        private string connString = "Server=localhost;Database=db_pharmacy;Uid=root;Pwd=;";

        // track show/hide
        private bool isPassShown = false;

        public LoginPage()
        {
            InitializeComponent();
            this.Shown += LoginPage_Shown;
            // mask the password on startup
            txtPassword.UseSystemPasswordChar = true;

            // (optional) set your “closed eye” icon initially
            // pboxShowPass.Image = Properties.Resources.eye_closed;
        }

        private void LoginPage_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                                    "Missing Fields",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connString))
                using (var cmd = new MySqlCommand(
                    "SELECT AccountType FROM users WHERE username = @u AND LOWER(password) = LOWER(@p)", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("AccountType")))
                            {
                                string role = reader.GetString("AccountType");

                                MessageBox.Show("Login successful!",
                                                    "Welcome",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Information);

                                this.Hide();

                                Form nextForm;
                                if (role.Equals("Pharmacist", StringComparison.OrdinalIgnoreCase))
                                {
                                    // pass the username to MainPos
                                    nextForm = new MainPos(username);
                                }
                                else if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    nextForm = new AdminDashboard();
                                }
                                else
                                {
                                    MessageBox.Show("Invalid Account Type.",
                                                        "Login Failed",
                                                        MessageBoxButtons.OK,
                                                        MessageBoxIcon.Error);
                                    return;
                                }

                                nextForm.FormClosed += (s, args) => this.Close();
                                nextForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Error: Account Type is missing for this user.",
                                                    "Login Failed",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.",
                                                "Login Failed",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (MySqlException ex) // Catch specific MySqlException for better error info
            {
                MessageBox.Show($"Database Error:\n{ex.Message}",
                                    "Database Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred:\n{ex.Message}",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
        }

        private void pboxShowPass_Click(object sender, EventArgs e)
        {
            // flip our flag
            isPassShown = !isPassShown;

            // show/hide the password
            txtPassword.UseSystemPasswordChar = !isPassShown;

            // (optional) swap your “eye” icons if you have them in Resources:
            // pboxShowPass.Image = isPassShown
            //     ? Properties.Resources.eye_open
            //     : Properties.Resources.eye_closed;
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void txtUser_Enter(object sender, EventArgs e)
        {

        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            txtPassword.Clear();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUser_MouseEnter(object sender, EventArgs e)
        {

        }

        private void txtUser_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
        }
    }
}