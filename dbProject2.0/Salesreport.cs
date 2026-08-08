using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace dbProject2._0
{

    public partial class Salesreport : Form

    {
        private decimal totalSales = 0;
       // private DataTable salesTable;
       // PrintDocument printDoc = new PrintDocument();
       // int printRowIndex = 0;
        decimal printTotalDebit = 0;
        decimal printTotalCredit = 0;
        decimal printFinalBalance = 0;

        DataTable ledgerTable;
        PrintDocument printDoc = new PrintDocument();
        PrintPreviewDialog preview = new PrintPreviewDialog();
        DataTable salesTable = new DataTable();
        int printRowIndex = 0;


        public Salesreport()
        {
            InitializeComponent();
            LoadProducts();
            this.Load += Salesreport_Load;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Session.Role == "Admin")
            {
                this.Close();
            }
            else if (Session.Role == "Employee")
            {
                this.Close();
                new EmployeeDashboard().Show();
            }
        }
        private void LoadProducts()
        {
            using (SqlConnection con = new SqlConnection(
               @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            
                {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ProductId, Name FROM Product", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DisplayMember = "Name";
                comboBox1.ValueMember = "ProductId";
                comboBox1.DataSource = dt;

                comboBox1.SelectedIndex = -1; // optional
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT
            s.SaleID,
            s.SaleDate,
            s.Shopname,
            p.Name AS Product,
            si.Quantity,
            si.SalePrice,
            (si.Quantity * si.SalePrice) AS Amount
        FROM Sale s
        INNER JOIN SaleItem si ON s.SaleID = si.SaleID
        INNER JOIN Product p ON si.ProductID = p.ProductId
        WHERE s.SaleDate >= @from 
          AND s.SaleDate < DATEADD(day, 1, @to)";

            if (comboBox1.SelectedIndex != -1)
                query += " AND p.ProductId = @pid";

            using (SqlConnection con = new SqlConnection(
                @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@from", SqlDbType.DateTime).Value = dateTimePicker1.Value.Date;
                cmd.Parameters.Add("@to", SqlDbType.DateTime).Value = dateTimePicker2.Value.Date;

                if (comboBox1.SelectedIndex != -1)
                    cmd.Parameters.Add("@pid", SqlDbType.Int).Value = comboBox1.SelectedValue;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                salesTable = new DataTable();
                da.Fill(salesTable);

                dataGridView1.DataSource = salesTable;
            }

            // TOTAL SALES
            totalSales = salesTable.AsEnumerable()
                .Sum(r => r.Field<decimal>("Amount"));
        }


        private void Salesreport_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (salesTable == null || salesTable.Rows.Count == 0)
            {
                MessageBox.Show("No data to print. Please click Show first.");
                return;
            }

            printDoc.PrintPage -= PrintDoc_PrintPage; // safety
            printDoc.PrintPage += PrintDoc_PrintPage;

            preview.Document = printDoc;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }

        //private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        //{
        //    int x = 40;
        //    int y = 40;

        //    Font headerFont = new Font("Arial", 18, FontStyle.Bold);
        //    Font subFont = new Font("Arial", 10, FontStyle.Bold);
        //    Font bodyFont = new Font("Arial", 10);

        //    // HEADER
        //    e.Graphics.DrawString("TIMELINKSPK", headerFont, Brushes.Black, 230, y);
        //    y += 30;
        //    e.Graphics.DrawString("Sales Report", subFont, Brushes.Black, 260, y);
        //    y += 25;

        //    e.Graphics.DrawString(
        //        $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
        //        bodyFont, Brushes.Black, x, y);

        //    y += 30;

        //    // TABLE HEADER
        //    e.Graphics.DrawString("Date", subFont, Brushes.Black, x, y);
        //    e.Graphics.DrawString("Customer", subFont, Brushes.Black, x + 90, y);
        //    e.Graphics.DrawString("Product", subFont, Brushes.Black, x + 200, y);
        //    e.Graphics.DrawString("Qty", subFont, Brushes.Black, x + 340, y);
        //    e.Graphics.DrawString("Price", subFont, Brushes.Black, x + 380, y);
        //    e.Graphics.DrawString("Amount", subFont, Brushes.Black, x + 460, y);

        //    y += 25;

        //    decimal grandTotal = 0;

        //    while (printRowIndex < salesTable.Rows.Count)
        //    {
        //        DataRow r = salesTable.Rows[printRowIndex];

        //        e.Graphics.DrawString(
        //            Convert.ToDateTime(r["SaleDate"]).ToString("dd-MMM-yyyy"),
        //            bodyFont, Brushes.Black, x, y);

        //        e.Graphics.DrawString(r["Shopname"].ToString(), bodyFont, Brushes.Black, x + 90, y);
        //        e.Graphics.DrawString(r["Product"].ToString(), bodyFont, Brushes.Black, x + 200, y);
        //        e.Graphics.DrawString(r["Quantity"].ToString(), bodyFont, Brushes.Black, x + 340, y);
        //        e.Graphics.DrawString(r["SalePrice"].ToString(), bodyFont, Brushes.Black, x + 380, y);
        //        e.Graphics.DrawString(r["Amount"].ToString(), bodyFont, Brushes.Blue, x + 460, y);

        //        grandTotal += Convert.ToDecimal(r["Amount"]);

        //        y += 22;
        //        printRowIndex++;

        //        if (y > e.MarginBounds.Bottom - 20)
        //        {
        //            e.HasMorePages = true;
        //            return;
        //        }
        //    }

        //    y += 10;
        //    e.Graphics.DrawLine(Pens.Black, x, y, 560, y);
        //    y += 10;

        //    e.Graphics.DrawString(
        //        $"TOTAL SALES: {grandTotal:0.00}",
        //        new Font("Arial", 12, FontStyle.Bold),
        //        Brushes.Black, x + 350, y);

        //    e.HasMorePages = false;
        //    printRowIndex = 0;
        //}

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int pageWidth = e.PageBounds.Width;

            // Base table width in original design
            int baseTableWidth = 540;

            // Scaling factor based on page width
            float scale = pageWidth / (float)(baseTableWidth + 80); // +80 for margins

            int x = (int)((pageWidth - baseTableWidth * scale) / 2); // center horizontally
            int y = 40;

            // Scale fonts
            Font headerFont = new Font("Arial", 18 * scale, FontStyle.Bold);
            Font subFont = new Font("Arial", 10 * scale, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 10 * scale);

            // ===== HEADER =====
            string headerText = "TIMELINKSPK";
            SizeF headerSize = e.Graphics.MeasureString(headerText, headerFont);
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black, (pageWidth - headerSize.Width) / 2, y);
            y += (int)(30 * scale);

            string reportTitle = "Sales Report";
            SizeF titleSize = e.Graphics.MeasureString(reportTitle, subFont);
            e.Graphics.DrawString(reportTitle, subFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
            y += (int)(25 * scale);

            e.Graphics.DrawString(
                $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
                bodyFont, Brushes.Black, x, y);
            y += (int)(30 * scale);

            // ===== TABLE HEADER =====
            e.Graphics.DrawString("Date", subFont, Brushes.Black, x, y);
            e.Graphics.DrawString("Customer", subFont, Brushes.Black, x + 90 * scale, y);
            e.Graphics.DrawString("Product", subFont, Brushes.Black, x + 200 * scale, y);
            e.Graphics.DrawString("Qty", subFont, Brushes.Black, x + 340 * scale, y);
            e.Graphics.DrawString("Price", subFont, Brushes.Black, x + 380 * scale, y);
            e.Graphics.DrawString("Amount", subFont, Brushes.Black, x + 460 * scale, y);
            y += (int)(25 * scale);

            // ===== TABLE BODY =====
            decimal grandTotal = 0;

            while (printRowIndex < salesTable.Rows.Count)
            {
                DataRow r = salesTable.Rows[printRowIndex];

                e.Graphics.DrawString(
                    Convert.ToDateTime(r["SaleDate"]).ToString("dd-MMM-yyyy"),
                    bodyFont, Brushes.Black, x, y);
                e.Graphics.DrawString(r["Shopname"].ToString(), bodyFont, Brushes.Black, x + 90 * scale, y);
                e.Graphics.DrawString(r["Product"].ToString(), bodyFont, Brushes.Black, x + 200 * scale, y);
                e.Graphics.DrawString(r["Quantity"].ToString(), bodyFont, Brushes.Black, x + 340 * scale, y);
                e.Graphics.DrawString(r["SalePrice"].ToString(), bodyFont, Brushes.Black, x + 380 * scale, y);
                e.Graphics.DrawString(r["Amount"].ToString(), bodyFont, Brushes.Blue, x + 460 * scale, y);

                grandTotal += Convert.ToDecimal(r["Amount"]);
                y += (int)(22 * scale);
                printRowIndex++;

                if (y > e.MarginBounds.Bottom - 20)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // ===== GRAND TOTAL =====
            y += (int)(10 * scale);
            e.Graphics.DrawLine(Pens.Black, x, y, x + (int)(baseTableWidth * scale), y);
            y += (int)(10 * scale);

            e.Graphics.DrawString(
                $"TOTAL SALES: {grandTotal:0.00}",
                new Font("Arial", 12 * scale, FontStyle.Bold),
                Brushes.Black, x + 350 * scale, y);

            e.HasMorePages = false;
            printRowIndex = 0; // Reset for next print
        }

        private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            printRowIndex = 0; // Reset index before each print job
        }



    }
}
