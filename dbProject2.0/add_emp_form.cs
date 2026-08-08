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
    public partial class add_emp_form : Form
    {
        public add_emp_form()
        {
            InitializeComponent();
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            // Get the admin_form instance that owns the load_panel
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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void sup_address_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void save_employee_btn_Click(object sender, EventArgs e)
        {
            // 1. Read values from controls
            string username = emp_un_txt.Text.Trim();
            string password = emp_pass_txt.Text.Trim();
            string role = "Employee"; // default role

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

            DateTime joinDate = emp_join_date.Value.Date; // only date
            DateTime? leavingDate = null; // new employee

            // 2. Validate required fields
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phone) ||
                joinDate == null)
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

                    // 3. Insert into USER table first
                    string insertUserQuery = "INSERT INTO [USER] (Username, Password, Role) VALUES (@Username, @Password, @Role); SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdUser = new SqlCommand(insertUserQuery, con);
                    cmdUser.Parameters.AddWithValue("@Username", username);
                    cmdUser.Parameters.AddWithValue("@Password", password);
                    cmdUser.Parameters.AddWithValue("@Role", role);

                    // Execute and get new User Id
                    int userId = Convert.ToInt32(cmdUser.ExecuteScalar());

                    // 4. Insert into Employee table with same EmployeeID
                    string insertEmpQuery = @"INSERT INTO Employee
                                      (EmployeeID, Name, FatherName, CNIC, Phone, Email, Address, JoinDate, LeavingDate, Salary, Status)
                                      VALUES
                                      (@EmployeeID, @Name, @FatherName, @CNIC, @Phone, @Email, @Address, @JoinDate, @LeavingDate, @Salary, @Status)";

                    SqlCommand cmdEmp = new SqlCommand(insertEmpQuery, con);
                    cmdEmp.Parameters.AddWithValue("@EmployeeID", userId);
                    cmdEmp.Parameters.AddWithValue("@Name", name);
                    cmdEmp.Parameters.AddWithValue("@FatherName", string.IsNullOrWhiteSpace(fatherName) ? (object)DBNull.Value : fatherName);
                    cmdEmp.Parameters.AddWithValue("@CNIC", string.IsNullOrWhiteSpace(cnic) ? (object)DBNull.Value : cnic);
                    cmdEmp.Parameters.AddWithValue("@Phone", phone);
                    cmdEmp.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    cmdEmp.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address);
                    cmdEmp.Parameters.AddWithValue("@JoinDate", joinDate);
                    cmdEmp.Parameters.AddWithValue("@LeavingDate", DBNull.Value); // new employee
                    cmdEmp.Parameters.AddWithValue("@Salary", salary);
                    cmdEmp.Parameters.AddWithValue("@Status", "Active");

                    int rows = cmdEmp.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show($"Employee added successfully!\n\nEmployee ID: {userId}\nEmployee Name: {name}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Optional: clear fields after adding
                        emp_un_txt.Clear();
                        emp_pass_txt.Clear();
                        emp_name_txt.Clear();
                        emp_fn_txt.Clear();
                        emp_cnic_txt.Clear();
                        emp_phone_txt.Clear();
                        emp_email_txt.Clear();
                        emp_address_txt.Clear();
                        emp_salary_txt.Clear();
                        emp_join_date.CustomFormat = " "; // make date picker empty again
                    }
                    else
                    {
                        MessageBox.Show("Error adding employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique constraint violation
                {
                    MessageBox.Show("Username already exists. Please choose another.", "Duplicate User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
