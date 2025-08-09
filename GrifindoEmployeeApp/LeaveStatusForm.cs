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
        public partial class LeaveStatusForm : Form
        {
            private int employeeID;
            private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

            public LeaveStatusForm(int empId)
            {
                InitializeComponent();
                employeeID = empId;
                LoadLeaves();
            }

        private void LoadLeaves()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT LeaveType, StartDate, EndDate, LeaveTime, Reason, Status FROM LeaveApplication WHERE EmployeeID = @EmployeeID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@EmployeeID", employeeID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLeaveStatus.DataSource = dt;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {

            }

            private void btnClose_Click(object sender, EventArgs e)
            {
                 this.Close();
        }
        }
    }
