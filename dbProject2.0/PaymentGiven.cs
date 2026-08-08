using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class PaymentGiven : Form
    {
        public PaymentGiven()
        {
            InitializeComponent();
            this.Load += PaymentGiven_Load;
           // this.button2.Click += new System.EventHandler(this.button2_Click);

        }

        private void PaymentGiven_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeeDashboard emp = new EmployeeDashboard();
            emp.Show();
            this.Hide();
        }

        // 🔹 Load Supplier Names
        private void LoadSuppliers()
        {
            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Brandname FROM Supplier", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Brandname";
                comboBox1.ValueMember = "Brandname";
            }
        }

        // 🔹 Get Last Supplier Balance
        private decimal GetSupplierLastBalance(string brand, SqlConnection con, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(Balance),0) FROM SupplierAccount WHERE Brandname=@brand",
                con, tran);

            cmd.Parameters.AddWithValue("@brand", brand);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
                return;

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    decimal bal = GetSupplierLastBalance(comboBox1.Text, con, tran);
                    tran.Commit();
                    textBox3.Text = bal.ToString("0.00");
                }
                catch
                {
                    tran.Rollback();
                }
            }
        }



        
        private decimal GetLastCashBalance(SqlConnection con, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(Total_Cash),0) FROM Cashflow", con, tran);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select supplier");
                return;
            }

            if (!decimal.TryParse(textBox1.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter valid payment amount");
                return;
            }

            string brandname = comboBox1.Text;
            string remarks = textBox2.Text;
            DateTime payDate = dateTimePicker1.Value;

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 🔹 1️⃣ GET LAST SUPPLIER BALANCE
                    decimal prevBal = GetSupplierLastBalance(brandname, con, tran);
                    decimal newBal = prevBal - amount;

                    // 🔹 2️⃣ INSERT SUPPLIER LEDGER (DEBIT)
                    SqlCommand cmdSupplier = new SqlCommand(
                        @"INSERT INTO SupplierAccount
                  (Brandname, TxnDate, Debit, Credit, Balance, Remarks)
                  VALUES (@brand, @date, @debit, 0, @balance, @remarks)",
                        con, tran);

                    cmdSupplier.Parameters.AddWithValue("@brand", brandname);
                    cmdSupplier.Parameters.AddWithValue("@date", payDate);
                    cmdSupplier.Parameters.AddWithValue("@debit", amount);
                    cmdSupplier.Parameters.AddWithValue("@balance", newBal);
                    cmdSupplier.Parameters.AddWithValue("@remarks",
                        string.IsNullOrWhiteSpace(remarks) ? "Payment Given" : remarks);

                    cmdSupplier.ExecuteNonQuery();

                    // 🔹 3️⃣ CASHFLOW (CASH OUT)
                    decimal prevCash = GetLastCashBalance(con, tran);
                    decimal newCash = prevCash - amount;

                    if (newCash < 0)
                    {
                        throw new Exception("Not enough cash balance");
                    }

                    SqlCommand cmdCash = new SqlCommand(
                        @"INSERT INTO Cashflow
                  (TxnDate, CashIn, CashOut, Total_Cash, Remarks)
                  VALUES (@date, 0, @out, @total, 'Supplier Payment')",
                        con, tran);

                    cmdCash.Parameters.AddWithValue("@date", payDate);
                    cmdCash.Parameters.AddWithValue("@out", amount);
                    cmdCash.Parameters.AddWithValue("@total", newCash);

                    cmdCash.ExecuteNonQuery();

                    // 🔹 4️⃣ COMMIT TRANSACTION
                    tran.Commit();

                    MessageBox.Show("Payment given to supplier successfully");

                    // 🔹 UI RESET
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Text = newBal.ToString("0.00");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

    }
}
