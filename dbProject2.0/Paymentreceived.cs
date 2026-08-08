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
    public partial class Paymentreceived : Form
    {
        public Paymentreceived()
        {
            InitializeComponent();
            this.Load += Paymentreceived_Load;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeeDashboard employeeDashboard = new EmployeeDashboard();
            employeeDashboard.Show();
            this.Hide();

        }
        private void Paymentreceived_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Shopname FROM Customer", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Shopname";
                comboBox1.ValueMember = "Shopname";
            }
        }
        private decimal GetCustomerLastBalance(string shopname, SqlConnection con, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(Balance),0) FROM CustomerAccount WHERE Shopname=@shop",
                con, tran);

            cmd.Parameters.AddWithValue("@shop", shopname);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
                return;

            string shopname = comboBox1.Text;

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    decimal lastBalance = GetCustomerLastBalance(shopname, con, tran);
                    tran.Commit();

                    textBox3.Text = lastBalance.ToString("0.00"); // Remaining balance
                }
                catch
                {
                    tran.Rollback();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e) // UPDATE / RECEIVE PAYMENT
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select customer");
                return;
            }

            if (!decimal.TryParse(textBox1.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter valid amount");
                return;
            }

            string shopname = comboBox1.Text;
            string description = textBox2.Text;
            DateTime payDate = dateTimePicker1.Value;
            int userId = 1; // logged in user

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 1️⃣ Insert PaymentReceive
                    SqlCommand cmdPay = new SqlCommand(
                        @"INSERT INTO PaymentRecive (Shopname, Amount, Description, Date)
                  VALUES (@shop, @amt, @desc, @date)", con, tran);

                    cmdPay.Parameters.AddWithValue("@shop", shopname);
                    cmdPay.Parameters.AddWithValue("@amt", amount);
                    cmdPay.Parameters.AddWithValue("@desc", description);
                    cmdPay.Parameters.AddWithValue("@date", payDate);
                    cmdPay.ExecuteNonQuery();

                    // 2️⃣ CUSTOMER LEDGER UPDATE
                    decimal prevCustBal = GetCustomerLastBalance(shopname, con, tran);
                    decimal newCustBal = prevCustBal - amount; // CREDIT

                    SqlCommand cmdLedger = new SqlCommand(
                        @"INSERT INTO CustomerAccount
                  (Shopname, TxnDate, Debit, Credit, Balance, Remarks)
                  VALUES (@shop, @date, 0, @credit, @balance, 'Payment Received')",
                        con, tran);

                    cmdLedger.Parameters.AddWithValue("@shop", shopname);
                    cmdLedger.Parameters.AddWithValue("@date", payDate);
                    cmdLedger.Parameters.AddWithValue("@credit", amount);
                    cmdLedger.Parameters.AddWithValue("@balance", newCustBal);
                    cmdLedger.ExecuteNonQuery();

                    // 3️⃣ CASHFLOW UPDATE (CASH IN)
                    decimal prevCash = GetLastCashBalance(con, tran);
                    decimal newCash = prevCash + amount;
                    SqlCommand cmdCash = new SqlCommand(
                        @"INSERT INTO Cashflow
      (TxnDate, CashIn, CashOut, Total_Cash, Remarks)
      VALUES (@date, @in, 0, @total, 'Customer Payment')",
                        con, tran);

                    cmdCash.Parameters.AddWithValue("@date", payDate);
                    cmdCash.Parameters.AddWithValue("@in", amount);
                    cmdCash.Parameters.AddWithValue("@total", newCash);
                    cmdCash.ExecuteNonQuery();


                    tran.Commit();

                    MessageBox.Show("Payment received & cash updated successfully");

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Text = newCustBal.ToString("0.00");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private decimal GetLastCashBalance(SqlConnection con, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(Total_Cash),0) FROM Cashflow", con, tran);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

    }
    

    }

