using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace GrifindoEmployeeApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem?.ToString();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a user role.");
                return;
            }

            string connectionString = "Data Source=SARVES\\SQLEXPRESS;Initial Catalog=GrifindoLeaveDB1;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "";

                if (role == "Employee")
                {
                    query = "SELECT * FROM Employee WHERE FullName = @username AND Password = @password";
                }
                else if (role == "Admin")
                {
                    query = "SELECT * FROM Admin WHERE Username = @username AND Password = @password";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    MessageBox.Show($"{role} login successful!");

                    while (reader.Read()) // ✅ Move to the first row
                    {
                        if (role == "Employee")
                        {
                            int employeeID = reader.GetInt32(0);     // adjust index if needed
                            string fullName = reader.GetString(1);   // adjust index if needed

                            EmployeeDashboard empForm = new EmployeeDashboard(employeeID, fullName);
                            empForm.Show();
                            this.Hide();
                        }

                        else if (role == "Admin")
                        {
                            int adminID = reader.GetInt32(0);
                            string fullName = reader.GetString(1);

                            AdminDashboard adminForm = new AdminDashboard(adminID, fullName);
                            adminForm.Show();
                            this.Hide();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Invalid credentials. Try again.");
                }


                reader.Close();
            }

        }
    }
}
