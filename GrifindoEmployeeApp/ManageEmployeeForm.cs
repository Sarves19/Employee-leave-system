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
        public partial class ManageEmployeeForm : Form
        {
            private string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True";

            public ManageEmployeeForm()
            {
                InitializeComponent();
            }

            private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                    txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                    txtFullName.Text = row.Cells["FullName"].Value.ToString();
                    txtPassword.Text = row.Cells["Password"].Value.ToString();
                }
            }

            private void ManageEmployeeForm_Load(object sender, EventArgs e)
            {
                LoadEmployees();
            }

            private void LoadEmployees()
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Employee";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvEmployees.DataSource = dt;
                }
            }
            private void btnAdd_Click(object sender, EventArgs e)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Employee (EmployeeID, FullName, Password) VALUES (@EmployeeID, @FullName, @Password)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", int.Parse(txtEmployeeID.Text));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Employee added successfully!");
                    LoadEmployees();
                    ClearFields();
                }
            }

            private void btnUpdate_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
                {
                    MessageBox.Show("Select an employee to update.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Employee SET FullName = @FullName, Password = @Password WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", int.Parse(txtEmployeeID.Text));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Employee updated successfully!");
                    LoadEmployees();
                    ClearFields();
                }
            }

            private void ClearFields()
            {
                txtEmployeeID.Clear();
                txtFullName.Clear();
                txtPassword.Clear();
            }

            private void btnDelete_Click(object sender, EventArgs e)
            {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Select an employee to delete.");
                return;
            }

            int employeeID = int.Parse(txtEmployeeID.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // First delete from LeaveApplication
                string deleteLeaves = "DELETE FROM LeaveApplication WHERE EmployeeID = @EmployeeID";
                SqlCommand cmdLeaves = new SqlCommand(deleteLeaves, conn);
                cmdLeaves.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmdLeaves.ExecuteNonQuery();

                // Then delete from Employee
                string deleteEmployee = "DELETE FROM Employee WHERE EmployeeID = @EmployeeID";
                SqlCommand cmdEmp = new SqlCommand(deleteEmployee, conn);
                cmdEmp.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmdEmp.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Employee and related leaves deleted successfully!");
                LoadEmployees();
                ClearFields();
            }
        }
        }
    }

