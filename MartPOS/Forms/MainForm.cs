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
    public partial class MainForm : Form
    {
        private Shop shop;  // the same Shop object for every page
        private User user;  // the user who logged in (Admin or Cashier)
        private bool _isLogout = false;

        // Program.cs checks this: true = show Login again, false = close the app
        public bool IsLogout
        {
            get { return _isLogout; }
        }

        public MainForm(Shop s, User loginUser)
        {
            InitializeComponent();
            shop = s;
            user = loginUser;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Logo and top bar
            lblLogo.Image = Theme.Icon(Theme.IconShop, Color.White, 24);
            Theme.MakeRound(lblLogo);
            lblShopName.Text = shop.ShopName;
            lblStoreIcon.Image = Theme.Icon(Theme.IconShop, Theme.Text, 18);
            lblStore.Text = shop.ShopName + " - Phnom Penh";
            Theme.MakeCard(pnlStore);
            Theme.MakeCard(lblOpen);
            Theme.MakeCard(pnlDateBox);
            Theme.MakeCard(pnlUserBox);
            lblDateIcon.Image = Theme.Icon(Theme.IconCalendar, Theme.Text, 18);

            // Who is using the app
            lblUserName.Text = user.Name;
            lblUserRole.Text = user.GetRole();
            lblAvatar.Text = user.Name.Substring(0, 1).ToUpper();
            Theme.MakeRound(lblAvatar);
            lblShift.Text = DateTime.Now.ToString("hh:mm tt");

            // Round corners for the menu buttons
            Button[] menu = { btnDashboard, btnSell, btnProducts, btnCustomers, btnSales, btnLogout };
            foreach (Button b in menu)
            {
                Theme.MakeRound(b);
            }
            btnLogout.Image = Theme.Icon(Theme.IconLogout, Theme.Red, 20);
            ShowDate();
            timerClock.Start();

            // Admin sees the dashboard first, cashier goes to selling
            if (user is Admin)
            {
                ShowDashboard();
            }
            else
            {
                ShowSell();
            }
        }

        private void ShowDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  -  hh:mm tt");
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            ShowDate();
        }

        // Put a page (UserControl) inside the content panel
        private void ShowPage(UserControl page, Button menuButton)
        {
            if (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose(); // remove the old page
            }
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            SetActiveMenu(menuButton);
        }

        // The clicked menu becomes dark, the others are white
        private void SetActiveMenu(Button menuButton)
        {
            Button[] menu = { btnDashboard, btnSell, btnProducts, btnCustomers, btnSales };
            foreach (Button b in menu)
            {
                b.BackColor = Color.White;
                b.ForeColor = Color.FromArgb(55, 65, 81);
                b.FlatAppearance.MouseOverBackColor = Theme.Back;
                b.Image = Theme.Icon(b.Tag.ToString(), Color.FromArgb(55, 65, 81), 20);
            }
            menuButton.BackColor = Theme.Navy;
            menuButton.ForeColor = Color.White;
            menuButton.FlatAppearance.MouseOverBackColor = Theme.Navy;
            menuButton.Image = Theme.Icon(menuButton.Tag.ToString(), Color.White, 20);
        }

        // Public methods, so other pages can open a page too
        public void ShowDashboard()
        {
            ShowPage(new DashboardPage(shop, this), btnDashboard);
        }

        public void ShowSell()
        {
            ShowPage(new SellPage(shop, user), btnSell);
        }

        public void ShowProducts()
        {
            ShowPage(new ProductsPage(shop, user), btnProducts);
        }

        public void ShowCustomers()
        {
            ShowPage(new CustomersPage(shop, user), btnCustomers);
        }

        public void ShowSales()
        {
            ShowPage(new SalesPage(shop, user), btnSales);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            ShowSell();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowProducts();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            ShowCustomers();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            ShowSales();
        }

        // Logout: close this window and go back to the Login form
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                _isLogout = true;
                Close();
            }
        }
    }
}
