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

using System.Data.SqlClient;

namespace dbProject2._0
{
    public partial class edit_sup_form : Form
    {
        public edit_sup_form()
        {
            InitializeComponent();
        }



public void LoadBrandNames()
    {
        sup_br_combo.Items.Clear();

        try
        {
            string cs = System.Configuration.ConfigurationManager
                        .ConnectionStrings["MyConnectionString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = "SELECT Brandname FROM Supplier ORDER BY Brandname";
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        sup_br_combo.Items.Add(dr["Brandname"].ToString());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error loading brands:\n" + ex.Message);
        }
    }


    private void back_btn_Click(object sender, EventArgs e)
        {
            // Get the admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                sup_opt_form supOpt = new sup_opt_form();
                admin.LoadFormInPanel(supOpt);
            }
        }

        private void sup_br_combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBrand = sup_br_combo.Text.Trim();

            // Validation
            if (string.IsNullOrWhiteSpace(selectedBrand))
                return;

            try
            {
                string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["MyConnectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = "SELECT * FROM Supplier WHERE Brandname = @Brandname";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Brandname", selectedBrand);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Fill text fields
                                sup_id_txt.Text = dr["SupId"].ToString();
                                sup_name_txt.Text = dr["Name"].ToString();
                                sup_phone_txt.Text = dr["Phone"].ToString();
                                sup_address_txt.Text = dr["Address"].ToString();
                                sup_email_txt.Text = dr["Email"].ToString();
                                sup_br_combo.Text = dr["Brandname"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No supplier found for this brand.",
                                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Clear fields if no record found
                                sup_id_txt.Clear();
                                sup_name_txt.Clear();
                                sup_phone_txt.Clear();
                                sup_address_txt.Clear();
                                sup_email_txt.Clear();
                                // sup_br_combo.Text remains as selected brand
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void save_edit_btn_Click(object sender, EventArgs e)
        {
            // 1. Read values from controls
            if (!int.TryParse(sup_id_txt.Text, out int supId))
            {
                MessageBox.Show("Invalid Supplier ID!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = sup_name_txt.Text.Trim();
            string phone = sup_phone_txt.Text.Trim();
            string address = sup_address_txt.Text.Trim();
            string email = sup_email_txt.Text.Trim();
            string brandname = sup_br_combo.Text.Trim();  // ComboBox with unique brands

            // 2. Validation
            if (string.IsNullOrWhiteSpace(brandname))
            {
                MessageBox.Show("Brand Name is required!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["MyConnectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"UPDATE Supplier
                             SET Name = @Name,
                                 Phone = @Phone,
                                 Address = @Address,
                                 Email = @Email,
                                 Brandname = @Brandname
                             WHERE SupId = @SupId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Brandname", brandname);
                        cmd.Parameters.AddWithValue("@SupId", supId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier updated successfully!",
                                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Optional: reload ComboBox with updated brand names
                            LoadBrandNames();
                        }
                        else
                        {
                            MessageBox.Show("No record was updated. Please check the Supplier ID.",
                                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle duplicate Brandname (UNIQUE constraint)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("This Brand Name already exists!",
                                    "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
