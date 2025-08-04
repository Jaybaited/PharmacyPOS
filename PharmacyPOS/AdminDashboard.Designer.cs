#region Designer generated code

using System.Windows.Forms;
using System;

namespace PharmacyPOS
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelMenu;
        private Button btnAccounts;
        private Panel panelAccountsSubMenu;
        private Button btnAddUser;
        private Button btnRemoveUser;
        private Button btnViewUsers;
        private Button btnProducts;
        private Panel panelProductsSubMenu;
        private Button btnAddProducts;
        private Button btnRemoveProducts;
        private Button btnViewProducts;
        private Button btnSales;
        private Panel panelSalesSubMenu;
        private Button btnTransactionHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelSalesSubMenu = new System.Windows.Forms.Panel();
            this.btnTransactionHistory = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.panelProductsSubMenu = new System.Windows.Forms.Panel();
            this.btnViewProducts = new System.Windows.Forms.Button();
            this.btnRemoveProducts = new System.Windows.Forms.Button();
            this.btnAddProducts = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.panelAccountsSubMenu = new System.Windows.Forms.Panel();
            this.btnViewUsers = new System.Windows.Forms.Button();
            this.btnRemoveUser = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnAccounts = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMenu.SuspendLayout();
            this.panelSalesSubMenu.SuspendLayout();
            this.panelProductsSubMenu.SuspendLayout();
            this.panelAccountsSubMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.Controls.Add(this.panelSalesSubMenu);
            this.panelMenu.Controls.Add(this.btnSales);
            this.panelMenu.Controls.Add(this.panelProductsSubMenu);
            this.panelMenu.Controls.Add(this.btnProducts);
            this.panelMenu.Controls.Add(this.panelAccountsSubMenu);
            this.panelMenu.Controls.Add(this.btnAccounts);
            this.panelMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelMenu.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelMenu.Location = new System.Drawing.Point(0, 249);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(335, 292);
            this.panelMenu.TabIndex = 0;
            // 
            // panelSalesSubMenu
            // 
            this.panelSalesSubMenu.AutoSize = true;
            this.panelSalesSubMenu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelSalesSubMenu.Controls.Add(this.btnTransactionHistory);
            this.panelSalesSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSalesSubMenu.Location = new System.Drawing.Point(0, 375);
            this.panelSalesSubMenu.Name = "panelSalesSubMenu";
            this.panelSalesSubMenu.Size = new System.Drawing.Size(318, 40);
            this.panelSalesSubMenu.TabIndex = 0;
            this.panelSalesSubMenu.Visible = false;
            // 
            // btnTransactionHistory
            // 
            this.btnTransactionHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnTransactionHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransactionHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTransactionHistory.Location = new System.Drawing.Point(0, 0);
            this.btnTransactionHistory.Name = "btnTransactionHistory";
            this.btnTransactionHistory.Size = new System.Drawing.Size(318, 40);
            this.btnTransactionHistory.TabIndex = 0;
            this.btnTransactionHistory.Text = "Transaction History";
            this.btnTransactionHistory.UseVisualStyleBackColor = false;
            this.btnTransactionHistory.Click += new System.EventHandler(this.btnTransactionHistory_Click);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSales.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.btnSales.Location = new System.Drawing.Point(0, 330);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(318, 45);
            this.btnSales.TabIndex = 1;
            this.btnSales.Text = "Sales";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            this.btnSales.MouseEnter += new System.EventHandler(this.btnSales_MouseEnter);
            this.btnSales.MouseLeave += new System.EventHandler(this.btnSales_MouseLeave);
            // 
            // panelProductsSubMenu
            // 
            this.panelProductsSubMenu.AutoSize = true;
            this.panelProductsSubMenu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelProductsSubMenu.Controls.Add(this.btnViewProducts);
            this.panelProductsSubMenu.Controls.Add(this.btnRemoveProducts);
            this.panelProductsSubMenu.Controls.Add(this.btnAddProducts);
            this.panelProductsSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProductsSubMenu.Location = new System.Drawing.Point(0, 210);
            this.panelProductsSubMenu.Name = "panelProductsSubMenu";
            this.panelProductsSubMenu.Size = new System.Drawing.Size(318, 120);
            this.panelProductsSubMenu.TabIndex = 2;
            this.panelProductsSubMenu.Visible = false;
            // 
            // btnViewProducts
            // 
            this.btnViewProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnViewProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewProducts.Location = new System.Drawing.Point(0, 80);
            this.btnViewProducts.Name = "btnViewProducts";
            this.btnViewProducts.Size = new System.Drawing.Size(318, 40);
            this.btnViewProducts.TabIndex = 0;
            this.btnViewProducts.Text = "View Products";
            this.btnViewProducts.UseVisualStyleBackColor = false;
            this.btnViewProducts.Click += new System.EventHandler(this.btnViewProducts_Click);
            // 
            // btnRemoveProducts
            // 
            this.btnRemoveProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnRemoveProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRemoveProducts.Location = new System.Drawing.Point(0, 40);
            this.btnRemoveProducts.Name = "btnRemoveProducts";
            this.btnRemoveProducts.Size = new System.Drawing.Size(318, 40);
            this.btnRemoveProducts.TabIndex = 1;
            this.btnRemoveProducts.Text = "Remove Products";
            this.btnRemoveProducts.UseVisualStyleBackColor = false;
            this.btnRemoveProducts.Click += new System.EventHandler(this.btnRemoveProducts_Click);
            // 
            // btnAddProducts
            // 
            this.btnAddProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnAddProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddProducts.Location = new System.Drawing.Point(0, 0);
            this.btnAddProducts.Name = "btnAddProducts";
            this.btnAddProducts.Size = new System.Drawing.Size(318, 40);
            this.btnAddProducts.TabIndex = 2;
            this.btnAddProducts.Text = "Add Products";
            this.btnAddProducts.UseVisualStyleBackColor = false;
            this.btnAddProducts.Click += new System.EventHandler(this.btnAddProducts_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProducts.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.btnProducts.Location = new System.Drawing.Point(0, 165);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(318, 45);
            this.btnProducts.TabIndex = 3;
            this.btnProducts.Text = "Products";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            this.btnProducts.Enter += new System.EventHandler(this.btnProducts_Enter);
            this.btnProducts.MouseEnter += new System.EventHandler(this.btnProducts_MouseEnter);
            this.btnProducts.MouseLeave += new System.EventHandler(this.btnProducts_MouseLeave);
            // 
            // panelAccountsSubMenu
            // 
            this.panelAccountsSubMenu.AutoSize = true;
            this.panelAccountsSubMenu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelAccountsSubMenu.Controls.Add(this.btnViewUsers);
            this.panelAccountsSubMenu.Controls.Add(this.btnRemoveUser);
            this.panelAccountsSubMenu.Controls.Add(this.btnAddUser);
            this.panelAccountsSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccountsSubMenu.Location = new System.Drawing.Point(0, 45);
            this.panelAccountsSubMenu.Name = "panelAccountsSubMenu";
            this.panelAccountsSubMenu.Size = new System.Drawing.Size(318, 120);
            this.panelAccountsSubMenu.TabIndex = 4;
            this.panelAccountsSubMenu.Visible = false;
            // 
            // btnViewUsers
            // 
            this.btnViewUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnViewUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewUsers.Location = new System.Drawing.Point(0, 80);
            this.btnViewUsers.Name = "btnViewUsers";
            this.btnViewUsers.Size = new System.Drawing.Size(318, 40);
            this.btnViewUsers.TabIndex = 0;
            this.btnViewUsers.Text = "View Users";
            this.btnViewUsers.UseVisualStyleBackColor = false;
            this.btnViewUsers.Click += new System.EventHandler(this.btnViewUsers_Click);
            // 
            // btnRemoveUser
            // 
            this.btnRemoveUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnRemoveUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRemoveUser.Location = new System.Drawing.Point(0, 40);
            this.btnRemoveUser.Name = "btnRemoveUser";
            this.btnRemoveUser.Size = new System.Drawing.Size(318, 40);
            this.btnRemoveUser.TabIndex = 1;
            this.btnRemoveUser.Text = "Remove User";
            this.btnRemoveUser.UseVisualStyleBackColor = false;
            this.btnRemoveUser.Click += new System.EventHandler(this.btnRemoveUser_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(173)))), ((int)(((byte)(226)))));
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddUser.Location = new System.Drawing.Point(0, 0);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(318, 40);
            this.btnAddUser.TabIndex = 2;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnAccounts
            // 
            this.btnAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccounts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAccounts.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
            this.btnAccounts.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.btnAccounts.Location = new System.Drawing.Point(0, 0);
            this.btnAccounts.Name = "btnAccounts";
            this.btnAccounts.Size = new System.Drawing.Size(318, 45);
            this.btnAccounts.TabIndex = 5;
            this.btnAccounts.Text = "Accounts";
            this.btnAccounts.UseVisualStyleBackColor = false;
            this.btnAccounts.Click += new System.EventHandler(this.btnAccounts_Click);
            this.btnAccounts.MouseEnter += new System.EventHandler(this.btnAccounts_MouseEnter);
            this.btnAccounts.MouseLeave += new System.EventHandler(this.btnAccounts_MouseLeave);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.panelMenu);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(335, 566);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(75, 176);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 30);
            this.label1.TabIndex = 3;
            this.label1.Text = "Welcome, Admin";
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(335, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(690, 566);
            this.panel2.TabIndex = 2;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Crimson;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLogout.Location = new System.Drawing.Point(4, 517);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(72, 43);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(83, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(158, 133);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1016, 564);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelSalesSubMenu.ResumeLayout(false);
            this.panelProductsSubMenu.ResumeLayout(false);
            this.panelAccountsSubMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnLogout;
    }
}

#endregion
