using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MalabananEcyorBSIT2A
{
    public partial class Form1 : Form
    {
        string[,] userCredentials = {
            {"a", "a"},
            {"b", "b"}
        };

        myDatabase db = new myDatabase();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string inputUser = tbUsername.Text.Trim();
            string inputPass = tbPassword.Text.Trim();

            if (string.IsNullOrEmpty(inputUser) || string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("Please fill in both fields.");
                return;
            }
            else
            {
                string query = "SELECT * FROM tbllogincredentials WHERE user_username = @username AND user_password = @password;";
                DataTable dt = db.ExecuteReturnQuery(query,
                    new MySqlParameter("@username", tbUsername.Text),
                    new MySqlParameter("@password", tbPassword.Text)
                );

                if (dt.Rows.Count == 1)
                {
                    frmHome frm = new frmHome();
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

        public void ClearLoginFields()
        {
            tbUsername.Clear();
            tbPassword.Clear();
            tbUsername.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (db.TestConnection() == true)
            {
                MessageBox.Show("Connected to Database");
            }
            else
            {
                MessageBox.Show("Database Connection Failed");
            }
        }
    }
}