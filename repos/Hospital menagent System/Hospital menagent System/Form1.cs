using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_menagent_System
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void clrBtn_Click(object sender, EventArgs e)
        {
            Admin.Text = " ";
            password.Text = " ";
        }

        private void crossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (Admin.Text == "" && password.Text == "")

        }
        MessageBox.Show("Missing Password");
    }
    else if (Admin.Text== "Admin" && "Password")

      {
        Home obj = new Home();
    obj.Show();
        this.Hide();
    }
    else
    {
    MessageBox.show("please Enter The Correct Username And Password");
        }


}
