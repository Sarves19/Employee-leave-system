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
    public partial class AdminDashboard : Form
    {
        int adminID;
        string adminName;
        public AdminDashboard(int id, string name)
        {
            InitializeComponent();
            adminID = id;
            adminName = name;

            // Show welcome message on a label
            lblAdminWelcome.Text = $"Hello Welcome {adminName}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
         
        }

        private void button4_Click(object sender, EventArgs e)
        {
             
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
        }

        private void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReports_Click(object sender, EventArgs e)
        { 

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

        private void button2_Click_1(object sender, EventArgs e)
        {

            ManageLeaveForm leaveForm = new ManageLeaveForm();
            leaveForm.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ManageEmployeeForm empForm = new ManageEmployeeForm();
            empForm.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ViewLeaveForm viewForm = new ViewLeaveForm();
            viewForm.ShowDialog();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ViewLeaveBalanceForm balanceForm = new ViewLeaveBalanceForm();
            balanceForm.ShowDialog();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
    }
}
