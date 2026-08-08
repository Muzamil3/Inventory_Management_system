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
    public partial class dashboard_form : Form
    {
        public dashboard_form()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                ViewProducts viewForm = new ViewProducts();
                viewForm.Show();
                // Load find_emp_form inside load_panel
                //admin.LoadFormInPanel(viewForm);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public void RefreshDashboard()
        {
            string cs =@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                sup_lable.Text = new SqlCommand(
                    "SELECT COUNT(*) FROM Supplier", con)
                    .ExecuteScalar().ToString();

                prod_label.Text = new SqlCommand(
                    "SELECT ISNULL(SUM(Quantity),0) FROM Product", con)
                    .ExecuteScalar().ToString();
                StockAmt.Text = new SqlCommand(
     "SELECT ISNULL(SUM(Quantity * CostPrice),0) FROM Product", con)
     .ExecuteScalar().ToString();

                // SUM TotalAmount of last 30 days
                inc_label.Text = new SqlCommand(
                    "SELECT ISNULL(SUM(TotalAmount),0) FROM Sale WHERE SaleDate >= DATEADD(DAY, -30, GETDATE())", con)
                    .ExecuteScalar().ToString();

                emp_label.Text = new SqlCommand(
                    "SELECT COUNT(*) FROM Employee WHERE Status='Active'", con)
                    .ExecuteScalar().ToString();

                cust_label.Text = new SqlCommand(
                    "SELECT COUNT(*) FROM Customer", con)
                    .ExecuteScalar().ToString();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Get admin_form which owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                find_emp_form findForm = new find_emp_form();

                // Load find_emp_form inside load_panel
                admin.LoadFormInPanel(findForm);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Get admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                find_sup_form findForm = new find_sup_form();

                // Load find_sup_form into load_panel
                admin.LoadFormInPanel(findForm);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
           Salesreport salesreport= new Salesreport();
            salesreport.Show();
            

        }

        
    }
}
