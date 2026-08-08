using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;        // To read connection string from App.config
using System.Data.SqlClient;       // For SQL Server connection

namespace dbProject2._0
{
    public partial class Form1 : Form
    {
        // SQL Connection string from App.config
        string cs = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        SqlConnection con;

        public Form1()
        {
            InitializeComponent();

            // Initialize SQL connection
            con = new SqlConnection(cs);

            try
            {
                con.Open();    // Test the connection
              //  MessageBox.Show("Database Connected Successfully!"); // Optional
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }

        private void Admin_btn_Click(object sender, EventArgs e)
        {
            this.Hide();

            admin_form adminForm = new admin_form();
            adminForm.Show();

            dashboard_form dash = new dashboard_form();

            adminForm.LoadFormInPanel(dash);

            // 🔥 CALL AFTER LOADING INTO PANEL
            dash.RefreshDashboard();
        }


    }
}
