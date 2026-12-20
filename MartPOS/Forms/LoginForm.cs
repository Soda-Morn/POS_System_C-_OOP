using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MartPOS
{
    public partial class LoginForm : Form
    {
        private Shop shop;
        private User _loggedUser = null;

        // Program.cs reads this after login is OK
        public User LoggedUser
        {
            get { return _loggedUser; }
        }

        public LoginForm(Shop s)
        {
            InitializeComponent();
            shop = s;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblBrand.Text = shop.ShopName;
            lblLogo.Image = Theme.Icon(Theme.IconShop, Theme.Navy, 30);
            Theme.MakeRound(lblLogo);
            Theme.MakeCard(pnlUser);
            Theme.MakeCard(pnlPass);
            Theme.DarkButton(btnLogin);
            ActiveControl = txtUsername;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                lblError.Text = "Please enter username and password.";
                return;
            }

            User u = shop.Login(txtUsername.Text, txtPassword.Text);
            if (u == null)
            {
                lblError.Text = "Username or password is not correct.";
                txtPassword.Text = "";
                txtPassword.Focus();
                return;
            }

            _loggedUser = u;
            DialogResult = DialogResult.OK;
            Close();
        }

        // Clear the red text when the user types again
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = "";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = "";
        }
    }
}
