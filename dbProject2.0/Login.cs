
using dbProject2._0;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            // Only two fixed roles, no need to query DB
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Employee");
            cmbRole.SelectedIndex = 0; // default
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;")
                {

                })
                {
                    con.Open();

                    string query = "SELECT Id, Username, Role FROM [USER] WHERE Username=@username AND Password=@password AND Role=@role";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@role", role);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();

                                // Save session
                                Session.UserId = reader.GetInt32(0);
                                Session.Username = reader.GetString(1);
                                Session.Role = reader.GetString(2);

                                MessageBox.Show("Login successful! Role: " + Session.Role);

                                // Redirect based on role
                                if (Session.IsAdmin())
                                {
                                    admin_form adminForm = new admin_form();
                                    dashboard_form dash = new dashboard_form();
                                    adminForm.LoadFormInPanel(dash);
                                    dash.RefreshDashboard();
                                    adminForm.Show();
                                }
                                else if (Session.IsEmployee())
                                {
                                    EmployeeDashboard empForm = new EmployeeDashboard();
                                    empForm.Show();
                                }

                                this.Hide(); // Hide login form
                            }
                            else
                            {
                                MessageBox.Show("Invalid username, password, or role!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
