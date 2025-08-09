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
    public partial class DeleteLeaveForm : Form
    {
        private int employeeID;
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

        public DeleteLeaveForm(int empId)
        {
            InitializeComponent();
            employeeID = empId;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int leaveID = int.Parse(txtLeaveRequestID.Text.Trim());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Only allow delete if status is Pending
                string query = "DELETE FROM LeaveApplication WHERE LeaveID = @LeaveID AND EmployeeID = @EmployeeID AND Status = 'Pending'";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@LeaveID", leaveID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Leave application deleted successfully.");
                }
                else
                {
                    MessageBox.Show("Cannot delete. Leave may already be approved/rejected or does not exist.");
                }
            }
        }

        private void DeleteLeaveForm_Load(object sender, EventArgs e)
        {

        }
    }

}

