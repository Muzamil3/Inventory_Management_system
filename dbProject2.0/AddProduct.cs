

//using System;
//using System.Configuration;
//using System.Data.SqlClient;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class AddProduct : Form
//    {
//        private admin_form adminForm;      // reference to admin_form
//        private Products productsForm;     // reference to Products form

//        // Pass references in constructor
//        public AddProduct(admin_form admin, Products products)
//        {
//            InitializeComponent();
//            this.adminForm = admin;
//            this.productsForm = products;

//            LoadSuppliers();
//        }

//        // Load supplier names from Supplier table
//        private void LoadSuppliers()
//        {
//            try
//            {
//                string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
//                using (SqlConnection conn = new SqlConnection(connStr))
//                {
//                    conn.Open();
//                    string query = "SELECT Brandname FROM Supplier";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        SqlDataReader reader = cmd.ExecuteReader();
//                        while (reader.Read())
//                        {
//                            comboSupplier.Items.Add(reader["Brandname"].ToString());
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading suppliers: " + ex.Message);
//            }
//        }

//        // Close application
//        private void labelClose_Click(object sender, EventArgs e)
//        {
//            Application.Exit();
//        }

//        // Back button: close AddProduct, show admin + products
//        private void btnBack_Click(object sender, EventArgs e)
//        {
//            this.Close();
//            adminForm.Show();
//            productsForm.ShowAgain();
//        }

//        // Update total amount when quantity or cost changes
//        private void UpdateTotal()
//        {
//            if (decimal.TryParse(txtCostPrice.Text, out decimal cost))
//            {
//                decimal total = cost * numQuantity.Value;
//                txtTotalAmount.Text = total.ToString("0.00");
//            }
//        }

//        private void txtCostPrice_TextChanged(object sender, EventArgs e)
//        {
//            UpdateTotal();
//        }

//        private void numQuantity_ValueChanged(object sender, EventArgs e)
//        {
//            UpdateTotal();
//        }

//        // Clear form fields
//        private void ClearFields()
//        {
//            dtpDate.Value = DateTime.Now;
//            comboSupplier.SelectedIndex = -1;
//            txtName.Text = "";
//            txtCategory.Text = "";
//            numQuantity.Value = 0;
//            txtCostPrice.Text = "";
//            txtSalePrice.Text = "";
//            txtTotalAmount.Text = "";
//        }

//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ClearFields();
//        }

//        // Save product and update supplier account
//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (comboSupplier.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please select a supplier.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
//            {
//                MessageBox.Show("Please enter product name and category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            try
//            {
//                string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
//                using (SqlConnection conn = new SqlConnection(connStr))
//                {
//                    conn.Open();

//                    // Calculate total amount automatically
//                    decimal costPrice = decimal.Parse(txtCostPrice.Text);
//                    decimal salePrice = decimal.Parse(txtSalePrice.Text);
//                    int quantity = (int)numQuantity.Value;
//                    int totalAmount = (int)Math.Round(salePrice * quantity);

//                    // Insert product
//                    string productQuery = @"INSERT INTO Product 
//                                    (Name, Category, CostPrice, SalePrice, Quantity, Brandname)
//                                    VALUES (@Name, @Category, @CostPrice, @SalePrice, @Quantity, @Brandname)";

//                    using (SqlCommand cmd = new SqlCommand(productQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
//                        cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
//                        cmd.Parameters.AddWithValue("@CostPrice", costPrice);
//                        cmd.Parameters.AddWithValue("@SalePrice", salePrice);
//                        cmd.Parameters.AddWithValue("@Quantity", quantity);
//                        cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());

//                        cmd.ExecuteNonQuery();
//                    }

//                    // Insert supplier account record
//                    string supplierQuery = @"INSERT INTO SupplierAccount 
//                                     (Brandname, Amount, PaymentDate, BalanceAfter)
//                                     VALUES (@Brandname, @Amount, @PaymentDate, @BalanceAfter)";

//                    using (SqlCommand cmd = new SqlCommand(supplierQuery, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());
//                        cmd.Parameters.AddWithValue("@Amount", totalAmount);
//                        cmd.Parameters.AddWithValue("@PaymentDate", dtpDate.Value.Date);
//                        cmd.Parameters.AddWithValue("@BalanceAfter", totalAmount);

//                        cmd.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show("Product and supplier account saved successfully!", "Success",
//                                MessageBoxButtons.OK, MessageBoxIcon.Information);

//                // Close current form and show previous forms
//                this.Close();
//                adminForm.Show();
//                productsForm.ShowAgain();
//            }
//            catch (FormatException)
//            {
//                MessageBox.Show("Please enter valid numbers for Cost Price and Sale Price.", "Error",
//                                MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }


//    }
//}
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace dbProject2._0
{
    public partial class AddProduct : Form
    {
        // Constructor with no parameters
        public AddProduct()
        {
            InitializeComponent();
            LoadSuppliers();
        }
        // At the top of AddProduct.cs
       


        // Load supplier names from Supplier table
        private void LoadSuppliers()
        {
            try
            {

                string conStr =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";
             //   SqlConnection con = new SqlConnection(conStr);
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = "SELECT Brandname FROM Supplier";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            comboSupplier.Items.Add(reader["Brandname"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message);
            }
        }

        // Close application
        private void labelClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Update total amount when quantity or cost changes
        private void UpdateTotal()
        {
            if (decimal.TryParse(txtCostPrice.Text, out decimal cost))
            {
                decimal total = cost * numQuantity.Value;
                txtTotalAmount.Text = total.ToString("0.00");
            }
        }

        private void txtCostPrice_TextChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        // Clear form fields
        private void ClearFields()
        {
            dtpDate.Value = DateTime.Now;
            comboSupplier.SelectedIndex = -1;
            txtName.Text = "";
            txtCategory.Text = "";
            numQuantity.Value = 0;
            txtCostPrice.Text = "";
            txtSalePrice.Text = "";
            txtTotalAmount.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Save product and update supplier account
        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (comboSupplier.SelectedIndex == -1)
        //    {
        //        MessageBox.Show("Please select a supplier.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
        //    {
        //        MessageBox.Show("Please enter product name and category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        string connStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        //        using (SqlConnection conn = new SqlConnection(connStr))
        //        {
        //            conn.Open();

        //            decimal costPrice = decimal.Parse(txtCostPrice.Text);
        //            decimal salePrice = decimal.Parse(txtSalePrice.Text);
        //            int quantity = (int)numQuantity.Value;
        //            int totalAmount = (int)Math.Round(salePrice * quantity);

        //            // Insert product
        //            string productQuery = @"INSERT INTO Product 
        //                            (Name, Category, CostPrice, SalePrice, Quantity, Brandname)
        //                            VALUES (@Name, @Category, @CostPrice, @SalePrice, @Quantity, @Brandname)";

        //            using (SqlCommand cmd = new SqlCommand(productQuery, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
        //                cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
        //                cmd.Parameters.AddWithValue("@CostPrice", costPrice);
        //                cmd.Parameters.AddWithValue("@SalePrice", salePrice);
        //                cmd.Parameters.AddWithValue("@Quantity", quantity);
        //                cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());

        //                cmd.ExecuteNonQuery();
        //            }

        //            // Insert supplier account record
        //            string supplierQuery = @"INSERT INTO SupplierAccount 
        //                             (Brandname, Amount, PaymentDate, BalanceAfter)
        //                             VALUES (@Brandname, @Amount, @PaymentDate, @BalanceAfter)";

        //            using (SqlCommand cmd = new SqlCommand(supplierQuery, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());
        //                cmd.Parameters.AddWithValue("@Amount", totalAmount);
        //                cmd.Parameters.AddWithValue("@PaymentDate", dtpDate.Value.Date);
        //                cmd.Parameters.AddWithValue("@BalanceAfter", totalAmount);

        //                cmd.ExecuteNonQuery();
        //            }
        //        }

        //        MessageBox.Show("Product and supplier account saved successfully!", "Success",
        //                        MessageBoxButtons.OK, MessageBoxIcon.Information);

        //        // Just close current form (no references to adminForm or Products)
        //        this.Close();
        //    }
        //    catch (FormatException)
        //    {
        //        MessageBox.Show("Please enter valid numbers for Cost Price and Sale Price.", "Error",
        //                        MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboSupplier.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Please enter product name and category.");
                return;
            }
           
            try
            {
                 string con =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";
                       using (SqlConnection conn = new SqlConnection(con))
                       {

                conn.Open();

                    // ================= VALUES =================
                    decimal costPrice = decimal.Parse(txtCostPrice.Text);
                    decimal salePrice = decimal.Parse(txtSalePrice.Text);
                    int quantity = (int)numQuantity.Value;

                    decimal purchaseAmount = costPrice * quantity;

                    // ================= INSERT PRODUCT =================
                    string productQuery = @"INSERT INTO Product
                                    (Name, Category, CostPrice, SalePrice, Quantity, Brandname)
                                    VALUES
                                    (@Name, @Category, @CostPrice, @SalePrice, @Quantity, @Brandname)";

                    using (SqlCommand cmd = new SqlCommand(productQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@CostPrice", costPrice);
                        cmd.Parameters.AddWithValue("@SalePrice", salePrice);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }

                    // ================= GET PREVIOUS BALANCE =================
                    decimal previousBalance = 0;

                    string balanceQuery = @"SELECT TOP 1 Balance
                                    FROM SupplierAccount
                                    WHERE Brandname = @Brandname
                                    ORDER BY AccountID DESC";

                    using (SqlCommand cmd = new SqlCommand(balanceQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            previousBalance = Convert.ToDecimal(result);
                    }

                    decimal newBalance = previousBalance + purchaseAmount;

                    // ================= INSERT SUPPLIER ACCOUNT =================
                    string supplierQuery = @"INSERT INTO SupplierAccount
                                    (Brandname, TxnDate, Debit, Credit, Balance, Remarks)
                                    VALUES
                                    (@Brandname, @TxnDate, @Debit, @Credit, @Balance, @Remarks)";

                    using (SqlCommand cmd = new SqlCommand(supplierQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Brandname", comboSupplier.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@TxnDate", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@Debit", 0);
                        cmd.Parameters.AddWithValue("@Credit", purchaseAmount);
                        cmd.Parameters.AddWithValue("@Balance", newBalance);
                        cmd.Parameters.AddWithValue("@Remarks", "Product Purchase");

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product & Supplier Account saved successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
            if (Session.Role == "Admin")
            {
               this.Close();
            }
            else if (Session.Role == "Employee")
            {
                this.Close();
                new EmployeeDashboard().Show();
            }


        }




        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
