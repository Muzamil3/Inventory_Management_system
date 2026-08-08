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
    public partial class find_sup_form : Form
    {
        public find_sup_form()
        {
            InitializeComponent();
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

        private void supplier_panel_close_app_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void view_btn_Click(object sender, EventArgs e)
        {
            // Clear previous items
            supview_list.Items.Clear();

            // Ensure ListView has columns (only once, or check before adding)
            if (supview_list.Columns.Count == 0)
            {
                supview_list.Columns.Add("SupId", 60);
                supview_list.Columns.Add("Name", 150);
                supview_list.Columns.Add("Phone", 100);
                supview_list.Columns.Add("Address", 200);
                supview_list.Columns.Add("Email", 150);
                supview_list.Columns.Add("Brandname", 120);
                supview_list.View = View.Details;
                supview_list.FullRowSelect = true;
            }

            string cs = System.Configuration.ConfigurationManager
                        .ConnectionStrings["MyConnectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Base query
                    string query = "SELECT SupId, Name, Phone, Address, Email, Brandname FROM Supplier";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    // Filter if brand name is entered
                    if (!string.IsNullOrWhiteSpace(sup_br_combo.Text))
                    {
                        query += " WHERE Brandname = @Brandname";
                        cmd.Parameters.AddWithValue("@Brandname", sup_br_combo.Text.Trim());
                    }

                    cmd.CommandText = query;

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        ListViewItem item = new ListViewItem(dr["SupId"].ToString());
                        item.SubItems.Add(dr["Name"].ToString());
                        item.SubItems.Add(dr["Phone"].ToString());
                        item.SubItems.Add(dr["Address"].ToString());
                        item.SubItems.Add(dr["Email"].ToString());
                        item.SubItems.Add(dr["Brandname"].ToString());

                        supview_list.Items.Add(item);
                    }

                    dr.Close();

                    if (supview_list.Items.Count == 0)
                    {
                        MessageBox.Show("No supplier records found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            // Clear all items from the list view
            supview_list.Items.Clear();

            // Reset the ComboBox selection
            sup_br_combo.SelectedIndex = -1;
            sup_br_combo.Text = ""; // optional, ensures textbox part is cleared

            // Optional: show a message or just silently clear
            // MessageBox.Show("Cleared!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void LoadBrandNames()
        {
            sup_br_combo.Items.Clear();

            string cs = System.Configuration.ConfigurationManager
                        .ConnectionStrings["MyConnectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string query = "SELECT Brandname FROM Supplier ORDER BY Brandname";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        sup_br_combo.Items.Add(dr["Brandname"].ToString());
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
