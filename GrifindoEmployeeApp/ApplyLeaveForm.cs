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
    public partial class ApplyLeaveForm : Form
    {
        private int employeeID; // Pass employee ID here
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

        public ApplyLeaveForm(int empId)
        {
            InitializeComponent();
            employeeID = empId;
        }

        private void btnSubmitLeave_Click(object sender, EventArgs e)
        {
            string leaveType = cmbLeaveType.Text;
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;
            TimeSpan leaveTime = dtpLeaveTime.Value.TimeOfDay;
            string reason = txtReason.Text.Trim();

            if (string.IsNullOrEmpty(leaveType))
            {
                MessageBox.Show("Please select leave type.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Get Current Balances
                string balanceQuery = "SELECT AnnualLeavesLeft, CasualLeavesLeft, ShortLeavesLeft FROM Employee WHERE EmployeeID = @EmployeeID";
                SqlCommand cmdBalance = new SqlCommand(balanceQuery, conn);
                cmdBalance.Parameters.AddWithValue("@EmployeeID", employeeID);

                SqlDataReader reader = cmdBalance.ExecuteReader();
                int annualLeft = 0, casualLeft = 0, shortLeft = 0;
                if (reader.Read())
                {
                    annualLeft = Convert.ToInt32(reader["AnnualLeavesLeft"]);
                    casualLeft = Convert.ToInt32(reader["CasualLeavesLeft"]);
                    shortLeft = Convert.ToInt32(reader["ShortLeavesLeft"]);
                }
                reader.Close();

                // Business Rules
                if (leaveType == "Annual Leave")
                {
                    if ((startDate - DateTime.Today).TotalDays < 7)
                    {
                        MessageBox.Show("Annual Leave must be applied 7 days in advance.");
                        return;
                    }
                    if (annualLeft <= 0)
                    {
                        MessageBox.Show("No Annual Leaves remaining.");
                        return;
                    }
                }
                else if (leaveType == "Casual Leave")
                {
                    if (casualLeft <= 0)
                    {
                        MessageBox.Show("No Casual Leaves remaining.");
                        return;
                    }
                }
                else if (leaveType == "Short Leave")
                {
                    if (dtpLeaveTime.Value <= DateTime.Now)
                    {
                        MessageBox.Show("Short Leave must be for future time.");
                        return;
                    }
                    if (shortLeft <= 0)
                    {
                        MessageBox.Show("No Short Leaves remaining.");
                        return;
                    }
                }

                // Apply Leave
                string insertQuery = "INSERT INTO LeaveApplication (EmployeeID, LeaveType, StartDate, EndDate, LeaveTime, Reason) VALUES (@EmployeeID, @LeaveType, @StartDate, @EndDate, @LeaveTime, @Reason)";
                SqlCommand cmdInsert = new SqlCommand(insertQuery, conn);

                cmdInsert.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmdInsert.Parameters.AddWithValue("@LeaveType", leaveType);
                cmdInsert.Parameters.AddWithValue("@StartDate", startDate);
                cmdInsert.Parameters.AddWithValue("@EndDate", endDate);
                cmdInsert.Parameters.AddWithValue("@LeaveTime", leaveTime);
                cmdInsert.Parameters.AddWithValue("@Reason", reason);

                cmdInsert.ExecuteNonQuery();
                MessageBox.Show("Leave applied successfully!");
                this.Close();
            }
        }

        private void dtpLeaveTime_ValueChanged(object sender, EventArgs e)
        {
          

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
 }


