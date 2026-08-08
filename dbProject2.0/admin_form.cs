using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class admin_form : Form
    {
        public admin_form()
        {
            InitializeComponent();
        }
        public void LoadFormInPanel(Form f)
        {
            load_panel.Controls.Clear();

            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            load_panel.Controls.Add(f);
            f.Show();
        }


        private void Supplier_btn_Click(object sender, EventArgs e)
        {
            // 1. Clear previous controls in the panel (optional)
            load_panel.Controls.Clear();

            // 2. Create an instance of the form to load
            sup_opt_form supForm = new sup_opt_form();

            // 3. Allow it to be embedded inside a panel
            supForm.TopLevel = false;

            // 4. Remove borders and title bar
            supForm.FormBorderStyle = FormBorderStyle.None;

            // 5. Make the form stretch to fill the panel
            supForm.Dock = DockStyle.Fill;

            // 6. Add the form to the panel
            load_panel.Controls.Add(supForm);

            // 7. Show the form
            supForm.Show();
        }


        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            dashboard_form dash = new dashboard_form();

            // Load dashboard into panel
            LoadFormInPanel(dash);

            // 🔥 REFRESH VALUES EVERY TIME
            dash.RefreshDashboard();
        }




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void supplier_panel_close_app_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void ClearAllFields()
        {
            foreach (Control c in this.Controls)
            {
                ClearFieldsRecursive(c);
            }
        }

        private void ClearFieldsRecursive(Control control)
        {
            if (control is TextBox)
                control.Text = "";

            if (control is ComboBox)
                ((ComboBox)control).SelectedIndex = -1;

            foreach (Control child in control.Controls)
            {
                ClearFieldsRecursive(child);
            }
        }


        //private void sup_add_btn_Click(object sender, EventArgs e)
        //{
        //    // Read values from textboxes
        //    string name = sup_name_txt.Text;
        //    string phone = sup_phone_txt.Text;
        //    string address = sup_address_txt.Text;
        //    string email = sup_email_txt.Text;
        //    string brandname = sup_br_combo.Text;  // ComboBox value

        //    // Validation (Brandname must NOT be NULL because table requires it)
        //    if (string.IsNullOrWhiteSpace(brandname))
        //    {
        //        MessageBox.Show("Brand Name cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    try
        //    {
        //        // Use connection string from App.config
        //        string conStr =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();

        //            string query = "INSERT INTO Supplier (Name, Phone, Address, Email, Brandname) " +
        //                           "VALUES (@Name, @Phone, @Address, @Email, @Brandname)";

        //            SqlCommand cmd = new SqlCommand(query, con);

        //            // Add values to query
        //            cmd.Parameters.AddWithValue("@Name", name);
        //            cmd.Parameters.AddWithValue("@Phone", phone);
        //            cmd.Parameters.AddWithValue("@Address", address);
        //            cmd.Parameters.AddWithValue("@Email", email);
        //            cmd.Parameters.AddWithValue("@Brandname", brandname);

        //            int rows = cmd.ExecuteNonQuery();

        //            if (rows > 0)
        //            {
        //                MessageBox.Show("Supplier Added Successfully!");

        //                // ------------------------------
        //                // Update ComboBox immediately
        //                // ------------------------------
        //                sup_br_combo.Items.Clear();
        //                string reloadQuery = "SELECT Brandname FROM Supplier ORDER BY Brandname";
        //                SqlCommand reloadCmd = new SqlCommand(reloadQuery, con);
        //                SqlDataReader dr = reloadCmd.ExecuteReader();
        //                while (dr.Read())
        //                {
        //                    sup_br_combo.Items.Add(dr["Brandname"].ToString());
        //                }
        //                dr.Close();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Error inserting data!");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Database Error: " + ex.Message);
        //    }

        //    // Clear all text fields after adding
        //    ClearAllFields();
        //}

        //private void sup_fetch_btn_Click(object sender, EventArgs e)
        //{
        //    string brandname = sup_br_combo.Text; // brand name entered/selected

        //    if (string.IsNullOrWhiteSpace(brandname))
        //    {
        //        MessageBox.Show("Please enter/select a Brand Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    try
        //    {
        //        string conStr =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();

        //            string query = "SELECT * FROM Supplier WHERE Brandname = @Brandname";

        //            SqlCommand cmd = new SqlCommand(query, con);
        //            cmd.Parameters.AddWithValue("@Brandname", brandname);

        //            SqlDataReader dr = cmd.ExecuteReader();

        //            if (dr.Read()) // If record found
        //            {
        //                sup_id_txt.Text = dr["SupId"].ToString();
        //                sup_name_txt.Text = dr["Name"].ToString();
        //                sup_phone_txt.Text = dr["Phone"].ToString();
        //                sup_address_txt.Text = dr["Address"].ToString();
        //                sup_email_txt.Text = dr["Email"].ToString();
        //                sup_br_combo.Text = dr["Brandname"].ToString();
        //            }
        //            else
        //            {
        //                MessageBox.Show("No Supplier found with this Brand Name!");
        //            }

        //            dr.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Database Error: " + ex.Message);
        //    }
        //}

        //        private void sup_save_btn_Click(object sender, EventArgs e)
        //{
        //    if (sup_br_combo.Text == "")
        //    {
        //        MessageBox.Show("Please enter or select a Brand Name!");
        //        return;
        //    }

        //    try
        //    {
        //        string cs = System.Configuration.ConfigurationManager
        //                    .ConnectionStrings["MyConnectionString"].ConnectionString;

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();

        //            string query = @"UPDATE Supplier 
        //                             SET Name=@Name, 
        //                                 Phone=@Phone, 
        //                                 Address=@Address, 
        //                                 Email=@Email
        //                             WHERE Brandname=@Brandname";

        //            SqlCommand cmd = new SqlCommand(query, con);

        //            cmd.Parameters.AddWithValue("@Brandname", sup_br_combo.Text);
        //            cmd.Parameters.AddWithValue("@Name", sup_name_txt.Text);
        //            cmd.Parameters.AddWithValue("@Phone", sup_phone_txt.Text);
        //            cmd.Parameters.AddWithValue("@Address", sup_address_txt.Text);
        //            cmd.Parameters.AddWithValue("@Email", sup_email_txt.Text);

        //            int rows = cmd.ExecuteNonQuery();

        //            if (rows > 0)
        //            {
        //                MessageBox.Show("Supplier Updated Successfully!");

        //                // ------------------------------
        //                // Refresh ComboBox immediately
        //                // ------------------------------
        //                sup_br_combo.Items.Clear();

        //                string reloadQuery = "SELECT Brandname FROM Supplier ORDER BY Brandname";
        //                SqlCommand reloadCmd = new SqlCommand(reloadQuery, con);
        //                SqlDataReader dr = reloadCmd.ExecuteReader();

        //                while (dr.Read())
        //                {
        //                    sup_br_combo.Items.Add(dr["Brandname"].ToString());
        //                }

        //                dr.Close();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Nothing Updated. Brand Not Found.");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }

        //    ClearAllFields();
        //}


        private void Employee_btn_Click(object sender, EventArgs e)
        {
            emp_opt_form empForm = new emp_opt_form();

            // Use the reusable method to load any form into load_panel
            LoadFormInPanel(empForm);
        }




        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();   // create login form object
            loginForm.Show();                // show login form
            this.Close();                    // close admin_form
        }


        private void Product_btn_Click(object sender, EventArgs e)
        {
            Products products = new Products();
            LoadFormInPanel(products); // Load the form inside the panel
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customers customer = new Customers();
            LoadFormInPanel(customer);
        }

        private void Report_btn_Click(object sender, EventArgs e)
        {
            Reports reports = new Reports();
            LoadFormInPanel(reports);
        }
    }
}
