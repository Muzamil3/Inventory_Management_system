//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Configuration;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class Customers : Form
//    {
//        // Use ConfigurationManager to get the connection string
//        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString);
//        int selectedCustomerID = 0;

//        public Customers()
//        {
//            InitializeComponent();
//            LoadCustomerCombo();
//        }

//        // Load combo box with customer Shopnames
//        private void LoadCustomerCombo()
//        {
//            try
//            {
//                comboBox1.Items.Clear();
//                con.Open();
//                SqlCommand cmd = new SqlCommand("SELECT CustomerID, Shopname FROM Customer", con);
//                SqlDataReader reader = cmd.ExecuteReader();
//                while (reader.Read())
//                {
//                    comboBox1.Items.Add(new ComboBoxItem(reader["Shopname"].ToString(), Convert.ToInt32(reader["CustomerID"])));
//                }
//                reader.Close();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            finally { con.Close(); }
//        }

//        // Save new customer
//        private void save_Customer_btn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                con.Open();
//                SqlCommand cmd = new SqlCommand(
//                    "INSERT INTO Customer (fName, lName, Phone, Address, Shopname) VALUES (@f, @l, @p, @a, @s)", con);

//                cmd.Parameters.AddWithValue("@f", emp_name_txt.Text);      // First Name
//                cmd.Parameters.AddWithValue("@l", emp_fn_txt.Text);        // Last Name
//                cmd.Parameters.AddWithValue("@p", emp_cnic_txt.Text);      // Phone
//                cmd.Parameters.AddWithValue("@a", emp_address_txt.Text);   // Address
//                cmd.Parameters.AddWithValue("@s", emp_un_txt.Text);        // Shop Name

//                cmd.ExecuteNonQuery();
//                MessageBox.Show("Customer saved successfully!");
//                ClearFields();
//                LoadCustomerCombo();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            finally { con.Close(); }
//        }

//        // Edit selected customer
//        private void editCustomer_Click(object sender, EventArgs e)
//        {
//            if (selectedCustomerID == 0)
//            {
//                MessageBox.Show("Please select a customer first!");
//                return;
//            }

//            try
//            {
//                con.Open();
//                SqlCommand cmd = new SqlCommand(
//                    "UPDATE Customer SET fName=@f, lName=@l, Phone=@p, Address=@a, Shopname=@s WHERE CustomerID=@id", con);

//                cmd.Parameters.AddWithValue("@f", emp_name_txt.Text);      // First Name
//                cmd.Parameters.AddWithValue("@l", emp_fn_txt.Text);        // Last Name
//                cmd.Parameters.AddWithValue("@p", emp_cnic_txt.Text);      // Phone
//                cmd.Parameters.AddWithValue("@a", emp_address_txt.Text);   // Address
//                cmd.Parameters.AddWithValue("@s", emp_un_txt.Text);        // Shop Name
//                cmd.Parameters.AddWithValue("@id", selectedCustomerID);

//                cmd.ExecuteNonQuery();
//                MessageBox.Show("Customer updated successfully!");
//                ClearFields();
//                LoadCustomerCombo();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            finally { con.Close(); }
//        }

//        // Populate fields when combo box selection changes
//        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (comboBox1.SelectedItem is ComboBoxItem item)
//            {
//                selectedCustomerID = item.Value;
//                try
//                {
//                    con.Open();
//                    SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE CustomerID=@id", con);
//                    cmd.Parameters.AddWithValue("@id", selectedCustomerID);
//                    SqlDataReader reader = cmd.ExecuteReader();
//                    if (reader.Read())
//                    {
//                        emp_name_txt.Text = reader["fName"].ToString();
//                        emp_fn_txt.Text = reader["lName"].ToString();
//                        emp_cnic_txt.Text = reader["Phone"].ToString();
//                        emp_address_txt.Text = reader["Address"].ToString();
//                        emp_un_txt.Text = reader["Shopname"].ToString();
//                    }
//                    reader.Close();
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show(ex.Message);
//                }
//                finally { con.Close(); }
//            }
//        }

//        private void ClearFields()
//        {
//            emp_name_txt.Clear();
//            emp_fn_txt.Clear();
//            emp_cnic_txt.Clear();
//            emp_address_txt.Clear();
//            emp_un_txt.Clear();
//            selectedCustomerID = 0;
//        }
//    }

//    // Helper class to store ComboBox item text and value
//    public class ComboBoxItem
//    {
//        public string Text { get; set; }
//        public int Value { get; set; }

//        public ComboBoxItem(string text, int value)
//        {
//            Text = text;
//            Value = value;
//        }

//        public override string ToString()
//        {
//            return Text;
//        }
//    }
//}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace dbProject2._0
{
    public partial class Customers : Form
    {
        int selectedCustomerID = 0;

        public Customers()
        {
            InitializeComponent();
            LoadCustomerCombo();
        }

        // Load combo box with customer Shopnames
        private void LoadCustomerCombo()
        {
            try
            {
                comboBox1.Items.Clear();
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT CustomerID, Shopname FROM Customer", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        comboBox1.Items.Add(new ComboBoxItem(reader["Shopname"].ToString(), Convert.ToInt32(reader["CustomerID"])));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        // Save new customer
        private void save_Customer_btn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString))

                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Customer (fName, lName, Phone, Address, Shopname) VALUES (@f, @l, @p, @a, @s)", con);

                    cmd.Parameters.AddWithValue("@f", emp_fn_txt.Text);
                    cmd.Parameters.AddWithValue("@l", emp_name_txt.Text);
                    cmd.Parameters.AddWithValue("@p", emp_cnic_txt.Text);
                    cmd.Parameters.AddWithValue("@a", emp_address_txt.Text);
                    cmd.Parameters.AddWithValue("@s", emp_un_txt.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer saved successfully!");
                    ClearFields();
                    LoadCustomerCombo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving customer: " + ex.Message);
            }
        }

        // Edit selected customer
        private void editCustomer_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == 0)
            {
                MessageBox.Show("Please select a customer first!");
                return;
            }

            try
            {
               
                using (SqlConnection con = new SqlConnection(@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Customer SET fName=@f, lName=@l, Phone=@p, Address=@a, Shopname=@s WHERE CustomerID=@id", con);

                    cmd.Parameters.AddWithValue("@f", emp_fn_txt.Text);
                    cmd.Parameters.AddWithValue("@l", emp_name_txt.Text);
                    cmd.Parameters.AddWithValue("@p", emp_cnic_txt.Text);
                    cmd.Parameters.AddWithValue("@a", emp_address_txt.Text);
                    cmd.Parameters.AddWithValue("@s", emp_un_txt.Text);
                    cmd.Parameters.AddWithValue("@id", selectedCustomerID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer updated successfully!");
                    ClearFields();
                    LoadCustomerCombo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }

        // Populate fields when combo box selection changes
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is ComboBoxItem item)
            {
                selectedCustomerID = item.Value;
                try
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE CustomerID=@id", con);
                        cmd.Parameters.AddWithValue("@id", selectedCustomerID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            emp_fn_txt.Text = reader["fName"].ToString();
                            emp_name_txt.Text = reader["lName"].ToString();
                            emp_cnic_txt.Text = reader["Phone"].ToString();
                            emp_address_txt.Text = reader["Address"].ToString();
                            emp_un_txt.Text = reader["Shopname"].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading customer details: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            emp_fn_txt.Clear();
            emp_name_txt.Clear();
            emp_cnic_txt.Clear();
            emp_address_txt.Clear();
            emp_un_txt.Clear();
            selectedCustomerID = 0;
        }
    }

    // Helper class to store ComboBox item text and value
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public ComboBoxItem(string text, int value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
