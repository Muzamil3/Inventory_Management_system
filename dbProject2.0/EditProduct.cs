
//using System;
//using System.Data.SqlClient;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class EditProduct : Form
//    {
//        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";
//        private string currentBrand = ""; // store Brandname of selected product
//        private admin_form adminForm;      // reference to admin_form
//        private Products productsForm;
//        public EditProduct(admin_form admin, Products products)
//        {

//            this.adminForm = admin;
//            this.productsForm = products;
//            InitializeComponent();
//            SetupComboBox();
//            LoadProducts();
//        }

//        // Setup ComboBox for autocomplete
//        private void SetupComboBox()
//        {
//            cmbProducts.DropDownStyle = ComboBoxStyle.DropDown;
//            cmbProducts.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
//            cmbProducts.AutoCompleteSource = AutoCompleteSource.ListItems;
//        }

//        // Load product names into ComboBox
//        private void LoadProducts()
//        {
//            try
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    con.Open();
//                    string query = "SELECT Name FROM dbo.Product";
//                    SqlCommand cmd = new SqlCommand(query, con);
//                    SqlDataReader reader = cmd.ExecuteReader();

//                    cmbProducts.Items.Clear();
//                    while (reader.Read())
//                    {
//                        cmbProducts.Items.Add(reader["Name"].ToString());
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading products: " + ex.Message);
//            }
//        }

//        // Close form
//        private void labelClose_Click(object sender, EventArgs e)
//        {
//            Application.Exit();
//        }

//        // Back button
//        private void btnBack_Click(object sender, EventArgs e)
//        {
//            this.Close();
//            adminForm.Show();
//            productsForm.ShowAgain();
//        }

//        // ComboBox events
//        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            LoadProductDetails(cmbProducts.Text);
//        }

//        private void cmbProducts_TextChanged(object sender, EventArgs e)
//        {
//            if (!string.IsNullOrEmpty(cmbProducts.Text))
//                LoadProductDetails(cmbProducts.Text);
//        }

//        // Load product details from database
//        private void LoadProductDetails(string productName)
//        {
//            try
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    con.Open();
//                    string query = "SELECT * FROM dbo.Product WHERE Name=@name";
//                    SqlCommand cmd = new SqlCommand(query, con);
//                    cmd.Parameters.AddWithValue("@name", productName);

//                    SqlDataReader reader = cmd.ExecuteReader();
//                    if (reader.Read())
//                    {
//                        txtName.Text = reader["Name"].ToString();
//                        txtCategory.Text = reader["Category"].ToString();
//                        txtCostPrice.Text = reader["CostPrice"].ToString();
//                        txtSalePrice.Text = reader["SalePrice"].ToString();
//                        numQuantity.Value = Convert.ToDecimal(reader["Quantity"]);

//                        // Store Brandname internally
//                        currentBrand = reader["Brandname"].ToString();
//                    }
//                    else
//                    {
//                        ClearFields();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error fetching product: " + ex.Message);
//            }
//        }

//        // Save edited product
//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrEmpty(txtName.Text))
//            {
//                MessageBox.Show("No product selected to update!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    con.Open();
//                    string query = @"UPDATE dbo.Product 
//                                     SET Name=@name, Category=@category, CostPrice=@cost, SalePrice=@sale, Quantity=@qty, Brandname=@brand
//                                     WHERE Name=@originalName";

//                    SqlCommand cmd = new SqlCommand(query, con);
//                    cmd.Parameters.AddWithValue("@name", txtName.Text);
//                    cmd.Parameters.AddWithValue("@category", txtCategory.Text);
//                    cmd.Parameters.AddWithValue("@cost", Convert.ToDecimal(txtCostPrice.Text));
//                    cmd.Parameters.AddWithValue("@sale", Convert.ToDecimal(txtSalePrice.Text));
//                    cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(numQuantity.Value));
//                    cmd.Parameters.AddWithValue("@brand", currentBrand);
//                    cmd.Parameters.AddWithValue("@originalName", cmbProducts.Text);

//                    int rows = cmd.ExecuteNonQuery();
//                    if (rows > 0)
//                    {
//                        MessageBox.Show("Product updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        LoadProducts();
//                        ClearFields();
//                    }
//                    else
//                    {
//                        MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error updating product: " + ex.Message);
//            }
//        }

//        // Clear fields
//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ClearFields();
//        }

//        private void ClearFields()
//        {
//            cmbProducts.Text = "";
//            txtName.Text = "";
//            txtCategory.Text = "";
//            txtCostPrice.Text = "";
//            txtSalePrice.Text = "";
//            numQuantity.Value = 0;
//            currentBrand = "";
//        }
//    }
//}
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class EditProduct : Form
    {
        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";
        private string currentBrand = ""; // store Brandname of selected product

        public EditProduct()
        {
            InitializeComponent();
            SetupComboBox();
            LoadProducts();
        }

        // Setup ComboBox for autocomplete
        private void SetupComboBox()
        {
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProducts.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducts.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        // Load product names into ComboBox
        private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Name FROM dbo.Product";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbProducts.Items.Clear();
                    while (reader.Read())
                    {
                        cmbProducts.Items.Add(reader["Name"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        // Close form
        private void labelClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ComboBox events
        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProductDetails(cmbProducts.Text);
        }

        private void cmbProducts_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbProducts.Text))
                LoadProductDetails(cmbProducts.Text);
        }

        // Load product details from database
        private void LoadProductDetails(string productName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM dbo.Product WHERE Name=@name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", productName);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        txtCategory.Text = reader["Category"].ToString();
                        txtCostPrice.Text = reader["CostPrice"].ToString();
                        txtSalePrice.Text = reader["SalePrice"].ToString();
                        numQuantity.Value = Convert.ToDecimal(reader["Quantity"]);

                        // Store Brandname internally
                        currentBrand = reader["Brandname"].ToString();
                    }
                    else
                    {
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching product: " + ex.Message);
            }
        }

        // Save edited product
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("No product selected to update!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"UPDATE dbo.Product 
                                     SET Name=@name, Category=@category, CostPrice=@cost, SalePrice=@sale, Quantity=@qty, Brandname=@brand
                                     WHERE Name=@originalName";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@cost", Convert.ToDecimal(txtCostPrice.Text));
                    cmd.Parameters.AddWithValue("@sale", Convert.ToDecimal(txtSalePrice.Text));
                    cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(numQuantity.Value));
                    cmd.Parameters.AddWithValue("@brand", currentBrand);
                    cmd.Parameters.AddWithValue("@originalName", cmbProducts.Text);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Product updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbProducts.Text = "";
            txtName.Text = "";
            txtCategory.Text = "";
            txtCostPrice.Text = "";
            txtSalePrice.Text = "";
            numQuantity.Value = 0;
            currentBrand = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
