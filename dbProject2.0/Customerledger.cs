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
    public partial class Customerledger : Form
    {
        PrintDocument printDoc = new PrintDocument();
        DataTable ledgerTable;
        int printRowIndex = 0;

        public Customerledger()
        {
            InitializeComponent();
            this.Load += Customerledger_Load;
            printDoc = new PrintDocument();
            printDoc.BeginPrint += PrintDoc_BeginPrint;
            printDoc.PrintPage += PrintDoc_PrintPage;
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
        private void Customerledger_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            dateTimePicker1.Value = DateTime.Today.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Today;
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Shopname FROM Customer", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Shopname";
                comboBox1.ValueMember = "Shopname";
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select customer");
                return;
            }

            string shopname = comboBox1.Text;
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);

            using (SqlConnection con = new SqlConnection(
              @"Data Source=muzamil\SQLEXPRESS;Initial Catalog=Watch_management_System;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
            SELECT 
                ca.TxnDate,

                CASE 
                    WHEN ca.Debit > 0 THEN
                        STUFF((
                            SELECT ', ' + p.Name + ' (Qty: ' + CAST(si.Quantity AS VARCHAR) + ')'
                            FROM SaleItem si
                            INNER JOIN Product p ON p.ProductId = si.ProductID
                            WHERE si.SaleID = ca.SaleID
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '')

                    WHEN ca.Credit > 0 THEN
                        'Payment Received'

                    ELSE
                        'Opening Balance'
                END AS Description,

                ca.Debit,
                ca.Credit,
                ca.Balance

            FROM CustomerAccount ca
            WHERE ca.Shopname = @shop
              AND ca.TxnDate BETWEEN @from AND @to
            ORDER BY ca.TxnDate
        ", con);

                cmd.Parameters.AddWithValue("@shop", shopname);
                cmd.Parameters.AddWithValue("@from", fromDate);
                cmd.Parameters.AddWithValue("@to", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void FormatLedgerGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns["Debit"].DefaultCellStyle.ForeColor = Color.DarkRed;
            dataGridView1.Columns["Credit"].DefaultCellStyle.ForeColor = Color.DarkGreen;

            dataGridView1.Columns["Debit"].DefaultCellStyle.Format = "0.00";
            dataGridView1.Columns["Credit"].DefaultCellStyle.Format = "0.00";
            dataGridView1.Columns["Balance"].DefaultCellStyle.Format = "0.00";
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

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int pageWidth = e.PageBounds.Width;
            int pageHeight = e.PageBounds.Height;

            // Base table width in your original design
            int baseTableWidth = 540;

            // Calculate scaling factor (for fonts and positions)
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

            string subHeader = "Watch Management & Distribution";
            SizeF subSize = e.Graphics.MeasureString(subHeader, bodyFont);
            e.Graphics.DrawString(subHeader, bodyFont, Brushes.Black, (pageWidth - subSize.Width) / 2, y);
            y += (int)(35 * scale);

            e.Graphics.DrawString($"Customer: {comboBox1.Text}", subFont, Brushes.Black, x, y);
            y += (int)(20 * scale);

            e.Graphics.DrawString(
                $"From: {dateTimePicker1.Value:dd-MMM-yyyy}  To: {dateTimePicker2.Value:dd-MMM-yyyy}",
                bodyFont, Brushes.Black, x, y);
            y += (int)(30 * scale);

            // ===== TABLE HEADER =====
            Rectangle headerRect = new Rectangle(x - 5, y - 5, (int)(baseTableWidth * scale), (int)(25 * scale));
            e.Graphics.FillRectangle(Brushes.LightGray, headerRect);
            e.Graphics.DrawRectangle(Pens.Black, headerRect);

            // Draw table headers (scaled positions)
            e.Graphics.DrawString("Date", subFont, Brushes.Black, x, y);
            e.Graphics.DrawString("Description", subFont, Brushes.Black, x + 100 * scale, y);
            e.Graphics.DrawString("Debit", subFont, Brushes.Black, x + 300 * scale, y);
            e.Graphics.DrawString("Credit", subFont, Brushes.Black, x + 380 * scale, y);
            e.Graphics.DrawString("Balance", subFont, Brushes.Black, x + 470 * scale, y);

            y += (int)(30 * scale);

            // ===== TABLE BODY =====
            while (printRowIndex < ledgerTable.Rows.Count)
            {
                DataRow row = ledgerTable.Rows[printRowIndex];

                if (printRowIndex % 2 == 0)
                    e.Graphics.FillRectangle(Brushes.WhiteSmoke, new Rectangle(x - 5, y - 2, (int)(baseTableWidth * scale), (int)(22 * scale)));

                e.Graphics.DrawString(Convert.ToDateTime(row[0]).ToString("dd-MMM-yyyy"), bodyFont, Brushes.Black, x, y);
                e.Graphics.DrawString(row["Description"].ToString(), bodyFont, Brushes.Black, x + 100 * scale, y);
                e.Graphics.DrawString(row["Debit"].ToString(), bodyFont,
                    Convert.ToDecimal(row["Debit"]) > 0 ? Brushes.Red : Brushes.Black, x + 300 * scale, y);
                e.Graphics.DrawString(row["Credit"].ToString(), bodyFont,
                    Convert.ToDecimal(row["Credit"]) > 0 ? Brushes.Green : Brushes.Black, x + 380 * scale, y);
                e.Graphics.DrawString(row["Balance"].ToString(), bodyFont, Brushes.Blue, x + 470 * scale, y);

                e.Graphics.DrawLine(Pens.LightGray, x - 5, y + (int)(18 * scale), x + (int)(baseTableWidth * scale) - 5, y + (int)(18 * scale));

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

        private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            printRowIndex = 0;   // Reset before each print job
        }
    }
}