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
    public partial class edit_emp_form : Form
    {
        public edit_emp_form()
        {
            InitializeComponent();
        }
        public void LoadEmployeeIDs()
        {
            try
            {
                string cs =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string comboQuery = "SELECT EmployeeID FROM Employee ORDER BY EmployeeID";
                    SqlCommand cmd = new SqlCommand(comboQuery, con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    emp_id_combo.Items.Clear();
                    while (dr.Read())
                    {
                        emp_id_combo.Items.Add(dr["EmployeeID"].ToString());
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Employee IDs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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



        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void back_btn_Click_1(object sender, EventArgs e)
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

        private void emp_status_combo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void save_edit_btn_Click(object sender, EventArgs e)
        {
            // 1. Read values from fields
            if (!int.TryParse(emp_id_combo.Text, out int empId))
            {
                MessageBox.Show("Invalid Employee ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = emp_name_txt.Text.Trim();
            string fatherName = emp_fn_txt.Text.Trim();
            string cnic = emp_cnic_txt.Text.Trim();
            string phone = emp_phone_txt.Text.Trim();
            string email = emp_email_txt.Text.Trim();
            string address = emp_address_txt.Text.Trim();
            decimal salary;

            if (!decimal.TryParse(emp_salary_txt.Text.Trim(), out salary))
            {
                MessageBox.Show("Invalid salary value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime joinDate = emp_join_date.Value.Date;

            // Status from combo box
            string status = emp_status_combo.Text.Trim();

            // Determine LeavingDate based on status
            DateTime? leavingDate = null;
            if (status == "Left")
            {
                leavingDate = DateTime.Now.Date;
            }

            // 2. Validate required fields
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please fill all required fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string cs =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Update Employee table
                    string updateQuery = @"UPDATE Employee
                                   SET Name=@Name,
                                       FatherName=@FatherName,
                                       CNIC=@CNIC,
                                       Phone=@Phone,
                                       Email=@Email,
                                       Address=@Address,
                                       JoinDate=@JoinDate,
                                       LeavingDate=@LeavingDate,
                                       Salary=@Salary,
                                       Status=@Status
                                   WHERE EmployeeID=@EmployeeID";

                    SqlCommand cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@EmployeeID", empId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@FatherName", string.IsNullOrWhiteSpace(fatherName) ? (object)DBNull.Value : fatherName);
                    cmd.Parameters.AddWithValue("@CNIC", string.IsNullOrWhiteSpace(cnic) ? (object)DBNull.Value : cnic);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address);
                    cmd.Parameters.AddWithValue("@JoinDate", joinDate);
                    cmd.Parameters.AddWithValue("@LeavingDate", leavingDate.HasValue ? (object)leavingDate.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Salary", salary);
                    cmd.Parameters.AddWithValue("@Status", status);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show($"Employee updated successfully!\n\nEmployee ID: {empId}\nEmployee Name: {name}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Update emp_id_combo items
                        emp_id_combo.Items.Clear();
                        string comboQuery = "SELECT EmployeeID FROM Employee ORDER BY EmployeeID";
                        SqlCommand comboCmd = new SqlCommand(comboQuery, con);
                        SqlDataReader dr = comboCmd.ExecuteReader();
                        while (dr.Read())
                        {
                            emp_id_combo.Items.Add(dr["EmployeeID"].ToString());
                        }
                        dr.Close();
                    }
                    else
                    {
                        MessageBox.Show("No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void emp_id_combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(emp_id_combo.Text, out int empId))
            {
                return; // Invalid ID
            }

            try
            {
                string cs =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Join Employee and USER table to fetch all info
                    string query = @"
                SELECT e.*, u.Username, u.Password
                FROM Employee e
                INNER JOIN [USER] u ON e.EmployeeID = u.Id
                WHERE e.EmployeeID = @EmployeeID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EmployeeID", empId);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        emp_name_txt.Text = dr["Name"].ToString();
                        emp_fn_txt.Text = dr["FatherName"].ToString();
                        emp_cnic_txt.Text = dr["CNIC"].ToString();
                        emp_phone_txt.Text = dr["Phone"].ToString();
                        emp_email_txt.Text = dr["Email"].ToString();
                        emp_address_txt.Text = dr["Address"].ToString();
                        emp_salary_txt.Text = dr["Salary"].ToString();

                        // USER table
                        emp_un_txt.Text = dr["Username"].ToString();
                        emp_pass_txt.Text = dr["Password"].ToString();

                        // Join date
                        if (dr["JoinDate"] != DBNull.Value)
                        {
                            emp_join_date.CustomFormat = "dd/MM/yyyy";
                            emp_join_date.Value = Convert.ToDateTime(dr["JoinDate"]);
                        }
                        else
                        {
                            emp_join_date.CustomFormat = " ";
                        }

                        // Status
                        string status = dr["Status"] != DBNull.Value ? dr["Status"].ToString() : "Active";
                        emp_status_combo.Text = status;
                    }
                    else
                    {
                        MessageBox.Show("Employee not found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void PopulateStatusCombo()
        {
            emp_status_combo.Items.Clear();
            emp_status_combo.Items.Add("Active");
            emp_status_combo.Items.Add("Left");
            emp_status_combo.SelectedIndex = 0; // default
        }

        private void supplier_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        //private void edit_emp_form_Load(object sender, EventArgs e)
        //{
        //    // Clear any existing items
        //    emp_status_combo.Items.Clear();

        //    // Add the two options
        //    emp_status_combo.Items.Add("Active");
        //    emp_status_combo.Items.Add("Left");

        //    // Optional: set default value
        //    emp_status_combo.SelectedIndex = 0; // selects "Active"
        //}

    }
}
