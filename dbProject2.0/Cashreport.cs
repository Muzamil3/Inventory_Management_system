using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Cashreport : Form
    {
        PrintDocument printDoc = new PrintDocument();
        DataTable cashTable;
        int printRowIndex = 0;

        public Cashreport()
        {
            InitializeComponent();

            this.Load += Cashreport_Load;
            button1.Click += button1_Click;   // Show
            button2.Click += button2_Click;   // Print

            printDoc.BeginPrint += PrintDoc_BeginPrint;
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void Cashreport_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Today.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Today;
        }

        // ================= SHOW REPORT =================


        // ================= PRINT =================

        private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            printRowIndex = 0;
        }
        //private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        //{
        //    // ===== PAGE SETTINGS =====
        //    int pageWidth = e.PageBounds.Width;
        //    int pageHeight = e.PageBounds.Height;

        //    // Calculate table width
        //    int tableWidth = 550; // same as your table
        //    int x = (pageWidth - tableWidth) / 2; // center horizontally
        //    int y = 40;

        //    Font headerFont = new Font("Arial", 18, FontStyle.Bold);
        //    Font subFont = new Font("Arial", 10, FontStyle.Bold);
        //    Font bodyFont = new Font("Arial", 10);

        //    // ===== HEADER =====
        //    string headerText = "TIMELINKSPK";
        //    SizeF headerSize = e.Graphics.MeasureString(headerText, headerFont);
        //    e.Graphics.DrawString(headerText, headerFont, Brushes.Black, (pageWidth - headerSize.Width) / 2, y);
        //    y += 30;

        //    string reportTitle = "Cash Flow Report";
        //    SizeF titleSize = e.Graphics.MeasureString(reportTitle, bodyFont);
        //    e.Graphics.DrawString(reportTitle, bodyFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
        //    y += 30;

        //    e.Graphics.DrawString(
        //        $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
        //        subFont, Brushes.Black, x, y);
        //    y += 35;

        //    // ===== TABLE HEADER =====
        //    int headerHeight = 25;
        //    Rectangle headerRect = new Rectangle(x - 5, y, tableWidth, headerHeight);
        //    e.Graphics.FillRectangle(Brushes.LightGray, headerRect);
        //    e.Graphics.DrawRectangle(Pens.Black, headerRect);

        //    StringFormat sf = new StringFormat
        //    {
        //        LineAlignment = StringAlignment.Center
        //    };

        //    e.Graphics.DrawString("Date", subFont, Brushes.Black, new RectangleF(x, y, 80, headerHeight), sf);
        //    e.Graphics.DrawString("Remarks", subFont, Brushes.Black, new RectangleF(x + 90, y, 160, headerHeight), sf);
        //    e.Graphics.DrawString("Cash In", subFont, Brushes.Black, new RectangleF(x + 270, y, 70, headerHeight), sf);
        //    e.Graphics.DrawString("Cash Out", subFont, Brushes.Black, new RectangleF(x + 350, y, 80, headerHeight), sf);
        //    e.Graphics.DrawString("Balance", subFont, Brushes.Black, new RectangleF(x + 450, y, 80, headerHeight), sf);

        //    y += headerHeight + 5;

        //    // ===== TABLE BODY =====
        //    while (printRowIndex < cashTable.Rows.Count)
        //    {
        //        DataRow row = cashTable.Rows[printRowIndex];

        //        e.Graphics.DrawString(Convert.ToDateTime(row["TxnDate"]).ToString("dd-MMM-yyyy"), bodyFont, Brushes.Black, x, y);
        //        e.Graphics.DrawString(row["Remarks"].ToString(), bodyFont, Brushes.Black, x + 90, y);
        //        e.Graphics.DrawString(row["CashIn"].ToString(), bodyFont, Convert.ToDecimal(row["CashIn"]) > 0 ? Brushes.Green : Brushes.Black, x + 270, y);
        //        e.Graphics.DrawString(row["CashOut"].ToString(), bodyFont, Convert.ToDecimal(row["CashOut"]) > 0 ? Brushes.Red : Brushes.Black, x + 350, y);
        //        e.Graphics.DrawString(row["Total_Cash"].ToString(), bodyFont, Brushes.Blue, x + 450, y);

        //        y += 22;
        //        printRowIndex++;

        //        if (y > e.MarginBounds.Bottom - 20)
        //        {
        //            e.HasMorePages = true;
        //            return;
        //        }
        //    }

        //    e.HasMorePages = false;
        //}

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int pageWidth = e.PageBounds.Width;
            int pageHeight = e.PageBounds.Height;

            // Base table width you designed for
            int baseTableWidth = 550;

            // Scaling factor based on page width
            float scale = pageWidth / (float)(baseTableWidth + 80); // +80 for margins

            int x = (int)((pageWidth - baseTableWidth * scale) / 2);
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

            string reportTitle = "Cash Flow Report";
            SizeF titleSize = e.Graphics.MeasureString(reportTitle, bodyFont);
            e.Graphics.DrawString(reportTitle, bodyFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
            y += (int)(30 * scale);

            e.Graphics.DrawString(
                $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
                subFont, Brushes.Black, x, y);
            y += (int)(35 * scale);

            // ===== TABLE HEADER =====
            int headerHeight = (int)(25 * scale);
            Rectangle headerRect = new Rectangle(x - 5, y, (int)(baseTableWidth * scale), headerHeight);
            e.Graphics.FillRectangle(Brushes.LightGray, headerRect);
            e.Graphics.DrawRectangle(Pens.Black, headerRect);

            StringFormat sf = new StringFormat
            {
                LineAlignment = StringAlignment.Center
            };

            // Draw table headers (scaled positions)
            e.Graphics.DrawString("Date", subFont, Brushes.Black, new RectangleF(x, y, 80 * scale, headerHeight), sf);
            e.Graphics.DrawString("Remarks", subFont, Brushes.Black, new RectangleF(x + 90 * scale, y, 160 * scale, headerHeight), sf);
            e.Graphics.DrawString("Cash In", subFont, Brushes.Black, new RectangleF(x + 270 * scale, y, 70 * scale, headerHeight), sf);
            e.Graphics.DrawString("Cash Out", subFont, Brushes.Black, new RectangleF(x + 350 * scale, y, 80 * scale, headerHeight), sf);
            e.Graphics.DrawString("Balance", subFont, Brushes.Black, new RectangleF(x + 450 * scale, y, 80 * scale, headerHeight), sf);

            y += headerHeight + (int)(5 * scale);

            // ===== TABLE BODY =====
            while (printRowIndex < cashTable.Rows.Count)
            {
                DataRow row = cashTable.Rows[printRowIndex];

                e.Graphics.DrawString(Convert.ToDateTime(row["TxnDate"]).ToString("dd-MMM-yyyy"), bodyFont, Brushes.Black, x, y);
                e.Graphics.DrawString(row["Remarks"].ToString(), bodyFont, Brushes.Black, x + 90 * scale, y);
                e.Graphics.DrawString(row["CashIn"].ToString(), bodyFont, Convert.ToDecimal(row["CashIn"]) > 0 ? Brushes.Green : Brushes.Black, x + 270 * scale, y);
                e.Graphics.DrawString(row["CashOut"].ToString(), bodyFont, Convert.ToDecimal(row["CashOut"]) > 0 ? Brushes.Red : Brushes.Black, x + 350 * scale, y);
                e.Graphics.DrawString(row["Total_Cash"].ToString(), bodyFont, Brushes.Blue, x + 450 * scale, y);

                y += (int)(22 * scale);
                printRowIndex++;

                if (y > e.MarginBounds.Bottom - 20)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
        }




        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date.AddDays(1); // IMPORTANT

            using (SqlConnection con = new SqlConnection(
                @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
            SELECT 
                TxnDate,
                Remarks,
                CashIn,
                CashOut,
                Total_Cash
            FROM Cashflow
            WHERE TxnDate >= @from AND TxnDate < @to
            ORDER BY TxnDate
        ", con);

                cmd.Parameters.Add("@from", SqlDbType.DateTime).Value = fromDate;
                cmd.Parameters.Add("@to", SqlDbType.DateTime).Value = toDate;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cashTable = new DataTable();
                da.Fill(cashTable);

                dataGridView1.DataSource = cashTable;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (cashTable == null || cashTable.Rows.Count == 0)
            {
                MessageBox.Show("No data to print.");
                return;
            }

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.ShowDialog();
        

    }
        private void button3_Click(object sender, EventArgs e)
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
    }
}