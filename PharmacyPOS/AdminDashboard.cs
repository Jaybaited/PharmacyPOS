using System;

using System.Drawing;

using System.Windows.Forms;



namespace PharmacyPOS

{

    public partial class AdminDashboard : Form

    {

        public AdminDashboard()

        {

            InitializeComponent();

        }



        private void btnAccounts_Click(object sender, EventArgs e)

        {

            bool isExpanded = !panelAccountsSubMenu.Visible;

            panelAccountsSubMenu.Visible = isExpanded;

            // collapse others

            panelProductsSubMenu.Visible = false;

            panelSalesSubMenu.Visible = false;

        }



        private void btnProducts_Click(object sender, EventArgs e)

        {

            bool isExpanded = !panelProductsSubMenu.Visible;

            panelProductsSubMenu.Visible = isExpanded;

            // collapse others

            panelAccountsSubMenu.Visible = false;

            panelSalesSubMenu.Visible = false;

        }



        private void btnSales_Click(object sender, EventArgs e)

        {

            bool isExpanded = !panelSalesSubMenu.Visible;

            panelSalesSubMenu.Visible = isExpanded;

            // collapse others

            panelAccountsSubMenu.Visible = false;

            panelProductsSubMenu.Visible = false;

        }



        private void btnAddUser_Click(object sender, EventArgs e)

        {

            // instantiate the AddUser user‑control

            var viewUsersControl = new AddUser();

            // make it fill the panel

            viewUsersControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user‑control

            panel2.Controls.Add(viewUsersControl);

        }



        private void btnRemoveUser_Click(object sender, EventArgs e)

        {

            // instantiate the RemoveUser user-control

            var removeUserControl = new RemoveUser();

            // make it fill the panel

            removeUserControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user-control

            panel2.Controls.Add(removeUserControl);

        }



        private void btnViewUsers_Click(object sender, EventArgs e)

        {

            // instantiate the ViewUser user‑control

            var viewUserControl = new ViewUser();

            // make it fill the panel

            viewUserControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user‑control

            panel2.Controls.Add(viewUserControl);

        }



        private void btnAddProducts_Click(object sender, EventArgs e)

        {

            // instantiate the AddProduct user-control

            var addProductControl = new AddProduct();

            // make it fill the panel

            addProductControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user-control

            panel2.Controls.Add(addProductControl);

        }



        private void btnRemoveProducts_Click(object sender, EventArgs e)

        {

            // instantiate the AddProduct user-control

            var removeProductControl = new RemoveProduct();

            // make it fill the panel

            removeProductControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user-control

            panel2.Controls.Add(removeProductControl);

        }



        private void btnViewProducts_Click(object sender, EventArgs e)

        {

            // instantiate the AddProduct user-control

            var viewProductControl = new ViewProducts();

            // make it fill the panel

            viewProductControl.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user-control

            panel2.Controls.Add(viewProductControl);

        }



        private void btnTransactionHistory_Click(object sender, EventArgs e)

        {

            // instantiate the AddProduct user-control

            var viewTransactionHistory = new TransactionHistory();

            // make it fill the panel

            viewTransactionHistory.Dock = DockStyle.Fill;



            // clear out any previously loaded controls

            panel2.Controls.Clear();

            // add in our new user-control

            panel2.Controls.Add(viewTransactionHistory);

        }



        private void panel2_Paint(object sender, PaintEventArgs e)

        {



        }



        private void btnProducts_MouseEnter(object sender, EventArgs e)

        {

            btnProducts.BackColor = Color.FromArgb(52, 132, 219);

        }



        private void btnProducts_MouseLeave(object sender, EventArgs e)

        {

            btnProducts.BackColor = Color.FromArgb(52, 152, 219);

        }



        private void btnSales_MouseEnter(object sender, EventArgs e)

        {

            btnSales.BackColor = Color.FromArgb(52, 132, 219);

        }



        private void btnSales_MouseLeave(object sender, EventArgs e)

        {

            btnSales.BackColor = Color.FromArgb(52, 152, 219);

        }



        private void btnProducts_Enter(object sender, EventArgs e)

        {

            btnProducts.BackColor = Color.FromArgb(52, 132, 219);

        }



        private void btnAccounts_MouseEnter(object sender, EventArgs e)

        {

            btnAccounts.BackColor = Color.FromArgb(52, 132, 219);

        }



        private void btnAccounts_MouseLeave(object sender, EventArgs e)

        {

            btnAccounts.BackColor = Color.FromArgb(52, 152, 219);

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

    }

}