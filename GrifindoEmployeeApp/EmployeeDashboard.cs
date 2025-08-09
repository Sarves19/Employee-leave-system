using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;



namespace GrifindoEmployeeApp
{
    public partial class EmployeeDashboard : Form
    {
        int employeeID;
        string fullName;

        public EmployeeDashboard(int id, string name)
        {
            InitializeComponent();
            employeeID = id;
            fullName = name;

            lblWelcome.Text = $"Welcome, {fullName}";
            // You can now use employeeID for DB operations

        }

        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnViewStatus_Click(object sender, EventArgs e)
        {
            LeaveStatusForm statusForm = new LeaveStatusForm(employeeID);
            statusForm.ShowDialog();
        }

        private void btnDeleteLeave_Click(object sender, EventArgs e)
        {
            DeleteLeaveForm deleteForm = new DeleteLeaveForm(employeeID);
            deleteForm.ShowDialog();
        }

        private void btnRemaining_Click(object sender, EventArgs e)
        {
            RemainingLeaveForm remainingForm = new RemainingLeaveForm(employeeID);
            remainingForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Confirmation dialog for the vibes
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide(); // Hide the dashboard
                Form1 loginForm = new Form1(); // Bring back the login form
                loginForm.Show();
            }
        }

        private void btnApplyLeave_Click(object sender, EventArgs e)
        {
            ApplyLeaveForm applyForm = new ApplyLeaveForm(employeeID);
            applyForm.ShowDialog();
        }
    }
}
