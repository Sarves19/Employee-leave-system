    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using System.Xml.Linq;
    using iTextSharp.text;
    using iTextSharp.text.pdf;

    namespace GrifindoEmployeeApp
    {
        public partial class ReportsForm : Form
        {
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";
        private SaveFileDialog saveFileDialog; // Declare SaveFileDialog at class level
        public ReportsForm()
            {
                InitializeComponent();
            cmbReportType.Items.AddRange(new string[] { "Leave Summary", "Approved Leaves", "Rejected Leaves" });
            saveFileDialog = new SaveFileDialog();  // Initialize SaveFileDialog
            saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"; // Set file filter for PDF
        }

            private void btnGenerate_Click(object sender, EventArgs e)
            {
            string selectedReport = cmbReportType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedReport))
            {
                MessageBox.Show("Please select a report type.");
                return;
            }

            string query = "";

            switch (selectedReport)
            {
                case "Leave Summary":
                    query = "SELECT la.LeaveID, la.EmployeeID, e.FullName, la.LeaveType, la.StartDate, la.EndDate, la.Status FROM LeaveApplication la JOIN Employee e ON la.EmployeeID = e.EmployeeID";
                    break;
                case "Approved Leaves":
                    query = "SELECT la.LeaveID, la.EmployeeID, e.FullName, la.LeaveType, la.StartDate, la.EndDate FROM LeaveApplication la JOIN Employee e ON la.EmployeeID = e.EmployeeID WHERE la.Status = 'Approved'";
                    break;
                case "Rejected Leaves":
                    query = "SELECT la.LeaveID, la.EmployeeID, e.FullName, la.LeaveType, la.StartDate, la.EndDate FROM LeaveApplication la JOIN Employee e ON la.EmployeeID = e.EmployeeID WHERE la.Status = 'Rejected'";
                    break;
                default:
                    MessageBox.Show("Invalid report type.");
                    return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReportResults.DataSource = dt;
            }
        }

        private void btnExportToPDF_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (FileStream stream = new FileStream(saveFileDialog.FileName, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        PdfPTable pdfTable = new PdfPTable(dgvReportResults.Columns.Count);
                        pdfTable.WidthPercentage = 100;

                        // Add header cells
                        foreach (DataGridViewColumn column in dgvReportResults.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10)));
                            cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                            pdfTable.AddCell(cell);
                        }

                        // Add data cells
                        foreach (DataGridViewRow row in dgvReportResults.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string cellText = cell.Value?.ToString() ?? "";
                                pdfTable.AddCell(new Phrase(cellText, FontFactory.GetFont("Arial", 10)));
                            }
                        }

                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();
                        stream.Close();

                        MessageBox.Show("PDF exported successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting PDF: " + ex.Message);
                }
            }
        }

    }
}

    

