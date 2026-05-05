using System;
using System.Windows.Forms;

namespace MalabananEcyorBSIT2A
{
    public partial class frmHome : Form
    {
        private frmLogin _loginForm;
        private bool _isLoggingOut = false;

        public frmHome(string username = "User", frmLogin loginForm = null)
        {
            InitializeComponent();
            lblUser.Text = "Hi, " + username;
            _loginForm = loginForm;
        }

        private void btnRegister_Click(object sender, EventArgs e) { }
        private void btnStoreStatus_Click(object sender, EventArgs e) { }
        private void btnPricebook_Click(object sender, EventArgs e) { }
        private void btnVendors_Click(object sender, EventArgs e) { }
        private void btnUsers_Click(object sender, EventArgs e) { }
        private void btnTimeClock_Click(object sender, EventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            this.Close();
            _loginForm.ResetForm();
            _loginForm.Show();
        }
        private void frmHome_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isLoggingOut)
            {
                Application.Exit();
            }
        }
    }
}