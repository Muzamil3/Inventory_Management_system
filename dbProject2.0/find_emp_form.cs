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
    public partial class find_emp_form : Form
    {
        public find_emp_form()
        {
            InitializeComponent();
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            // Get the admin_form instance that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                // Create the emp_opt_form instance
                emp_opt_form empOpt = new emp_opt_form();

                // Load it into the panel
                admin.LoadFormInPanel(empOpt);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void find_emp_form_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'watchInventoryDataSet.Employee' table. You can move, or remove it, as needed.
      //      this.employeeTableAdapter.Fill(this.watchInventoryDataSet.Employee);

        }

        private void save_edit_btn_Click(object sender, EventArgs e)
        {

        }


        private void SetupListView()
        {
            // Clear existing items and columns
            emp_list.Clear();

            // Important properties
            emp_list.View = View.Details;
            emp_list.FullRowSelect = true;
            emp_list.GridLines = true;

            // Add columns
            emp_list.Columns.Add("ID", 60);
            emp_list.Columns.Add("Name", 120);
            emp_list.Columns.Add("Status", 80);
            emp_list.Columns.Add("Salary", 80);
            emp_list.Columns.Add("Father Name", 120);
            emp_list.Columns.Add("CNIC", 100);
            emp_list.Columns.Add("Phone", 100);
            emp_list.Columns.Add("Email", 150);
            emp_list.Columns.Add("Address", 100);
            emp_list.Columns.Add("Join Date", 100);
            emp_list.Columns.Add("Leave Date", 100);
        }



        //private void view_btn_Click(object sender, EventArgs e)
        //{
        //    emp_list.Items.Clear();
        //    SetupListView(); // ensure columns exist

        //    string cs = System.Configuration.ConfigurationManager
        //                .ConnectionStrings["MyConnectionString"].ConnectionString;

        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();

        //            string query = @"SELECT EmployeeID, Name, Status, Salary, FatherName, CNIC, Phone, Email, Address, JoinDate, LeavingDate
        //                     FROM Employee
        //                     WHERE 1=1";

        //            SqlCommand cmd = new SqlCommand();
        //            cmd.Connection = con;

        //            if (!string.IsNullOrWhiteSpace(byid_txt.Text))
        //            {
        //                query += " AND EmployeeID = @EmployeeID";
        //                cmd.Parameters.AddWithValue("@EmployeeID", int.Parse(byid_txt.Text));
        //            }

        //            if (bystatus_combo.SelectedIndex != -1)
        //            {
        //                query += " AND Status = @Status";
        //                cmd.Parameters.AddWithValue("@Status", bystatus_combo.Text);
        //            }

        //            if (!string.IsNullOrWhiteSpace(bysalary_txt.Text))
        //            {
        //                query += " AND Salary = @Salary";
        //                cmd.Parameters.AddWithValue("@Salary", decimal.Parse(bysalary_txt.Text));
        //            }

        //            cmd.CommandText = query;

        //            SqlDataReader dr = cmd.ExecuteReader();

        //            while (dr.Read())
        //            {
        //                ListViewItem item = new ListViewItem(dr["EmployeeID"].ToString());
        //                item.SubItems.Add(dr["Name"].ToString());
        //                item.SubItems.Add(dr["Status"].ToString());
        //                item.SubItems.Add(dr["Salary"].ToString());
        //                item.SubItems.Add(dr["FatherName"].ToString());
        //                item.SubItems.Add(dr["CNIC"].ToString());
        //                item.SubItems.Add(dr["Phone"].ToString());
        //                item.SubItems.Add(dr["Email"].ToString());
        //                item.SubItems.Add(dr["Address"].ToString());

        //                // Join Date
        //                item.SubItems.Add(
        //                    dr["JoinDate"] != DBNull.Value
        //                    ? Convert.ToDateTime(dr["JoinDate"]).ToString("dd/MM/yyyy")
        //                    : ""
        //                );

        //                // Leaving Date
        //                item.SubItems.Add(
        //                    dr["LeavingDate"] != DBNull.Value
        //                    ? Convert.ToDateTime(dr["LeavingDate"]).ToString("dd/MM/yyyy")
        //                    : ""
        //                );

        //                emp_list.Items.Add(item);
        //            }

        //            dr.Close();

        //            if (emp_list.Items.Count == 0)
        //                MessageBox.Show("No records found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void view_btn_Click(object sender, EventArgs e)
        {
            emp_list.Items.Clear();
            SetupListView(); // ensure columns exist

            string cs = System.Configuration.ConfigurationManager
                        .ConnectionStrings["MyConnectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Base query
                    string query = @"SELECT EmployeeID, Name, Status, Salary, FatherName, CNIC, Phone, Email, Address, JoinDate, LeavingDate
                             FROM Employee
                             WHERE 1=1";

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    // Filter by EmployeeID
                    if (!string.IsNullOrWhiteSpace(byid_txt.Text))
                    {
                        query += " AND EmployeeID = @EmployeeID";
                        cmd.Parameters.AddWithValue("@EmployeeID", int.Parse(byid_txt.Text));
                    }

                    // Filter by Status
                    if (bystatus_combo.SelectedIndex != -1)
                    {
                        query += " AND Status = @Status";
                        cmd.Parameters.AddWithValue("@Status", bystatus_combo.Text);
                    }

                    // Filter by Salary
                    if (!string.IsNullOrWhiteSpace(bysalary_txt.Text))
                    {
                        query += " AND Salary = @Salary";
                        cmd.Parameters.AddWithValue("@Salary", decimal.Parse(bysalary_txt.Text));
                    }

                    // Filter by Join Date if join_check is checked
                    if (join_check.Checked && byjoin_date.CustomFormat != " ")
                    {
                        query += " AND JoinDate = @JoinDate";
                        cmd.Parameters.AddWithValue("@JoinDate", byjoin_date.Value.Date);
                    }

                    // Filter by Leaving Date if leave_check is checked
                    if (leave_check.Checked && byleave_date.CustomFormat != " ")
                    {
                        query += " AND LeavingDate = @LeavingDate";
                        cmd.Parameters.AddWithValue("@LeavingDate", byleave_date.Value.Date);
                    }

                    cmd.CommandText = query;

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        ListViewItem item = new ListViewItem(dr["EmployeeID"].ToString());
                        item.SubItems.Add(dr["Name"].ToString());
                        item.SubItems.Add(dr["Status"].ToString());
                        item.SubItems.Add(dr["Salary"].ToString());
                        item.SubItems.Add(dr["FatherName"].ToString());
                        item.SubItems.Add(dr["CNIC"].ToString());
                        item.SubItems.Add(dr["Phone"].ToString());
                        item.SubItems.Add(dr["Email"].ToString());
                        item.SubItems.Add(dr["Address"].ToString());

                        // Join Date
                        item.SubItems.Add(
                            dr["JoinDate"] != DBNull.Value
                                ? Convert.ToDateTime(dr["JoinDate"]).ToString("dd/MM/yyyy")
                                : ""
                        );

                        // Leaving Date
                        item.SubItems.Add(
                            dr["LeavingDate"] != DBNull.Value
                                ? Convert.ToDateTime(dr["LeavingDate"]).ToString("dd/MM/yyyy")
                                : ""
                        );

                        emp_list.Items.Add(item);
                    }

                    dr.Close();

                    // If nothing entered and no filters, show all data (already handled by base query)
                    if (emp_list.Items.Count == 0)
                        MessageBox.Show("No records found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void clear_btn_Click(object sender, EventArgs e)
        {
            // Clear all input fields
            byid_txt.Clear();
            bystatus_combo.SelectedIndex = -1;
            bysalary_txt.Clear();

            // Clear the ListView
            emp_list.Items.Clear();
        }
        private void YourForm_Load(object sender, EventArgs e)
        {
            // Populate your ComboBox
            bystatus_combo.Items.Clear();
            bystatus_combo.Items.Add("Active");
            bystatus_combo.Items.Add("Left");
            bystatus_combo.SelectedIndex = -1; // no default selection
        }

        private void back_btn_Click_1(object sender, EventArgs e)
        {
            // Get the admin_form that owns the load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                // Create instance of emp_opt_form
                emp_opt_form empOpt = new emp_opt_form();

                // Load it into the panel
                admin.LoadFormInPanel(empOpt);
            }
        }

    }
}
