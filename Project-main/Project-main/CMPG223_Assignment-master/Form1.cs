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

namespace CMPG223_Assignment
{
    public partial class SignInForm : Form
    {
        string Username = "";
        string Password = "";
        public SignInForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            lbl_Incorrect_Info.Visible = false;
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            //make this read usernames and passwords from a database
            if (txt_Username.Text == "De-Clercq")
            {
                Username = "Give me Entry";
            }

            else
            {
                Username = "Deny me";
            }

            if(txt_Password.Text == "Hakker123!@#")
            {
                Password = "Correct";
            }

            else
            {
                Password = "Incorrect";
            }



            //Go to new screen for users only

            if (Username == "Give me Entry" && Password == "Correct")
            {
                txt_Password.Clear();
                txt_Username.Clear();

                Form2 UserForm = new Form2();

                this.Hide();
                UserForm.Show();
               
            }

            //if field is icorrect
            else if (Username == "Deny Me" || Password == "Incorrect")
            {
                lbl_Incorrect_Info.Visible = true;
                txt_Password.Clear();
                txt_Username.Clear();
            }

           
        }

        private void txt_Username_TextChanged(object sender, EventArgs e)
        {
            lbl_Incorrect_Info.Visible = false;
        }

        private void txt_Password_TextChanged(object sender, EventArgs e)
        {
            lbl_Incorrect_Info.Visible = false;
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {

        }
    }
}
