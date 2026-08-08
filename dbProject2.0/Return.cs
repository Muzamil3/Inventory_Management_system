using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Return : Form
    {
        public Return()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 🔹 SaleItem ID change par data load
        private void saleitem_txt_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(saleitem_txt.Text, out int saleItemId))
            {
                ClearFields();
                return;
            }
            string connectionString =
@"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                c.Shopname,
                p.SalePrice,
                si.Quantity,
                p.Name AS ProductName
            FROM SaleItem si
            JOIN Product p ON si.ProductID = p.ProductId
            JOIN Sale s ON si.SaleID = s.SaleID
            LEFT JOIN Customer c ON s.Shopname = c.Shopname
            WHERE si.SaleItemID = @SaleItemID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SaleItemID", saleItemId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal price = Convert.ToDecimal(dr["SalePrice"]);
                    int qty = Convert.ToInt32(dr["Quantity"]);

                    price_txt.Text = price.ToString();
                    qty_txt.Text = qty.ToString();
                    total_txt.Text = (price * qty).ToString();
                    prodname_txt.Text = dr["ProductName"].ToString();

                    name_txt.Text = dr["Shopname"] != DBNull.Value
                        ? dr["Shopname"].ToString()
                        : "Walk-in";
                }
                else
                {
                    ClearFields();
                }

                dr.Close();
            }
        }
        // 🔹 Fields clear
        private void ClearFields()
        {
            name_txt.Text = "";
            prodname_txt.Text = "";
            price_txt.Text = "";
            qty_txt.Text = "";
            total_txt.Text = "";
        }

        // 🔹 Save Return
        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(saleitem_txt.Text, out int saleItemId))
            {
                MessageBox.Show("Enter valid SaleItem ID");
                return;
            }

            if (!int.TryParse(qty_txt.Text, out int returnQty) || returnQty <= 0)
            {
                MessageBox.Show("Enter valid return quantity");
                return;
            }

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 1️⃣ SaleItem info
                    SqlCommand cmdGet = new SqlCommand(@"
                        SELECT si.SaleID, si.ProductID, si.Quantity, si.SalePrice
                        FROM SaleItem si
                        WHERE si.SaleItemID = @SaleItemID",
                        con, tran);

                    cmdGet.Parameters.AddWithValue("@SaleItemID", saleItemId);
                    SqlDataReader dr = cmdGet.ExecuteReader();

                    if (!dr.Read())
                    {
                        dr.Close();
                        tran.Rollback();
                        MessageBox.Show("SaleItem not found");
                        return;
                    }

                    int saleID = Convert.ToInt32(dr["SaleID"]);
                    int productID = Convert.ToInt32(dr["ProductID"]);
                    int soldQty = Convert.ToInt32(dr["Quantity"]);
                    decimal price = Convert.ToDecimal(dr["SalePrice"]);
                    dr.Close();

                    if (returnQty > soldQty)
                    {
                        tran.Rollback();
                        MessageBox.Show("Return qty cannot exceed sold qty");
                        return;
                    }

                    decimal returnAmount = returnQty * price;

                    // 2️⃣ Update Product stock
                    SqlCommand cmdProd = new SqlCommand(@"
                        UPDATE Product 
                        SET Quantity = Quantity + @Qty 
                        WHERE ProductId = @PID",
                        con, tran);

                    cmdProd.Parameters.AddWithValue("@Qty", returnQty);
                    cmdProd.Parameters.AddWithValue("@PID", productID);
                    cmdProd.ExecuteNonQuery();

                    // 3️⃣ Insert Return
                    SqlCommand cmdReturn = new SqlCommand(@"
                        INSERT INTO [Return] (SaleID, UserID, ReturnDate, ReasonType)
                        VALUES (@SaleID, NULL, GETDATE(), 'Customer Return');
                        SELECT SCOPE_IDENTITY();",
                        con, tran);

                    cmdReturn.Parameters.AddWithValue("@SaleID", saleID);
                    int returnID = Convert.ToInt32(cmdReturn.ExecuteScalar());

                    // 4️⃣ Insert ReturnItem
                    SqlCommand cmdReturnItem = new SqlCommand(@"
                        INSERT INTO ReturnItem (ReturnID, ProductID, ReturnQty)
                        VALUES (@RID, @PID, @Qty)",
                        con, tran);

                    cmdReturnItem.Parameters.AddWithValue("@RID", returnID);
                    cmdReturnItem.Parameters.AddWithValue("@PID", productID);
                    cmdReturnItem.Parameters.AddWithValue("@Qty", returnQty);
                    cmdReturnItem.ExecuteNonQuery();

                    // 5️⃣ Update SaleItem qty
                    SqlCommand cmdSaleItem = new SqlCommand(@"
                        UPDATE SaleItem
                        SET Quantity = Quantity - @Qty
                        WHERE SaleItemID = @SaleItemID",
                        con, tran);

                    cmdSaleItem.Parameters.AddWithValue("@Qty", returnQty);
                    cmdSaleItem.Parameters.AddWithValue("@SaleItemID", saleItemId);
                    cmdSaleItem.ExecuteNonQuery();

                    // 6️⃣ Update Sale total
                    SqlCommand cmdSale = new SqlCommand(@"
                        UPDATE Sale
                        SET TotalAmount = TotalAmount - @Amt
                        WHERE SaleID = @SaleID",
                        con, tran);

                    cmdSale.Parameters.AddWithValue("@Amt", returnAmount);
                    cmdSale.Parameters.AddWithValue("@SaleID", saleID);
                    cmdSale.ExecuteNonQuery();

                    // 7️⃣ Update CustomerAccount
                    SqlCommand cmdAcc = new SqlCommand(@"
                        UPDATE CustomerAccount
                        SET Balance = Balance - @Amt
                        WHERE SaleID = @SaleID",
                        con, tran);

                    cmdAcc.Parameters.AddWithValue("@Amt", returnAmount);
                    cmdAcc.Parameters.AddWithValue("@SaleID", saleID);
                    cmdAcc.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Return processed successfully");

                    saleitem_txt_TextChanged(null, null);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EmployeeDashboard ed = new EmployeeDashboard();
            ed.Show();
            this.Hide();
        }
    }
}
