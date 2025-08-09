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

namespace GrifindoEmployeeApp
{
    public partial class ViewLeaveBalanceForm : Form
    {
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

        public ViewLeaveBalanceForm()
        {
            InitializeComponent();
            // ✅ Ensure this is set
            dgvLeaveBalances.AutoGenerateColumns = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSearchEmployee.Text.Trim(), out int empId))
            {
                LoadLeaveBalanceById(empId);
            }
            else
            {
                MessageBox.Show("Please enter a valid Employee ID.");
            }
        }
        private void LoadAllLeaveBalances()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT EmployeeID, FullName, AnnualLeavesLeft, CasualLeavesLeft, ShortLeavesLeft FROM Employee";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeaveBalances.DataSource = dt;
            }
        }
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllLeaveBalances();
        }

        private void LoadLeaveBalanceById(int empId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT EmployeeID, FullName, AnnualLeavesLeft, CasualLeavesLeft, ShortLeavesLeft FROM Employee WHERE EmployeeID = @EmployeeID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", empId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeaveBalances.DataSource = dt;
            }
        }
    }
 }
