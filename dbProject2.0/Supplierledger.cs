using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Supplierledger : Form
    {
        PrintDocument printDoc = new PrintDocument();
        DataTable ledgerTable;
        int printRowIndex = 0;

        public Supplierledger()
        {
            InitializeComponent();
            this.Load += Supplierledger_Load;

            printDoc.BeginPrint += PrintDoc_BeginPrint;
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void Supplierledger_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            dateTimePicker1.Value = DateTime.Today.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Today;
        }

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

        // ================= LOAD LEDGER =================
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select Supplier");
                return;
            }

            string supplier = comboBox1.Text;
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        TxnDate,
                        ISNULL(Remarks,'') AS Description,
                        Debit,
                        Credit,
                        Balance
                    FROM SupplierAccount
                    WHERE Brandname = @supplier
                      AND TxnDate BETWEEN @from AND @to
                    ORDER BY TxnDate
                ", con);

                cmd.Parameters.AddWithValue("@supplier", supplier);
                cmd.Parameters.AddWithValue("@from", fromDate);
                cmd.Parameters.AddWithValue("@to", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                ledgerTable = new DataTable();
                da.Fill(ledgerTable);

                dataGridView1.DataSource = ledgerTable;
            }
        }

        // ================= PRINT =================
        //private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        //{
        //    printRowIndex = 0;
        //}

        //private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        //{
        //    int x = 40;
        //    int y = 40;

        //    Font headerFont = new Font("Arial", 18, FontStyle.Bold);
        //    Font subFont = new Font("Arial", 10, FontStyle.Bold);
        //    Font bodyFont = new Font("Arial", 10);

        //    // ===== HEADER =====
        //    e.Graphics.DrawString("TIMELINKSPK", headerFont, Brushes.Black, 230, y);
        //    y += 30;
        //    e.Graphics.DrawString("Supplier Ledger", bodyFont, Brushes.Black, 250, y);
        //    y += 35;

        //    e.Graphics.DrawString($"Supplier: {comboBox1.Text}", subFont, Brushes.Black, x, y);
        //    y += 20;
        //    e.Graphics.DrawString(
        //        $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
        //        bodyFont, Brushes.Black, x, y);

        //    y += 30;

        //    // ===== TABLE HEADER =====
        //    Rectangle headerRect = new Rectangle(x - 5, y - 5, 540, 25);
        //    e.Graphics.FillRectangle(Brushes.LightGray, headerRect);
        //    e.Graphics.DrawRectangle(Pens.Black, headerRect);

        //    e.Graphics.DrawString("Date", subFont, Brushes.Black, x, y);
        //    e.Graphics.DrawString("Description", subFont, Brushes.Black, x + 90, y);
        //    e.Graphics.DrawString("Debit", subFont, Brushes.Black, x + 300, y);
        //    e.Graphics.DrawString("Credit", subFont, Brushes.Black, x + 380, y);
        //    e.Graphics.DrawString("Balance", subFont, Brushes.Black, x + 470, y);

        //    y += 30;

        //    // ===== DATA =====
        //    while (printRowIndex < ledgerTable.Rows.Count)
        //    {
        //        DataRow row = ledgerTable.Rows[printRowIndex];

        //        e.Graphics.DrawString(
        //            Convert.ToDateTime(row["TxnDate"]).ToString("dd-MMM-yyyy"),
        //            bodyFont, Brushes.Black, x, y);

        //        e.Graphics.DrawString(row["Description"].ToString(), bodyFont, Brushes.Black, x + 90, y);

        //        e.Graphics.DrawString(row["Debit"].ToString(), bodyFont,
        //            Convert.ToDecimal(row["Debit"]) > 0 ? Brushes.Red : Brushes.Black, x + 300, y);

        //        e.Graphics.DrawString(row["Credit"].ToString(), bodyFont,
        //            Convert.ToDecimal(row["Credit"]) > 0 ? Brushes.Green : Brushes.Black, x + 380, y);

        //        e.Graphics.DrawString(row["Balance"].ToString(), bodyFont, Brushes.Blue, x + 470, y);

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
        private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            printRowIndex = 0; // Reset index before each print job
        }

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

            string reportTitle = "Supplier Ledger";
            SizeF titleSize = e.Graphics.MeasureString(reportTitle, bodyFont);
            e.Graphics.DrawString(reportTitle, bodyFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
            y += (int)(35 * scale);

            e.Graphics.DrawString($"Supplier: {comboBox1.Text}", subFont, Brushes.Black, x, y);
            y += (int)(20 * scale);

            e.Graphics.DrawString(
                $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
                bodyFont, Brushes.Black, x, y);
            y += (int)(30 * scale);

            // ===== TABLE HEADER =====
            Rectangle headerRect = new Rectangle(x - 5, y - 5, (int)(baseTableWidth * scale), (int)(25 * scale));
            e.Graphics.FillRectangle(Brushes.LightGray, headerRect);
            e.Graphics.DrawRectangle(Pens.Black, headerRect);

            e.Graphics.DrawString("Date", subFont, Brushes.Black, x, y);
            e.Graphics.DrawString("Description", subFont, Brushes.Black, x + 90 * scale, y);
            e.Graphics.DrawString("Debit", subFont, Brushes.Black, x + 300 * scale, y);
            e.Graphics.DrawString("Credit", subFont, Brushes.Black, x + 380 * scale, y);
            e.Graphics.DrawString("Balance", subFont, Brushes.Black, x + 470 * scale, y);

            y += (int)(30 * scale);

            // ===== DATA =====
            while (printRowIndex < ledgerTable.Rows.Count)
            {
                DataRow row = ledgerTable.Rows[printRowIndex];

                e.Graphics.DrawString(
                    Convert.ToDateTime(row["TxnDate"]).ToString("dd-MMM-yyyy"),
                    bodyFont, Brushes.Black, x, y);

                e.Graphics.DrawString(row["Description"].ToString(), bodyFont, Brushes.Black, x + 90 * scale, y);

                e.Graphics.DrawString(row["Debit"].ToString(), bodyFont,
                    Convert.ToDecimal(row["Debit"]) > 0 ? Brushes.Red : Brushes.Black, x + 300 * scale, y);

                e.Graphics.DrawString(row["Credit"].ToString(), bodyFont,
                    Convert.ToDecimal(row["Credit"]) > 0 ? Brushes.Green : Brushes.Black, x + 380 * scale, y);

                e.Graphics.DrawString(row["Balance"].ToString(), bodyFont, Brushes.Blue, x + 470 * scale, y);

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

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to print");
                return;
            }

            ledgerTable = (DataTable)dataGridView1.DataSource;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }
    }
}
