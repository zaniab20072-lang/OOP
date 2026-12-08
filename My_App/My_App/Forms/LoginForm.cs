using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_App.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.ApplyMenu(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text == "Zainab" && txtPassword.Text == "2007")
            {
                MessageBox.Show("Welcome back, Madam! Aap ki mehfil aap ka intezar kar rahi hai. 🎉");
                this.Hide();
                OrganizerForm menu = new OrganizerForm();
                menu.ShowDialog();
                this.Close();

            }
            else
            {
                MessageBox.Show("Access Denied! 🚫 Please Try Again.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
