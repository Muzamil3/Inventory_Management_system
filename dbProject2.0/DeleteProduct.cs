
//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class DeleteProduct : Form
//    {
//        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

//        // Store ProductID for deletion
//        private int selectedProductID = -1;
//        private admin_form adminForm;      // reference to admin_form
//        private Products productsForm;
//        public DeleteProduct(admin_form admin,Products products)
//        {
//            this.adminForm = admin;
//            this.productsForm = products;
//            InitializeComponent();
//            SetupComboBox();
//            LoadProducts();
//        }

//        private void SetupComboBox()
//        {
//            cmbProducts.DropDownStyle = ComboBoxStyle.DropDown;
//            cmbProducts.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
//            cmbProducts.AutoCompleteSource = AutoCompleteSource.ListItems;
//        }

//        // Load products into ComboBox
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

//        // Close window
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

//        // Load product details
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
//                        selectedProductID = Convert.ToInt32(reader["ProductID"]);

//                        txtName.Text = reader["Name"].ToString();
//                        txtCategory.Text = reader["Category"].ToString();
//                        txtCostPrice.Text = reader["CostPrice"].ToString();
//                        txtSalePrice.Text = reader["SalePrice"].ToString();
//                        numQuantity.Value = Convert.ToDecimal(reader["Quantity"]);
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

//        private void btnDelete_Click(object sender, EventArgs e)
//        {
//            if (selectedProductID == -1)
//            {
//                MessageBox.Show("Please select a product to delete!", "Error",
//                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DialogResult confirm = MessageBox.Show(
//                $"Are you sure you want to delete '{txtName.Text}'?",
//                "Confirm Delete",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Warning
//            );

//            if (confirm == DialogResult.Yes)
//            {
//                try
//                {
//                    using (SqlConnection con = new SqlConnection(connectionString))
//                    {
//                        con.Open();

//                        // ✅ Delete dependent records FIRST (according to your schema)
//                        string deleteDependent = @"
//                    DELETE FROM SaleItem WHERE ProductID = @id;
//                    DELETE FROM ReturnItem WHERE ProductID = @id;
//                    DELETE FROM DamagedStock WHERE ProductID = @id;
//                ";

//                        using (SqlCommand cmdDep = new SqlCommand(deleteDependent, con))
//                        {
//                            cmdDep.Parameters.AddWithValue("@id", selectedProductID);
//                            cmdDep.ExecuteNonQuery();
//                        }

//                        // ✅ Now delete product
//                        string deleteProduct = "DELETE FROM Product WHERE ProductId = @id";

//                        using (SqlCommand cmdProd = new SqlCommand(deleteProduct, con))
//                        {
//                            cmdProd.Parameters.AddWithValue("@id", selectedProductID);
//                            int rows = cmdProd.ExecuteNonQuery();

//                            if (rows > 0)
//                            {
//                                MessageBox.Show("Product deleted successfully!",
//                                                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                                LoadProducts();
//                                ClearFields();
//                            }
//                            else
//                            {
//                                MessageBox.Show("Product not found!",
//                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            }
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Error deleting product: " + ex.Message);
//                }
//            }
//        }


//        // Clear fields
//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ClearFields();
//        }

//        private void ClearFields()
//        {
//            selectedProductID = -1;
//            txtName.Text = "";
//            txtCategory.Text = "";
//            txtCostPrice.Text = "";
//            txtSalePrice.Text = "";
//            numQuantity.Value = 0;
//            cmbProducts.Text = "";
//        }
//    }
//}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class DeleteProduct : Form
    {
        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

        // Store ProductID for deletion
        private int selectedProductID = -1;

        public DeleteProduct()
        {
            InitializeComponent();
            SetupComboBox();
            LoadProducts();
        }

        private void SetupComboBox()
        {
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProducts.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducts.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        // Load products into ComboBox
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

        // Close window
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

        // Load product details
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
                        selectedProductID = Convert.ToInt32(reader["ProductID"]);

                        txtName.Text = reader["Name"].ToString();
                        txtCategory.Text = reader["Category"].ToString();
                        txtCostPrice.Text = reader["CostPrice"].ToString();
                        txtSalePrice.Text = reader["SalePrice"].ToString();
                        numQuantity.Value = Convert.ToDecimal(reader["Quantity"]);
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductID == -1)
            {
                MessageBox.Show("Please select a product to delete!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete '{txtName.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // Delete dependent records
                        string deleteDependent = @"
                    DELETE FROM SaleItem WHERE ProductID = @id;
                    DELETE FROM ReturnItem WHERE ProductID = @id;
                    DELETE FROM DamagedStock WHERE ProductID = @id;
                ";

                        using (SqlCommand cmdDep = new SqlCommand(deleteDependent, con))
                        {
                            cmdDep.Parameters.AddWithValue("@id", selectedProductID);
                            cmdDep.ExecuteNonQuery();
                        }

                        // Delete product
                        string deleteProduct = "DELETE FROM Product WHERE ProductId = @id";

                        using (SqlCommand cmdProd = new SqlCommand(deleteProduct, con))
                        {
                            cmdProd.Parameters.AddWithValue("@id", selectedProductID);
                            int rows = cmdProd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Product deleted successfully!",
                                                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                LoadProducts();
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show("Product not found!",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting product: " + ex.Message);
                }
            }
        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedProductID = -1;
            txtName.Text = "";
            txtCategory.Text = "";
            txtCostPrice.Text = "";
            txtSalePrice.Text = "";
            numQuantity.Value = 0;
            cmbProducts.Text = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
