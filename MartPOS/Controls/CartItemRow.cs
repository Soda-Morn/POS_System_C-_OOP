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
    // One line in the Order Summary (right side of the Sell page)
    public partial class CartItemRow : UserControl
    {
        private SaleItem _item;

        public SaleItem Item
        {
            get { return _item; }
        }

        // Event delegates: the Sell page listens to these
        public event EventHandler PlusClick;
        public event EventHandler MinusClick;
        public event EventHandler RemoveClick;

        public CartItemRow()
        {
            InitializeComponent();
            Theme.MakeCard(this);
            Theme.MakeRound(picItem);
            Theme.MakeCard(btnMinus);
            Theme.MakeRound(btnPlus);
            Theme.MakeRound(btnRemove);
            btnMinus.Image = Theme.Icon(Theme.IconMinus, Theme.Text, 14);
            btnPlus.Image = Theme.Icon(Theme.IconAdd, Color.White, 14);
            btnRemove.Image = Theme.Icon(Theme.IconDelete, Theme.Red, 16);
        }

        public void ShowItem(SaleItem item)
        {
            _item = item;
            Product p = item.Product;
            lblName.Text = p.Name;
            lblDetail.Text = Theme.Money(item.Price) + " each  •  " + p.GetDetail();
            lblQty.Text = item.Qty.ToString();
            lblTotal.Text = Theme.Money(item.GetTotal());
            picItem.Image = Theme.ProductImage(p, picItem.Width, picItem.Height);
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (PlusClick != null)
            {
                PlusClick(this, e);
            }
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (MinusClick != null)
            {
                MinusClick(this, e);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (RemoveClick != null)
            {
                RemoveClick(this, e);
            }
        }
    }
}
