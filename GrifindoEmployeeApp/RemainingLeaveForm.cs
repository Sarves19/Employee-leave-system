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
    public partial class RemainingLeaveForm : Form
    {
        private int employeeID;
        private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

        public RemainingLeaveForm(int empId)
        {
            InitializeComponent();
            employeeID = empId;
            
        }

        private void LoadBalances()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT AnnualLeavesLeft, CasualLeavesLeft, ShortLeavesLeft FROM Employee WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtAnnualLeave.Text = reader["AnnualLeavesLeft"].ToString();
                    txtCasualLeave.Text = reader["CasualLeavesLeft"].ToString();
                    txtSickLeave.Text = reader["ShortLeavesLeft"].ToString();
                }
                reader.Close();
            }
        }
   
        private void btnLoadRemaining_Click(object sender, EventArgs e)
        {
                LoadBalances();
           
        }

        private void txtCasualLeave_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RemainingLeaveForm_Load(object sender, EventArgs e)
        {

        }
    }
}
