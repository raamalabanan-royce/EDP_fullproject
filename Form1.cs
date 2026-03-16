using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MalabananEcyorBSIT2A
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        string[,] userCredential =
        {
            {"admin", "cashier" },//username
            {"admin", "password"},//password
            {"Royce Malabanan", "Ecyor Malabanan" },//fullname
            {"Admin Deoartment", "Staff Department" }
        };



        private void frmLogin_Load(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (tbUsername.Text == "")
            {
                MessageBox.Show("Please enter username.", "Username Required.");
                tbUsername.Focus();
            }
            else if (tbPassword.Text == "")
            {
                MessageBox.Show("Please enter password.", "Password Required");
                tbPassword.Focus();
            }
            else
                for (int i = 0; i < userCredential.Length; i++)
                {
                    if (userCredential[0, i] == tbUsername.Text)
                    {
                        if (userCredential[1, i] == tbPassword.Text)
                        {
                            MessageBox.Show("Welcome " + userCredential[2, i] + "from" + userCredential[3, 1]);
                            frmHome frm = new frmHome();
                            this.Hide();
                            frm.Show();
                            break;


                        }
                    }
                    else {
                        MessageBox.Show{ "Invalid username / password"};

                    }

                    }
                }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
