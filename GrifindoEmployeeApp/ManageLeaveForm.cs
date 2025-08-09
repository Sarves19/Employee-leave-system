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
    public partial class ManageLeaveForm : Form
    {
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

       public ManageLeaveForm()
            {
                InitializeComponent();
                LoadLeaveRequests();
                cmbStatus.Items.AddRange(new string[] { "Pending", "Approved", "Rejected" });
           
        }

      
        private void LoadLeaveRequests()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT LeaveID, EmployeeID, LeaveType, StartDate, EndDate, Status FROM LeaveApplication";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLeaveRequests.DataSource = dt;
            }
        }


        private void btnReject_Click(object sender, EventArgs e)
        {
            UpdateStatus("Rejected");
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvLeaveRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a leave request.");
                return;
            }

            int leaveID = Convert.ToInt32(dgvLeaveRequests.SelectedRows[0].Cells["LeaveID"].Value);
            ApproveLeave(leaveID);
            LoadLeaveRequests();

        }

        private void ApproveLeave(int leaveID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT EmployeeID, LeaveType, LeaveTime FROM LeaveApplication WHERE LeaveID = @LeaveID";
                SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
                selectCmd.Parameters.AddWithValue("@LeaveID", leaveID);

                SqlDataReader reader = selectCmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Leave not found.");
                    return;
                }

                int empId = (int)reader["EmployeeID"];
                string leaveTypeRaw = reader["LeaveType"].ToString().Trim();
                string leaveType = leaveTypeRaw.ToLower();
                TimeSpan? leaveTime = reader["LeaveTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)reader["LeaveTime"];
                reader.Close();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Step 1: Update Leave Status
                    string updateLeaveStatus = "UPDATE LeaveApplication SET Status = 'Approved' WHERE LeaveID = @LeaveID";
                    SqlCommand cmd1 = new SqlCommand(updateLeaveStatus, conn, transaction);
                    cmd1.Parameters.AddWithValue("@LeaveID", leaveID);
                    cmd1.ExecuteNonQuery();

                    // Step 2: Update Leave Counters
                    string updateLeaveQuery = "";
                    SqlCommand cmd2 = new SqlCommand();
                    cmd2.Connection = conn;
                    cmd2.Transaction = transaction;

                    if (leaveType.Contains("annual"))
                    {
                        updateLeaveQuery = @"
                        UPDATE Employee
                        SET 
                            AnnualLeavesUsed = AnnualLeavesUsed + 1,
                            AnnualLeavesLeft = 14 - (AnnualLeavesUsed + 1)
                        WHERE EmployeeID = @EmpID";
                    }
                    else if (leaveType.Contains("casual"))
                    {
                        updateLeaveQuery = @"
                        UPDATE Employee
                        SET 
                            CasualLeavesUsed = CasualLeavesUsed + 1,
                            CasualLeavesLeft = 6 - (CasualLeavesUsed + 1)
                        WHERE EmployeeID = @EmpID";
                    }
                    else if (leaveType.Contains("short"))
                    {
                        if (leaveTime.HasValue && leaveTime.Value.TotalMinutes <= 90)
                        {
                            updateLeaveQuery = @"
                            UPDATE Employee
                            SET 
                                ShortLeavesUsed = ShortLeavesUsed + 1,
                                ShortLeavesLeft = ShortLeavesLeft - 1
                            WHERE EmployeeID = @EmpID";
                        }
                        else
                        {
                            MessageBox.Show("Short Leave exceeds 1.5 hours. Rejected.");
                            transaction.Rollback();
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Unknown leave type: '{leaveTypeRaw}'.");
                        transaction.Rollback();
                        return;
                    }

                    cmd2.CommandText = updateLeaveQuery;
                    cmd2.Parameters.AddWithValue("@EmpID", empId);
                    int affected = cmd2.ExecuteNonQuery();
                    MessageBox.Show("Leave updated successfully. Rows affected: " + affected);

                    // Step 3: Fetch Leave Balances
                    string fetchBalanceQuery = @"
                    SELECT AnnualLeavesLeft, CasualLeavesLeft, ShortLeavesLeft 
                    FROM Employee WHERE EmployeeID = @EmpID";
                    SqlCommand cmd3 = new SqlCommand(fetchBalanceQuery, conn, transaction);
                    cmd3.Parameters.AddWithValue("@EmpID", empId);

                    SqlDataReader balReader = cmd3.ExecuteReader();
                    if (balReader.Read())
                    {
                        string message = "";
                        if (leaveType.Contains("annual"))
                            message = $"Employee have {balReader["AnnualLeavesLeft"]} annual leaves remaining.";
                        else if (leaveType.Contains("casual"))
                            message = $"Employee have {balReader["CasualLeavesLeft"]} casual leaves remaining.";
                        else if (leaveType.Contains("short"))
                            message = $"Employee have {balReader["ShortLeavesLeft"]} short leaves remaining.";

                        MessageBox.Show(message);
                    }
                    balReader.Close();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRequestID.Text)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM LeaveApplication WHERE LeaveID = @LeaveID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@LeaveID", Convert.ToInt32(txtRequestID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Leave request deleted.");
                LoadLeaveRequests();
            }
        }
        

        private void dgvLeaveRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLeaveRequests.Rows[e.RowIndex];
                txtRequestID.Text = row.Cells["LeaveID"].Value.ToString();
                int empId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
                txtEmployeeName.Text = GetEmployeeName(empId);
                txtLeaveType.Text = row.Cells["LeaveType"].Value.ToString();
                cmbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
        private string GetEmployeeName(int empId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT FullName FROM Employee WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", empId);
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Unknown";
            }
        }
        private void UpdateStatus(string newStatus)
        {
            if (string.IsNullOrEmpty(txtRequestID.Text)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE LeaveApplication SET Status = @Status WHERE LeaveID = @LeaveID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@LeaveID", Convert.ToInt32(txtRequestID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Leave has been {newStatus}.");
                LoadLeaveRequests();
            }
        }

        private void ManageLeaveForm_Load(object sender, EventArgs e)
        {
            dgvLeaveRequests.CellClick += dgvLeaveRequests_CellContentClick;

        }
    }
}
