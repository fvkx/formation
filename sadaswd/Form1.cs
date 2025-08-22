using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sadaswd
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Username_Click(object sender, EventArgs e)
        {

        }

        private void LogBtn_Click(object sender, EventArgs e)
        {
            string inputUser = usertxt.Text;
            string inputPass = passtxt.Text;

            int verifiedAccess = Authenticate(inputUser, inputPass);

            if (verifiedAccess == 1)
            {
                
                this.Hide(); 
                Form2 form2 = new Form2(); 
                form2.ShowDialog();        
                this.Show(); 
            }
            else
            {
                MessageBox.Show("Login failed. Try again!", "Log-in", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void passtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void usertxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private int Authenticate(string username, string password)
        {
            string defaultUser = "admin";
            string defaultPass = "password";

            if (username == defaultUser && password == defaultPass)
            {
                return 1; 
            }
            else
            {
                return 0; 
            }
        }

    
        private bool TextBox_Validation()
        {
            int passLength = passtxt.TextLength;
            int userLength = usertxt.TextLength;

            if (passLength >= 4 && userLength >= 4)
            {
                return true; 
            }
            else
            {
                return false;
            }
        }
    }
}
