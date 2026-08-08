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
    public partial class supplier_form : Form
    {
        public supplier_form()
        {
            InitializeComponent();
        }

        private void ClearAllFields()
        {
            ClearControls(this);
        }

        private void ClearControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Clear TextBox
                if (c is TextBox)
                {
                    c.Text = "";
                }
                // Reset ComboBox
                else if (c is ComboBox)
                {
                    ((ComboBox)c).SelectedIndex = -1;
                    c.Text = "";
                }
                // Recursive call for nested controls
                else if (c.HasChildren)
                {
                    ClearControls(c);
                }
            }
        }


        private void back_btn_Click(object sender, EventArgs e)
        {
            // Get admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                sup_opt_form supOpt = new sup_opt_form();
                admin.LoadFormInPanel(supOpt);
            }
        }

        private void sup_add_btn_Click(object sender, EventArgs e)
        {
            // 1. Read values from textboxes
            string name = sup_name_txt.Text.Trim();
            string phone = sup_phone_txt.Text.Trim();
            string address = sup_address_txt.Text.Trim();
            string email = sup_email_txt.Text.Trim();
            string brandname = sup_br_txt.Text.Trim();   // TEXTBOX now

            // 2. Validation (Brandname is mandatory)
            if (string.IsNullOrWhiteSpace(brandname))
            {
                MessageBox.Show("Brand Name is required!",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["MyConnectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"INSERT INTO Supplier
                             (Name, Phone, Address, Email, Brandname)
                             VALUES
                             (@Name, @Phone, @Address, @Email, @Brandname)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Brandname", brandname);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Supplier Added Successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                // 3. Clear fields after successful insert
                ClearAllFields();
            }
            catch (SqlException ex)
            {
                // Handle duplicate Brandname (UNIQUE constraint)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("This Brand Name already exists!",
                                    "Duplicate Entry",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database Error:\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message);
            }
        }

        private void supplier_panel_close_app_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
