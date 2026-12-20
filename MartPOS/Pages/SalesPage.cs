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
    // Sales History page: see all receipts, view / print, void a sale
    public partial class SalesPage : UserControl
    {
        private Shop shop;
        private User user;

        public SalesPage(Shop s, User loginUser)
        {
            InitializeComponent();
            shop = s;
            user = loginUser;
            Theme.StyleGrid(dgvSales);
        }

        private void SalesPage_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlSearch);
            Theme.MakeCard(pnlList);
            Theme.DarkButton(btnView);
            Theme.WhiteButton(btnRefresh);
            Theme.WhiteButton(btnVoid);
            lblSearchIcon.Image = Theme.Icon(Theme.IconSearch, Theme.Gray, 18);
            btnView.Image = Theme.Icon(Theme.IconReceipt, Color.White, 16);
            btnRefresh.Image = Theme.Icon(Theme.IconRefresh, Theme.Text, 16);
            btnVoid.Image = Theme.Icon(Theme.IconClose, Theme.Red, 16);

            // Day filter: All days, Today, and the 6 days before
            cboFilter.Items.Add("All Days");
            cboFilter.Items.Add("Today");
            for (int i = 1; i <= 6; i++)
            {
                cboFilter.Items.Add(DateTime.Today.AddDays(-i).ToString("ddd, dd MMM yyyy"));
            }

            // Permission: only admin can void a sale
            btnVoid.Visible = user.CanVoidSale();

            cboFilter.SelectedIndex = 1; // Today, this also calls ShowSales()
        }

        // Nullable: null = all days
        private DateTime? GetDay()
        {
            if (cboFilter.SelectedIndex <= 0)
            {
                return null;
            }
            return DateTime.Today.AddDays(-(cboFilter.SelectedIndex - 1));
        }

        private void ShowSales()
        {
            List<Sale> list = shop.SearchSales(txtSearch.Text, GetDay());

            dgvSales.Rows.Clear();
            double total = 0;
            foreach (Sale s in list)
            {
                int index = dgvSales.Rows.Add(s.SaleId, s.Date.ToString("dd MMM yyyy  hh:mm tt"), s.GetCustomerName(), s.CashierName,
                    s.CountItems(), s.PaymentMethod, Theme.Money(s.Discount), Theme.Money(s.Total), s.GetStatus());
                Theme.StatusCell(dgvSales.Rows[index].Cells[colStatus.Index], s.GetStatus());
                if (s.IsVoid == false)
                {
                    total = total + s.Total;
                }
            }
            dgvSales.ClearSelection();
            lblCount.Text = list.Count + " receipts   -   Total paid: " + Theme.Money(total);
        }

        private Sale GetSelected()
        {
            if (dgvSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please click a receipt in the list first.", "Sales History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            string id = dgvSales.SelectedRows[0].Cells[colId.Index].Value.ToString();
            return shop.FindSale(id);
        }

        private void ViewReceipt()
        {
            Sale s = GetSelected();
            if (s == null)
            {
                return;
            }
            ReceiptForm f = new ReceiptForm(shop, s);
            f.ShowDialog(this);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewReceipt();
        }

        private void dgvSales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ViewReceipt();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ShowSales();
        }

        // Void = cancel the sale. Stock goes back and points are taken back
        private void btnVoid_Click(object sender, EventArgs e)
        {
            Sale s = GetSelected();
            if (s == null)
            {
                return;
            }
            if (s.IsVoid)
            {
                MessageBox.Show("This receipt is already void.", "Void Sale", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show("Void receipt " + s.SaleId + " (" + Theme.Money(s.Total) + ")?" + Environment.NewLine + "The stock will go back to the shop.", "Void Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer == DialogResult.Yes)
            {
                shop.VoidSale(s.SaleId);
                ShowSales();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            lblHint.Visible = txtSearch.Text == "";
            ShowSales();
        }

        private void lblHint_Click(object sender, EventArgs e)
        {
            txtSearch.Focus();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSales();
        }
    }
}
