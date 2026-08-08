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
using System.Drawing.Printing;

namespace dbProject2._0
{
    public partial class Saleproduct : Form
    {
        // List to store sale items in memory
        DataTable saleTable = new DataTable();
        decimal grandTotal = 0;

        PrintDocument printDocument1 = new PrintDocument();
        PrintPreviewDialog previewDialog = new PrintPreviewDialog();
        public Saleproduct()
        {
            InitializeComponent();
            LoadProduct();
            this.Load += new System.EventHandler(this.Saleproduct_Load);
            printDocument1.PrintPage += PrintDocument1_PrintPage;


        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EmployeeDashboard employeeDashboard = new EmployeeDashboard();
            employeeDashboard.Show();
            this.Hide();
        }

        private void LoadProduct()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Server=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ProductId ,Name  FROM Product ", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "Name";
                    comboBox2.ValueMember = "ProductId";
                    comboBox2.SelectedIndex = -1;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadCustomer()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Server=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT  CustomerID, Shopname FROM Customer", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    comboBox3.DataSource = dt;
                    comboBox3.DisplayMember = "Shopname";
                    comboBox3.ValueMember = "CustomerID";
                    comboBox3.SelectedIndex = -1;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;
            if (comboBox1.Text == "Regular")
            {
                comboBox3.Enabled = true;
                LoadCustomer();

                if (comboBox3.Items.Count > 0)
                    comboBox3.SelectedIndex = 0;
            }

            else // Walk-in
            {
                comboBox3.DataSource = null;
                comboBox3.Enabled = false;
            }
        }

        private void Saleproduct_Load(object sender, EventArgs e)
        {
            // ---------- Customer Type ----------
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Walk-in");
            comboBox1.Items.Add("Regular");

            comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;

            // ---------- Sale DataTable ----------
            saleTable = new DataTable();
            saleTable.Columns.Add("ProductID", typeof(int));
            saleTable.Columns.Add("Product", typeof(string));
            saleTable.Columns.Add("Price", typeof(decimal));
            saleTable.Columns.Add("Quantity", typeof(int));
            saleTable.Columns.Add("Total", typeof(decimal));
            saleTable.Columns.Add("Balance", typeof(decimal));

            dataGridView1.DataSource = saleTable;

            // ---------- DataGridView Settings ----------
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // IMPORTANT: ReadOnly OFF (we control column-wise)
            dataGridView1.ReadOnly = false;

            // Make all columns ReadOnly
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.ReadOnly = true;

            // Allow edit ONLY Quantity
            dataGridView1.Columns["Quantity"].ReadOnly = false;
            dataGridView1.Columns["Quantity"].DefaultCellStyle.BackColor = Color.LightYellow;

            // ---------- Events ----------
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;
            dataGridView1.KeyDown += dataGridView1_KeyDown;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;

            // ---------- Default ----------
            comboBox1.SelectedIndex = 0;
            // Walk-in default
            if (comboBox2.Items.Count > 0)
            {
                comboBox2.SelectedIndex = 0;
            }
        }



        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView1.CurrentCell.OwningColumn.Name == "Quantity")
            {
                TextBox tb = e.Control as TextBox;
                tb.KeyPress -= Qty_KeyPress;
                tb.KeyPress += Qty_KeyPress;
            }
        }
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // 🔐 Safety checks
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            if (dataGridView1.Rows[e.RowIndex].DataBoundItem == null)
                return;

            if (dataGridView1.Columns[e.ColumnIndex].Name != "Quantity")
                return;

            DataRowView drv = dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null)
                return;

            DataRow row = drv.Row;

            int productId = Convert.ToInt32(row["ProductID"]);
            decimal price = Convert.ToDecimal(row["Price"]);

            int qty;
            if (!int.TryParse(row["Quantity"].ToString(), out qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero");
                row["Quantity"] = 1;
                qty = 1;
            }

            int stockQty = GetProductStockById(productId);

            if (qty > stockQty)
            {
                MessageBox.Show($"Available stock: {stockQty}");
                row["Quantity"] = stockQty;
                qty = stockQty;
            }

            row["Total"] = qty * price;

            RecalculateGrandTotal();
        }

        private void RecalculateGrandTotal()
        {
            grandTotal = 0;

            foreach (DataRow r in saleTable.Rows)
                grandTotal += Convert.ToDecimal(r["Total"]);

            foreach (DataRow r in saleTable.Rows)
                r["Balance"] = grandTotal;

            textBox1.Text = grandTotal.ToString("0.00");
            textBox2.Text = grandTotal.ToString("0.00");
        }

        private void Qty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null) return;

            try
            {
                using (SqlConnection con = new SqlConnection(@"Server=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT SalePrice FROM Product WHERE ProductId=@pid", con);
                    cmd.Parameters.AddWithValue("@pid", comboBox2.SelectedValue);
                    object price = cmd.ExecuteScalar();
                    if (price != null)
                    {
                        textBox3.Text = price.ToString();
                        textBox3.ReadOnly = false;
                        CalculateTotal();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }
        private void CalculateTotal()
        {
            if (decimal.TryParse(textBox3.Text, out decimal price))
            {
                decimal qty = numericUpDown1.Value;
                decimal total = price * qty;
                textBox1.Text = total.ToString("0.00");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1) { MessageBox.Show("Select product"); return; }
            if (numericUpDown1.Value == 0) { MessageBox.Show("Quantity must be > 0"); return; }

            int productId = Convert.ToInt32(comboBox2.SelectedValue);
            string productName = comboBox2.Text;
            decimal price = Convert.ToDecimal(textBox3.Text);
            int qty = Convert.ToInt32(numericUpDown1.Value);

            int stockQty = GetProductStockById(productId);

            // Existing qty in grid
            int existingQtyInGrid = 0;
            foreach (DataRow row in saleTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    existingQtyInGrid = Convert.ToInt32(row["Quantity"]);
                    break;
                }
            }

            if (qty + existingQtyInGrid > stockQty)
            {
                MessageBox.Show($"Not enough stock! Available: {stockQty}");
                return;
            }

            bool merged = false;
            for (int i = 0; i < saleTable.Rows.Count; i++)
            {
                if (Convert.ToInt32(saleTable.Rows[i]["ProductID"]) == productId)
                {
                    saleTable.Rows[i]["Quantity"] = existingQtyInGrid + qty;
                    decimal total = price * (existingQtyInGrid + qty);
                    saleTable.Rows[i]["Total"] = total;
                    merged = true;
                    break;
                }
            }

            if (!merged)
            {
                decimal total = price * qty;
                grandTotal += total;
                saleTable.Rows.Add(productId, productName, price, qty, total, grandTotal);
            }
            else
            {
                // recalc balance column
                grandTotal = 0;
                foreach (DataRow row in saleTable.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["Total"]);
                }
                foreach (DataRow row in saleTable.Rows)
                {
                    row["Balance"] = grandTotal;
                }
            }

            textBox1.Text = grandTotal.ToString("0.00");
            textBox2.Text = grandTotal.ToString("0.00");
            numericUpDown1.Value = 1;
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (saleTable.Rows.Count == 0)
            {
                MessageBox.Show("Add items before completing sale!");
                return;
            }

            bool isRegular = comboBox1.Text == "Regular";
            string shopname;

            if (isRegular)
            {
                if (comboBox3.SelectedIndex == -1)
                {
                    MessageBox.Show("Select a customer!");
                    return;
                }
                shopname = comboBox3.Text;
            }
            else
            {
                shopname = "Walk-in";
            }

            int userId = 1; // logged in user
            DateTime saleDate = dateTimePicker1.Value;

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // ================== SALE ==================
                    SqlCommand cmdSale = new SqlCommand(
                        @"INSERT INTO Sale (Shopname, UserID, SaleDate, TotalAmount)
                  OUTPUT INSERTED.SaleID
                  VALUES (@shop, @user, @date, @total)", con, tran);

                    cmdSale.Parameters.AddWithValue("@shop", shopname);
                    cmdSale.Parameters.AddWithValue("@user", userId);
                    cmdSale.Parameters.AddWithValue("@date", saleDate);
                    cmdSale.Parameters.AddWithValue("@total", grandTotal);

                    int saleId = Convert.ToInt32(cmdSale.ExecuteScalar());

                    // ================== SALE ITEMS + STOCK ==================
                    foreach (DataRow row in saleTable.Rows)
                    {
                        int productId = Convert.ToInt32(row["ProductID"]);
                        int qty = Convert.ToInt32(row["Quantity"]);
                        decimal price = Convert.ToDecimal(row["Price"]);

                        SqlCommand cmdItem = new SqlCommand(
                            @"INSERT INTO SaleItem (SaleID, ProductID, Quantity, SalePrice)
                      VALUES (@sid, @pid, @qty, @price)", con, tran);

                        cmdItem.Parameters.AddWithValue("@sid", saleId);
                        cmdItem.Parameters.AddWithValue("@pid", productId);
                        cmdItem.Parameters.AddWithValue("@qty", qty);
                        cmdItem.Parameters.AddWithValue("@price", price);
                        cmdItem.ExecuteNonQuery();

                        SqlCommand cmdStock = new SqlCommand(
                            "UPDATE Product SET Quantity = Quantity - @qty WHERE ProductId = @pid",
                            con, tran);

                        cmdStock.Parameters.AddWithValue("@qty", qty);
                        cmdStock.Parameters.AddWithValue("@pid", productId);
                        cmdStock.ExecuteNonQuery();
                    }

                    // ================== CUSTOMER LEDGER (ONLY REGULAR) ==================
                    if (isRegular)
                    {
                        decimal previousBalance = GetCustomerLastBalance(shopname, con, tran);
                        decimal newBalance = previousBalance + grandTotal; // Debit

                        SqlCommand cmdLedger = new SqlCommand(
                            @"INSERT INTO CustomerAccount
                      (Shopname, SaleID, TxnDate, Debit, Credit, Balance, Remarks)
                      VALUES (@shop, @sid, @date, @debit, 0, @balance, 'Sale')",
                            con, tran);

                        cmdLedger.Parameters.AddWithValue("@shop", shopname);
                        cmdLedger.Parameters.AddWithValue("@sid", saleId);
                        cmdLedger.Parameters.AddWithValue("@date", saleDate);
                        cmdLedger.Parameters.AddWithValue("@debit", grandTotal);
                        cmdLedger.Parameters.AddWithValue("@balance", newBalance);

                        cmdLedger.ExecuteNonQuery();
                    }

                    // ================== COMMIT ==================
                    tran.Commit();

                    MessageBox.Show("Sale completed successfully!");

                    // Reset UI
                    saleTable.Clear();
                    grandTotal = 0;
                    textBox1.Text = "0.00";
                    textBox2.Text = "0.00";
                    numericUpDown1.Value = 1;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Sale failed:\n" + ex.Message);
                }

            }
        }


        private int GetProductStockById(int productId)
        {
            using (SqlConnection con = new SqlConnection(@"Server=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(Quantity,0) FROM Product WHERE ProductId=@id", con);
                cmd.Parameters.AddWithValue("@id", productId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private decimal GetCustomerLastBalance(string shopname, SqlConnection con, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 Balance 
          FROM CustomerAccount 
          WHERE Shopname = @shop 
          ORDER BY AccountID DESC", con, tran);

            cmd.Parameters.AddWithValue("@shop", shopname);

            object result = cmd.ExecuteScalar();
            return result == null ? 0 : Convert.ToDecimal(result);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DialogResult dr = MessageBox.Show(
                "Remove selected item from sale?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                RemoveSelectedSaleItem(e.RowIndex);
            }
        }
        private void RemoveSelectedSaleItem(int rowIndex)
        {
            // Safety check
            if (rowIndex < 0 || rowIndex >= saleTable.Rows.Count)
                return;

            // Remove row
            saleTable.Rows.RemoveAt(rowIndex);

            // Recalculate Grand Total & Balance
            grandTotal = 0;
            foreach (DataRow row in saleTable.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Total"]);
            }

            foreach (DataRow row in saleTable.Rows)
            {
                row["Balance"] = grandTotal;
            }

            textBox1.Text = grandTotal.ToString("0.00");
            textBox2.Text = grandTotal.ToString("0.00");
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Delete selected item?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (DataGridViewRow dgRow in dataGridView1.SelectedRows)
                    {
                        if (!dgRow.IsNewRow)
                            dataGridView1.Rows.Remove(dgRow);
                    }

                    RecalculateGrandTotal();
                }
                e.Handled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            if (saleTable.Rows.Count == 0)
            {
                MessageBox.Show("No sale record to print!");
                return;
            }

            previewDialog.Document = printDocument1;
            previewDialog.ShowDialog();
            button3_Click(sender, e);
        }
        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int pageWidth = e.PageBounds.Width;
            int baseTableWidth = 550;
            float scale = pageWidth / (float)(baseTableWidth + 80);

            int x = (int)((pageWidth - baseTableWidth * scale) / 2);
            int y = 30;

            // ===== FONTS =====
            Font headerFont = new Font("Segoe UI", 20 * scale, FontStyle.Bold);
            Font subFont = new Font("Segoe UI", 11 * scale, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 10 * scale);
            Font thanksFont = new Font("Segoe UI", 12 * scale, FontStyle.Italic);

            // ===== HEADER BACKGROUND BAR =====
            Rectangle topBar = new Rectangle(0, 0, pageWidth, (int)(70 * scale));
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(30, 144, 255)), topBar);

            // ===== SHOP NAME =====
            string shopName = "TIMELINKSPK";
            SizeF shopSize = e.Graphics.MeasureString(shopName, headerFont);
            e.Graphics.DrawString(shopName, headerFont, Brushes.White, (pageWidth - shopSize.Width) / 2, 10);

            y = (int)(80 * scale);

            // ===== INVOICE TITLE =====
            string title = "SALES INVOICE";
            SizeF titleSize = e.Graphics.MeasureString(title, subFont);
            e.Graphics.DrawString(title, subFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
            y += (int)(25 * scale);

            // ===== CUSTOMER INFO BOX =====
            Rectangle infoBox = new Rectangle(x - 10, y, (int)(baseTableWidth * scale), (int)(60 * scale));
            e.Graphics.FillRectangle(Brushes.LightYellow, infoBox);
            e.Graphics.DrawRectangle(Pens.DarkBlue, infoBox);

            string customer = comboBox1.Text == "Regular" ? comboBox3.Text : "Walk-in Customer";
            e.Graphics.DrawString("Customer: " + customer, bodyFont, Brushes.Black, x, y + 5);
            e.Graphics.DrawString("Date: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"), bodyFont, Brushes.Black, x + 300 * scale, y + 5);

            y += (int)(70 * scale);

            // ===== TABLE HEADER =====
            int headerHeight = (int)(28 * scale);
            Rectangle headerRect = new Rectangle(x - 5, y, (int)(baseTableWidth * scale), headerHeight);
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(0, 102, 204)), headerRect);
            e.Graphics.DrawRectangle(Pens.Black, headerRect);

            StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center };

            e.Graphics.DrawString("Product", subFont, Brushes.White, new RectangleF(x, y, 220 * scale, headerHeight), sf);
            e.Graphics.DrawString("Qty", subFont, Brushes.White, new RectangleF(x + 240 * scale, y, 60 * scale, headerHeight), sf);
            e.Graphics.DrawString("Price", subFont, Brushes.White, new RectangleF(x + 320 * scale, y, 80 * scale, headerHeight), sf);
            e.Graphics.DrawString("Total", subFont, Brushes.White, new RectangleF(x + 420 * scale, y, 80 * scale, headerHeight), sf);

            y += headerHeight + 5;

            // ===== TABLE BODY =====
            foreach (DataRow row in saleTable.Rows)
            {
                e.Graphics.DrawString(row["Product"].ToString(), bodyFont, Brushes.Black, x, y);
                e.Graphics.DrawString(row["Quantity"].ToString(), bodyFont, Brushes.Black, x + 240 * scale, y);
                e.Graphics.DrawString(row["Price"].ToString(), bodyFont, Brushes.DarkGreen, x + 320 * scale, y);
                e.Graphics.DrawString(row["Total"].ToString(), bodyFont, Brushes.DarkRed, x + 420 * scale, y);

                y += (int)(22 * scale);
            }

            y += (int)(15 * scale);

            // ===== TOTAL BOX =====
            Rectangle totalBox = new Rectangle(x + (int)(300 * scale), y, (int)(250 * scale), (int)(40 * scale));
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 250)), totalBox);
            e.Graphics.DrawRectangle(Pens.Black, totalBox);

            e.Graphics.DrawString("Grand Total:", subFont, Brushes.Black, x + 310 * scale, y + 8);
            e.Graphics.DrawString(grandTotal.ToString("0.00") + " PKR", subFont, Brushes.DarkBlue, x + 430 * scale, y + 8);

            y += (int)(70 * scale);

            // ===== THANK YOU MESSAGE =====
            string thanks = "Thank You For shopping with us!";
            SizeF thanksSize = e.Graphics.MeasureString(thanks, thanksFont);
            e.Graphics.DrawString(thanks, thanksFont, Brushes.DarkBlue, (pageWidth - thanksSize.Width) / 2, y);

            y += (int)(20 * scale);
            e.Graphics.DrawString("Powered by TimeLinksPK", bodyFont, Brushes.Gray, (pageWidth - 150) / 2, y);
        }

        
    }

    }
