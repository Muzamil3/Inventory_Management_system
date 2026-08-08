using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void supplier_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Supplierledger supplierledger = new Supplierledger();
            supplierledger.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Customerledger customerledger = new Customerledger();
            customerledger.Show();
        }

        private void save_Customer_btn_Click(object sender, EventArgs e)
        {
            Cashreport cashreport = new Cashreport();
            cashreport.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Salesreport salesreport = new Salesreport();
            salesreport.Show();
        }
    }
}
