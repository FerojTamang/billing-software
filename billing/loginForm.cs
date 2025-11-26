using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace billing
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //logic for log in , condtional logic wihtout using database 

            if (txtUser.Text == "Admin" && txtPassword.Text == "Admin")
            {
                this.Hide();
                Form1 frm = new Form1();
                //logic to display username in tala user name = guest wala ma 
                frm.guestName.Text = txtUser.Text;
                frm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid user name or password");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            //yo chai dailog box aauxa after clicking exit 

            DialogResult res = MessageBox.Show("Are you sure you want to exit?", "Confrim Exit", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {

                this.Close();

            }
            else return;

        }
    }
}
