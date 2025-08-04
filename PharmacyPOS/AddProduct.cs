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

using System.IO;

using System.Globalization; // Added for NumberStyles



namespace PharmacyPOS

{

    public partial class AddProduct : UserControl

    {

        private MySqlConnection connection;

        private string server = "localhost";

        private string database = "db_pharmacy";

        private string uid = "root";

        private string password = "";

        private string imageFilePath; // To store the file path of the selected image



        public AddProduct()

        {

            InitializeComponent();

            InitializeDatabaseConnection();

            InitializeInputRestrictions(); // Call the method to set input restrictions

        }



        private void InitializeDatabaseConnection()

        {

            string connectionString;

            connectionString = $"SERVER={server};DATABASE={database};UID={uid};PASSWORD={password};";



            connection = new MySqlConnection(connectionString);

        }



        private bool OpenConnection()

        {

            try

            {

                connection.Open();

                return true;

            }

            catch (MySqlException ex)

            {

                switch (ex.Number)

                {

                    case 0:

                        MessageBox.Show("Cannot connect to server. Contact administrator");

                        break;



                    case 1045:

                        MessageBox.Show("Invalid username/password, please try again");

                        break;

                }

                return false;

            }

        }



        private bool CloseConnection()

        {

            try

            {

                connection.Close();

                return true;

            }

            catch (MySqlException ex)

            {

                MessageBox.Show(ex.Message);

                return false;

            }

        }



        private void btnClear_Click(object sender, EventArgs e)

        {

            txtPName.Text = "";

            txtGName.Text = "";

            txtDescription.Text = "";

            txtBarcode.Text = "";

            txtCategory.Text = "";

            txtSPrice.Text = "";

            txtStock.Text = "";

            txtManufacturer.Text = "";

            dtpDate.Value = DateTime.Now;

            pbProduct.Image = null;          // Clear the image in the PictureBox

            imageFilePath = null;    // Clear the image file path

        }



        private void btnSave_Click(object sender, EventArgs e)

        {

            {

                string productName = txtPName.Text.Trim();

                string genericName = txtGName.Text.Trim();

                string description = txtDescription.Text.Trim();

                string barcode = txtBarcode.Text.Trim();

                string category = txtCategory.Text.Trim();

                string sellingPrice = txtSPrice.Text.Trim();

                string stockQuantity = txtStock.Text.Trim();

                string manufacturer = txtManufacturer.Text.Trim();

                DateTime expiryDate = dtpDate.Value;



                if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(sellingPrice) || string.IsNullOrEmpty(stockQuantity))

                {

                    MessageBox.Show("Product Name, Selling Price, and Stock Quantity are required fields.");

                    return;

                }



                if (!decimal.TryParse(sellingPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || !int.TryParse(stockQuantity, out int stock))

                {

                    MessageBox.Show("Invalid Selling Price or Stock Quantity format.");

                    return;

                }



                // Image handling

                byte[] productImage = null;

                if (!string.IsNullOrEmpty(imageFilePath)) //check if an image has been selected

                {

                    try

                    {

                        productImage = File.ReadAllBytes(imageFilePath); //convert image to binary

                    }

                    catch (Exception ex)

                    {

                        MessageBox.Show("Error reading image file: " + ex.Message);

                        return; // Stop saving if there's an issue with the image

                    }

                }



                // Check if no image is attached and confirm with the user

                if (productImage == null)

                {

                    var imgResult = MessageBox.Show(

                      "No image is attached to this product. Do you want to continue without an image?",

                      "No Image Attached",

                      MessageBoxButtons.YesNo,

                      MessageBoxIcon.Warning

                    );

                    if (imgResult == DialogResult.No)

                        return;    // abort save, let user attach an image

                }



                string query = "INSERT INTO products (product_name, generic_name, description, barcode, category, selling_price, stock_quantity, manufacturer, expiry_date, product_image) " +

                        "VALUES (@product_name, @generic_name, @description, @barcode, @category, @selling_price, @stock_quantity, @manufacturer, @expiry_date, @product_image)";



                // Show confirmation dialog

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to save this product?", "Confirm Save", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)

                {

                    if (OpenConnection())

                    {

                        MySqlCommand command = new MySqlCommand(query, connection);

                        command.Parameters.AddWithValue("@product_name", productName);

                        command.Parameters.AddWithValue("@generic_name", genericName);

                        command.Parameters.AddWithValue("@description", description);

                        command.Parameters.AddWithValue("@barcode", barcode);

                        command.Parameters.AddWithValue("@category", category);

                        command.Parameters.AddWithValue("@selling_price", price);

                        command.Parameters.AddWithValue("@stock_quantity", stock);

                        command.Parameters.AddWithValue("@manufacturer", manufacturer);

                        command.Parameters.AddWithValue("@expiry_date", expiryDate.ToString("yyyy-MM-dd"));

                        command.Parameters.AddWithValue("@product_image", productImage != null ? (object)productImage : DBNull.Value); // Handle null image



                        if (command.ExecuteNonQuery() > 0)

                        {

                            MessageBox.Show("Product saved successfully!");

                            btnClear_Click(sender, e); // Clear the form after successful save

                        }

                        else

                        {

                            MessageBox.Show("Failed to save product.");

                        }



                        CloseConnection();

                    }

                }

                // If DialogResult.No, do nothing (don't save)

            }

        }



        private void btnUpload_Click(object sender, EventArgs e)

        {

            {

                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif|All files (*.*)|*.*";

                openFileDialog.Title = "Select Product Image";



                if (openFileDialog.ShowDialog() == DialogResult.OK)

                {

                    imageFilePath = openFileDialog.FileName; // Store the file path

                    pbProduct.Image = new Bitmap(imageFilePath); // Load the image into the PictureBox

                }

            }

        }



        private void InitializeInputRestrictions()

        {

            // Restrict input in the Barcode textbox to numbers only.

            txtBarcode.KeyPress += (sender, e) =>

            {

                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))

                {

                    e.Handled = true; // Suppress the character

                }

            };



            // Restrict input in the Selling Price textbox to numbers and a single decimal point.

            txtSPrice.KeyPress += (sender, e) =>

            {

                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.' || (e.KeyChar == '.' && txtSPrice.Text.Contains("."))))

                {

                    e.Handled = true;

                }

            };



            // Restrict input in the Stock Quantity textbox to numbers only.

            txtStock.KeyPress += (sender, e) =>

            {

                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))

                {

                    e.Handled = true;

                }

            };

        }

    }

}