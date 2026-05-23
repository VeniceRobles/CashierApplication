using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        Cashier cashier;
        public frmLoginAccount()
        {
            InitializeComponent();

            cashier = new Cashier("Venice Robles", "robles.281531", "password123", "Finance");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (cashier.validateLogin(username, password))
            {
                MessageBox.Show("Welcome " + cashier.getFullName() + " of " + cashier.getDepartment());

                frmPurchaseDiscountItem purchaseForm = new frmPurchaseDiscountItem();
                purchaseForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }
    }
}
