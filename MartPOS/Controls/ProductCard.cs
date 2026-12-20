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
    // One product box on the Sell page
    public partial class ProductCard : UserControl
    {
        private Product _product;

        public Product Product
        {
            get { return _product; }
        }

        // Event delegate: the Sell page listens to this event
        public event EventHandler AddClick;

        public ProductCard()
        {
            InitializeComponent();
            picImage.Controls.Add(lblBadge); // badge sits on top of the picture
            Theme.MakeCard(this);
            Theme.MakeRound(picImage);
            Theme.MakeRound(lblBadge);
            Theme.MakeRound(btnAdd);
        }

        public void ShowProduct(Product p, int qtyInCart)
        {
            _product = p;
            lblName.Text = p.Name;
            lblPrice.Text = Theme.Money(p.Price);
            lblDetail.Text = p.GetDetail();
            lblStock.Text = "Stock: " + p.Stock;
            if (picImage.Image == null)
            {
                picImage.Image = Theme.ProductImage(p, picImage.Width, picImage.Height);
            }
            ShowBadge();
            ShowButton(qtyInCart);
        }

        // When the card size changes, draw the picture again
        public void RedrawImage()
        {
            picImage.Image = Theme.ProductImage(_product, picImage.Width, picImage.Height);
            lblBadge.Left = picImage.Width - lblBadge.Width - 8;
        }

        private void ShowBadge()
        {
            string status = _product.GetStatus();
            if (_product.CanSell() == false)
            {
                lblBadge.Text = "● " + status;
                lblBadge.ForeColor = Theme.Red;
            }
            else if (status == "Low stock")
            {
                lblBadge.Text = "● Low stock";
                lblBadge.ForeColor = Theme.Orange;
            }
            else
            {
                lblBadge.Text = "● Available";
                lblBadge.ForeColor = Theme.Green;
            }
            lblBadge.Left = picImage.Width - lblBadge.Width - 8;
        }

        private void ShowButton(int qtyInCart)
        {
            if (_product.CanSell() == false)
            {
                btnAdd.Enabled = false;
                btnAdd.BackColor = Theme.Border;
                btnAdd.Text = "Not Available";
                btnAdd.Image = Theme.Icon(Theme.IconClose, Theme.LightGray, 14);
            }
            else if (qtyInCart > 0)
            {
                btnAdd.Enabled = true;
                btnAdd.BackColor = Color.White;
                btnAdd.ForeColor = Theme.Text;
                btnAdd.FlatAppearance.MouseOverBackColor = Theme.Soft;
                btnAdd.Text = "Add More ( " + qtyInCart + " )";
                btnAdd.Image = null;
            }
            else
            {
                btnAdd.Enabled = true;
                btnAdd.BackColor = Theme.Navy;
                btnAdd.ForeColor = Color.White;
                btnAdd.FlatAppearance.MouseOverBackColor = Theme.NavyHover;
                btnAdd.Text = "Add to Cart";
                btnAdd.Image = Theme.Icon(Theme.IconAdd, Color.White, 14);
            }
        }

        // Call the event, so the Sell page adds this product to the cart
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (AddClick != null)
            {
                AddClick(this, e);
            }
        }

        // Click on the picture = Add too
        private void picImage_Click(object sender, EventArgs e)
        {
            if (btnAdd.Enabled)
            {
                btnAdd_Click(sender, e);
            }
        }

        // White button needs a gray border
        private void btnAdd_Paint(object sender, PaintEventArgs e)
        {
            if (btnAdd.BackColor == Color.White)
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Pen pen = new Pen(Theme.Border, 1.5f);
                e.Graphics.DrawPath(pen, Theme.RoundPath(new Rectangle(0, 0, btnAdd.Width - 1, btnAdd.Height - 1), 8));
                pen.Dispose();
            }
        }
    }
}
