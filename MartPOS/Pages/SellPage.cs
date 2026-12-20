using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MartPOS
{
    // Sell page: products on the left, order summary on the right
    public partial class SellPage : UserControl
    {
        private Shop shop;
        private User user;
        private Cart cart = new Cart();
        private string category = "All";
        private List<ProductCard> cards = new List<ProductCard>();
        private int cardWidth = 0;
        private List<Customer> customerList = new List<Customer>(); // same order as cboCustomer (after "Walk-in")

        public SellPage(Shop s, User loginUser)
        {
            InitializeComponent();
            shop = s;
            user = loginUser;
        }

        private void SellPage_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlCart);
            Theme.MakeCard(pnlSearch);
            Theme.MakeCard(pnlCustomerBox);
            Theme.MakeCard(pnlDiscountBox);
            Theme.WhiteButton(btnRefresh);
            Theme.WhiteButton(btnClear);
            Theme.DarkButton(btnPay);
            Theme.DarkButton(btnNewCustomer);
            lblSearchIcon.Image = Theme.Icon(Theme.IconSearch, Theme.Gray, 18);
            btnRefresh.Image = Theme.Icon(Theme.IconRefresh, Theme.Text, 16);
            btnNewCustomer.Image = Theme.Icon(Theme.IconAdd, Color.White, 14);
            btnPay.Image = Theme.Icon(Theme.IconCheck, Color.White, 16);
            lblTaxText.Text = "VAT (" + (shop.TaxRate * 100) + "%)";

            // Category buttons: Tag = category name
            Button[] catButtons = { btnAll, btnDrinks, btnSnacks, btnFood, btnHousehold, btnPersonal };
            foreach (Button b in catButtons)
            {
                b.Text = b.Tag.ToString() + "   " + shop.CountInCategory(b.Tag.ToString());
                Theme.MakeRound(b);
            }

            LoadCustomers("");
            ShowProducts();
            ShowCart();
            ActiveControl = txtSearch;
        }

        // ---------------- Products (left side) ----------------
        private void ShowProducts()
        {
            flpProducts.SuspendLayout();
            foreach (Control c in flpProducts.Controls)
            {
                c.Dispose();
            }
            flpProducts.Controls.Clear();
            cards.Clear();

            List<Product> list = shop.SearchProducts(txtSearch.Text, category);
            foreach (Product p in list)
            {
                ProductCard card = new ProductCard();
                card.ShowProduct(p, cart.GetQty(p.ProductId));
                card.AddClick += Card_AddClick; // listen to the event of the card
                flpProducts.Controls.Add(card);
                cards.Add(card);
            }

            if (list.Count == 0)
            {
                Label lbl = new Label();
                lbl.Text = "No product found. Try another name or barcode.";
                lbl.ForeColor = Theme.Gray;
                lbl.Font = new Font("Segoe UI", 10.5F);
                lbl.AutoSize = true;
                lbl.Margin = new Padding(4, 20, 0, 0);
                flpProducts.Controls.Add(lbl);
            }
            flpProducts.ResumeLayout();
            ResizeCards();
            ShowCategoryButtons();
        }

        // Make the cards fill the whole row (3, 4, 5 ... cards in one row)
        private void ResizeCards()
        {
            if (cards.Count == 0)
            {
                return;
            }
            if (cardWidth == 0)
            {
                cardWidth = cards[0].Width; // the normal width from the designer
            }
            int margin = cards[0].Margin.Right;
            int minWidth = cardWidth - cardWidth / 8; // a card can be a little smaller than normal
            int space = flpProducts.ClientSize.Width - 4;
            if (flpProducts.VerticalScroll.Visible == false)
            {
                space = space - SystemInformation.VerticalScrollBarWidth; // keep a place for the scroll bar
            }
            int cols = space / (minWidth + margin);
            if (cols < 1)
            {
                cols = 1;
            }
            int w = space / cols - margin;

            flpProducts.SuspendLayout();
            foreach (ProductCard card in cards)
            {
                if (card.Width != w)
                {
                    card.Width = w;
                    card.RedrawImage();
                }
            }
            flpProducts.ResumeLayout();
        }

        private void flpProducts_Resize(object sender, EventArgs e)
        {
            ResizeCards();
        }

        // Update the buttons on the cards (Add to Cart / Add More)
        private void RefreshCards()
        {
            foreach (ProductCard card in cards)
            {
                card.ShowProduct(card.Product, cart.GetQty(card.Product.ProductId));
            }
        }

        private void ShowCategoryButtons()
        {
            Button[] catButtons = { btnAll, btnDrinks, btnSnacks, btnFood, btnHousehold, btnPersonal };
            foreach (Button b in catButtons)
            {
                if (b.Tag.ToString() == category)
                {
                    b.BackColor = Theme.Navy;
                    b.ForeColor = Color.White;
                    b.FlatAppearance.MouseOverBackColor = Theme.Navy;
                }
                else
                {
                    b.BackColor = Color.White;
                    b.ForeColor = Theme.Text;
                    b.FlatAppearance.MouseOverBackColor = Theme.Soft;
                }
            }
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            category = b.Tag.ToString();
            ShowProducts();
        }

        private void Card_AddClick(object sender, EventArgs e)
        {
            ProductCard card = (ProductCard)sender;
            AddToCart(card.Product);
        }

        private void AddToCart(Product p)
        {
            if (cart.AddProduct(p) == false)
            {
                if (p.CanSell() == false)
                {
                    MessageBox.Show(p.Name + " is " + p.GetStatus().ToLower() + ". We can not sell it.", "Add to Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("We only have " + p.Stock + " of " + p.Name + " in stock.", "Add to Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }
            RefreshCards();
            ShowCart();
        }

        // ---------------- Search and barcode ----------------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            lblHint.Visible = txtSearch.Text == "";
            ShowProducts();
        }

        // Scanner types the barcode and presses Enter
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }
            e.SuppressKeyPress = true;
            Product p = shop.FindByBarcode(txtSearch.Text);
            if (p != null)
            {
                AddToCart(p);
                txtSearch.Text = "";
            }
            else if (cards.Count == 1)
            {
                // Only one product found by name: add it
                AddToCart(cards[0].Product);
                txtSearch.Text = "";
            }
        }

        private void lblHint_Click(object sender, EventArgs e)
        {
            txtSearch.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            category = "All";
            txtSearch.Text = "";
            ShowProducts();
            txtSearch.Focus();
        }

        // ---------------- Customer ----------------
        private void LoadCustomers(string selectId)
        {
            cboCustomer.Items.Clear();
            customerList.Clear();
            cboCustomer.Items.Add("Walk-in Customer");
            int selectIndex = 0;
            foreach (Customer c in shop.Customers)
            {
                customerList.Add(c);
                cboCustomer.Items.Add(c.Name + "  (" + c.GetLevel() + " - " + c.Phone + ")");
                if (c.CustomerId == selectId)
                {
                    selectIndex = cboCustomer.Items.Count - 1;
                }
            }
            cboCustomer.SelectedIndex = selectIndex;
        }

        // null = walk-in customer
        private Customer GetCustomer()
        {
            if (cboCustomer.SelectedIndex <= 0)
            {
                return null;
            }
            return customerList[cboCustomer.SelectedIndex - 1];
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowCart();
        }

        private void btnNewCustomer_Click(object sender, EventArgs e)
        {
            CustomerForm f = new CustomerForm(shop);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                LoadCustomers(f.SavedCustomer.CustomerId);
            }
        }

        // ---------------- Cart (right side) ----------------
        private void ShowCart()
        {
            flpCart.SuspendLayout();
            foreach (Control c in flpCart.Controls)
            {
                c.Dispose();
            }
            flpCart.Controls.Clear();

            if (cart.IsEmpty())
            {
                Label lbl = new Label();
                lbl.Text = "No items yet" + Environment.NewLine + "Click a product or scan a barcode";
                lbl.Image = Theme.Icon(Theme.IconCart, Theme.LightGray, 48);
                lbl.ImageAlign = ContentAlignment.TopCenter;
                lbl.TextAlign = ContentAlignment.BottomCenter;
                lbl.ForeColor = Theme.LightGray;
                lbl.Font = new Font("Segoe UI", 10F);
                lbl.Size = new Size(flpCart.ClientSize.Width - 6, 120);
                lbl.Margin = new Padding(0, 40, 0, 0);
                flpCart.Controls.Add(lbl);
            }

            foreach (SaleItem item in cart.Items)
            {
                CartItemRow row = new CartItemRow();
                row.Width = flpCart.ClientSize.Width - 6;
                row.ShowItem(item);
                row.PlusClick += Row_PlusClick;
                row.MinusClick += Row_MinusClick;
                row.RemoveClick += Row_RemoveClick;
                flpCart.Controls.Add(row);
            }
            flpCart.ResumeLayout();

            ShowTotals();
        }

        private void ShowTotals()
        {
            Customer c = GetCustomer();
            double total = cart.GetTotal(c, shop.TaxRate);

            lblOrderNo.Text = "#" + shop.GetNextSaleId();
            lblItemCount.Text = cart.CountItems() + " items";
            lblSubtotal.Text = Theme.Money(cart.GetSubtotal());
            lblDiscount.Text = "-" + Theme.Money(cart.GetDiscount(c));
            lblTax.Text = Theme.Money(cart.GetTax(c, shop.TaxRate));
            lblTotal.Text = Theme.Money(total);
            lblRiel.Text = shop.ToRiel(total).ToString("#,##0") + " Riel";
            if (cart.IsEmpty())
            {
                btnPay.Enabled = false;
                btnPay.BackColor = Theme.LightGray;
            }
            else
            {
                btnPay.Enabled = true;
                btnPay.BackColor = Theme.Navy;
            }

            if (c == null)
            {
                lblDiscountTitle.Text = "Member Discount";
                lblDiscountNote.Text = "Choose a member to get 5% or VIP 10% off";
                lblGift.Image = Theme.Icon(Theme.IconPercent, Theme.LightGray, 22);
            }
            else
            {
                lblDiscountTitle.Text = c.GetLevel() + " " + (c.GetDiscountRate() * 100) + "% Discount";
                lblDiscountNote.Text = c.Name + " has " + c.Points + " points";
                lblGift.Image = Theme.Icon(Theme.IconPercent, Theme.Green, 22);
            }
        }

        private void Row_PlusClick(object sender, EventArgs e)
        {
            CartItemRow row = (CartItemRow)sender;
            AddToCart(row.Item.Product);
        }

        private void Row_MinusClick(object sender, EventArgs e)
        {
            CartItemRow row = (CartItemRow)sender;
            cart.MinusProduct(row.Item.Product.ProductId);
            RefreshCards();
            ShowCart();
        }

        private void Row_RemoveClick(object sender, EventArgs e)
        {
            CartItemRow row = (CartItemRow)sender;
            cart.RemoveProduct(row.Item.Product.ProductId);
            RefreshCards();
            ShowCart();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (cart.IsEmpty())
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Remove all items from this order?", "Clear Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                cart.Clear();
                RefreshCards();
                ShowCart();
            }
        }

        // ---------------- Pay ----------------
        private void btnPay_Click(object sender, EventArgs e)
        {
            Customer c = GetCustomer();
            double total = cart.GetTotal(c, shop.TaxRate);

            PaymentForm f = new PaymentForm(shop, total);
            if (f.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            Sale s = shop.Checkout(cart, c, user, f.PaymentMethod, f.CashReceived, DateTime.Now);
            if (s == null)
            {
                MessageBox.Show("Some products do not have enough stock. Please check the order.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // New order (cards show the new stock)
            cart.Clear();
            cboCustomer.SelectedIndex = 0;
            RefreshCards();
            ShowCart();

            ReceiptForm r = new ReceiptForm(shop, s);
            r.ShowDialog(this);
            txtSearch.Focus();
        }

        // Keep the cart rows as wide as the panel
        private void flpCart_Resize(object sender, EventArgs e)
        {
            foreach (Control c in flpCart.Controls)
            {
                c.Width = flpCart.ClientSize.Width - 6;
            }
        }
    }
}
