using System;
using System.Windows.Forms;

namespace MalabananEcyorBSIT2A
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e) { }
        private void btnStoreStatus_Click(object sender, EventArgs e) { }
        private void btnPricebook_Click(object sender, EventArgs e) { }
        private void btnVendors_Click(object sender, EventArgs e) { }
        private void btnUsers_Click(object sender, EventArgs e) { }
        private void btnTimeClock_Click(object sender, EventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin frm = new frmLogin();
            frm.Show();
        }
    }
}