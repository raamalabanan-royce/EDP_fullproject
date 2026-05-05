namespace MalabananEcyorBSIT2A
{
    partial class frmHome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnStoreStatus = new System.Windows.Forms.Button();
            this.btnPricebook = new System.Windows.Forms.Button();
            this.btnVendors = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnTimeClock = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(350, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(300, 60);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRegister
            // 
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnRegister.Location = new System.Drawing.Point(50, 100);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(280, 180);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "Register";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnStoreStatus
            // 
            this.btnStoreStatus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnStoreStatus.Location = new System.Drawing.Point(360, 100);
            this.btnStoreStatus.Name = "btnStoreStatus";
            this.btnStoreStatus.Size = new System.Drawing.Size(280, 180);
            this.btnStoreStatus.TabIndex = 2;
            this.btnStoreStatus.Text = "Store Status";
            this.btnStoreStatus.Click += new System.EventHandler(this.btnStoreStatus_Click);
            // 
            // btnPricebook
            // 
            this.btnPricebook.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPricebook.Location = new System.Drawing.Point(670, 100);
            this.btnPricebook.Name = "btnPricebook";
            this.btnPricebook.Size = new System.Drawing.Size(280, 180);
            this.btnPricebook.TabIndex = 3;
            this.btnPricebook.Text = "Pricebook";
            this.btnPricebook.Click += new System.EventHandler(this.btnPricebook_Click);
            // 
            // btnVendors
            // 
            this.btnVendors.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnVendors.Location = new System.Drawing.Point(50, 310);
            this.btnVendors.Name = "btnVendors";
            this.btnVendors.Size = new System.Drawing.Size(280, 180);
            this.btnVendors.TabIndex = 4;
            this.btnVendors.Text = "Vendors";
            this.btnVendors.Click += new System.EventHandler(this.btnVendors_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnUsers.Location = new System.Drawing.Point(360, 310);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(280, 180);
            this.btnUsers.TabIndex = 5;
            this.btnUsers.Text = "Users";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnTimeClock
            // 
            this.btnTimeClock.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnTimeClock.Location = new System.Drawing.Point(670, 310);
            this.btnTimeClock.Name = "btnTimeClock";
            this.btnTimeClock.Size = new System.Drawing.Size(280, 180);
            this.btnTimeClock.TabIndex = 6;
            this.btnTimeClock.Text = "Time Clock";
            this.btnTimeClock.Click += new System.EventHandler(this.btnTimeClock_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(50, 520);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 40);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "← Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblUser.Location = new System.Drawing.Point(165, 523);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(300, 40);
            this.lblUser.TabIndex = 8;
            this.lblUser.Text = "Hi, User";
            // 
            // frmHome
            // 
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnStoreStatus);
            this.Controls.Add(this.btnPricebook);
            this.Controls.Add(this.btnVendors);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.btnTimeClock);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblUser);
            this.Name = "frmHome";
            this.Text = "frmHome";
            this.ResumeLayout(false);
            //
            // windowClosed
            //
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmHome_FormClosing);

        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnStoreStatus;
        private System.Windows.Forms.Button btnPricebook;
        private System.Windows.Forms.Button btnVendors;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnTimeClock;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblUser;
    }
}