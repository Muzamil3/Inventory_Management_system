//using System;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class ViewProducts : Form
//    {
//        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";
//        private admin_form adminForm;      // reference to admin_form
//        private Products productsForm;
//        public ViewProducts(admin_form admin, Products products)
//        {
//            this.adminForm = admin;
//            this.productsForm = products;
//            InitializeComponent();
//            SetupSearchBox();
//            LoadProducts();
//        }

//        private void SetupSearchBox()
//        {
//            cmbSearch.DropDownStyle = ComboBoxStyle.DropDown;
//            cmbSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
//            cmbSearch.AutoCompleteSource = AutoCompleteSource.ListItems;

//            LoadProductNames();
//        }

//        private void LoadProductNames()
//        {
//            try
//            {
//                cmbSearch.Items.Clear();
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    con.Open();
//                    string query = "SELECT Name FROM Product ORDER BY Name";
//                    using (SqlCommand cmd = new SqlCommand(query, con))
//                    using (SqlDataReader rdr = cmd.ExecuteReader())
//                    {
//                        while (rdr.Read())
//                        {
//                            cmbSearch.Items.Add(rdr["Name"].ToString());
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading product names: " + ex.Message);
//            }
//        }

//        private void LoadProducts(string filterName = "")
//        {
//            flowProducts.Controls.Clear();

//            try
//            {
//                using (SqlConnection con = new SqlConnection(connectionString))
//                {
//                    con.Open();
//                    string query = "SELECT ProductId, Name, Category, CostPrice, SalePrice, Quantity, Brandname FROM Product";

//                    if (!string.IsNullOrWhiteSpace(filterName))
//                        query += " WHERE Name LIKE @name";

//                    using (SqlCommand cmd = new SqlCommand(query, con))
//                    {
//                        if (!string.IsNullOrWhiteSpace(filterName))
//                            cmd.Parameters.AddWithValue("@name", "%" + filterName + "%");

//                        using (SqlDataReader rdr = cmd.ExecuteReader())
//                        {
//                            while (rdr.Read())
//                            {
//                                Panel card = CreateProductCard(rdr);
//                                flowProducts.Controls.Add(card);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error loading products: " + ex.Message);
//            }
//        }

//        private Panel CreateProductCard(SqlDataReader rdr)
//        {
//            Panel card = new Panel
//            {
//                Width = 300,
//                Height = 140,
//                BackColor = Color.White,
//                BorderStyle = BorderStyle.FixedSingle,
//                Padding = new Padding(8),
//                Margin = new Padding(10)
//            };

//            var lblName = new Label
//            {
//                Text = rdr["Name"].ToString(),
//                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
//                AutoSize = false,
//                Width = 260,
//                Height = 22,
//                Location = new Point(8, 6)
//            };

//            var lblDetails = new Label
//            {
//                Text =
//                    $"Category: {rdr["Category"]}\n" +
//                    $"Cost: Rs {Convert.ToDecimal(rdr["CostPrice"]):0.00}   Sale: Rs {Convert.ToDecimal(rdr["SalePrice"]):0.00}\n" +
//                    $"Qty: {rdr["Quantity"]}   Brand: {rdr["Brandname"]}",
//                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
//                AutoSize = false,
//                Width = 260,
//                Height = 80,
//                Location = new Point(8, 32)
//            };

//            // optional: store ProductId in Tag for later actions
//            card.Tag = Convert.ToInt32(rdr["ProductId"]);

//            card.Controls.Add(lblName);
//            card.Controls.Add(lblDetails);

//            // click to view more details (optional)
//            card.Click += (s, e) =>
//            {
//                int pid = (int)card.Tag;
//                MessageBox.Show($"Product ID: {pid}\nName: {rdr["Name"]}\nCategory: {rdr["Category"]}", "Product Details");
//            };

//            return card;
//        }

//        private void cmbSearch_TextChanged(object sender, EventArgs e)
//        {
//            LoadProducts(cmbSearch.Text);
//        }

//        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            LoadProducts(cmbSearch.Text);
//        }

//        private void btnRefresh_Click(object sender, EventArgs e)
//        {
//            cmbSearch.Text = "";
//            LoadProducts();
//            LoadProductNames();
//        }
//        private void labelClose_Click(object sender, EventArgs e)
//        {
//            Application.Exit(); // closes the form
//        }

//        private void lblTitle_Click(object sender, EventArgs e)
//        {

//        }

//        private void button1_Click(object sender, EventArgs e)
//        {
//            this.Close();
//            adminForm.Show();
//            productsForm.ShowAgain();
//        }

//    }
//}
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class ViewProducts : Form
    {
        private string connectionString =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

        public ViewProducts()
        {
            InitializeComponent();
            SetupSearchBox();
            LoadProducts();
        }

        private void SetupSearchBox()
        {
            cmbSearch.DropDownStyle = ComboBoxStyle.DropDown;
            cmbSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSearch.AutoCompleteSource = AutoCompleteSource.ListItems;

            LoadProductNames();
        }

        private void LoadProductNames()
        {
            try
            {
                cmbSearch.Items.Clear();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Name FROM Product ORDER BY Name";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            cmbSearch.Items.Add(rdr["Name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product names: " + ex.Message);
            }
        }

        private void LoadProducts(string filterName = "")
        {
            flowProducts.Controls.Clear();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ProductId, Name, Category, CostPrice, SalePrice, Quantity, Brandname FROM Product";

                    if (!string.IsNullOrWhiteSpace(filterName))
                        query += " WHERE Name LIKE @name";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(filterName))
                            cmd.Parameters.AddWithValue("@name", "%" + filterName + "%");

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                Panel card = CreateProductCard(rdr);
                                flowProducts.Controls.Add(card);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private Panel CreateProductCard(SqlDataReader rdr)
        {
            Panel card = new Panel
            {
                Width = 300,
                Height = 140,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                Margin = new Padding(10)
            };

            var lblName = new Label
            {
                Text = rdr["Name"].ToString(),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                Width = 260,
                Height = 22,
                Location = new Point(8, 6)
            };

            var lblDetails = new Label
            {
                Text =
                    $"Category: {rdr["Category"]}\n" +
                    $"Cost: Rs {Convert.ToDecimal(rdr["CostPrice"]):0.00}   Sale: Rs {Convert.ToDecimal(rdr["SalePrice"]):0.00}\n" +
                    $"Qty: {rdr["Quantity"]}   Brand: {rdr["Brandname"]}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = false,
                Width = 260,
                Height = 80,
                Location = new Point(8, 32)
            };

            card.Tag = Convert.ToInt32(rdr["ProductId"]);
            card.Controls.Add(lblName);
            card.Controls.Add(lblDetails);

            // click to view more details (optional)
            card.Click += (s, e) =>
            {
                int pid = (int)card.Tag;
                MessageBox.Show($"Product ID: {pid}\nName: {rdr["Name"]}\nCategory: {rdr["Category"]}", "Product Details");
            };

            return card;
        }

        private void cmbSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(cmbSearch.Text);
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts(cmbSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cmbSearch.Text = "";
            LoadProducts();
            LoadProductNames();
        }

        private void labelClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // optional
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
