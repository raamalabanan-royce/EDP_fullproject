using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace MalabananEcyorBSIT2A
{
    public partial class frmLogin : Form
    {
        myDatabase db = new myDatabase();

        string[,] userCredential =
        {
            {"admin", "cashier"},   // username
            {"admin", "password"},  // password
            {"Royce Malabanan", "Ecyor Malabanan"}, // fullname
            {"Admin Department", "Staff Department"}
        };

        public frmLogin()
        {
            if (db.TestConnection() == true)
            {
                MessageBox.Show("Connected to Database");
            }
            else
            {
                MessageBox.Show("Database Connection Failed");
            }
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e) { }

        public void ResetForm()
        {
            textBox1.Clear();
            tbPassword.Clear();
            if (db.TestConnection() == true)
            {
                MessageBox.Show("Connected to Database");
            }
            else
            {
                MessageBox.Show("Database Connection Failed");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please enter username.", "Username Required.");
                textBox1.Focus();
            }
            else if (tbPassword.Text == "")
            {
                MessageBox.Show("Please enter password.", "Password Required");
                tbPassword.Focus();
            }
            else
            {
                string query = "SELECT * FROM tbllogincredentials WHERE user_username = @username AND user_password = @password;";
                DataTable dt = db.ExecuteReturnQuery(query,
                    new MySqlParameter("@username", textBox1.Text),
                    new MySqlParameter("@password", tbPassword.Text)
                );

                if (dt.Rows.Count == 1)
                {
                    frmHome frm = new frmHome(textBox1.Text, this);
                    this.Hide();
                    frm.Show();
                }
                else
                {
                    bool isFound = false;
                    for (int i = 0; i < userCredential.GetLength(1); i++)
                    {
                        if (userCredential[0, i] == textBox1.Text &&
                            userCredential[1, i] == tbPassword.Text)
                        {
                            isFound = true;
                            break;
                        }
                    }

                    if (isFound)
                    {
                        frmHome frm = new frmHome(textBox1.Text, this);
                        this.Hide();
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username / password");
                        tbPassword.Clear();
                        tbPassword.Focus();
                    }
                }
            }
        }

        private void tbPassword_TextChanged(object sender, EventArgs e) { }
    }
}