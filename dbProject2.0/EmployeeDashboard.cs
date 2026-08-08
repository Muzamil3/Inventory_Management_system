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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace dbProject2._0
{
    public partial class EmployeeDashboard : Form
    {
        public EmployeeDashboard()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Saleproduct saleproduct = new Saleproduct();
            saleproduct.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PaymentGiven paymentGiven = new PaymentGiven();
            paymentGiven.Show();
            this.Hide();



        }

        private void button4_Click(object sender, EventArgs e)
        {
            Paymentreceived paymentreceived = new Paymentreceived();
            paymentreceived.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Customerledger customerledger = new Customerledger();
            customerledger.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Supplierledger supplierledger = new Supplierledger();
            supplierledger.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Salesreport salesreport = new Salesreport();
            salesreport.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
           Return @return = new Return();
            @return.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddProduct addproduct = new AddProduct();
            addproduct.Show();
            this.Hide();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Cashreport cashreport = new Cashreport();
            cashreport.Show();

            this.Hide();
        }
    }
}