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
    // Customers page: register members, edit, delete and search
    public partial class CustomersPage : UserControl
    {
        private Shop shop;
        private User user;

        public CustomersPage(Shop s, User loginUser)
        {
            InitializeComponent();
            shop = s;
            user = loginUser;
            Theme.StyleGrid(dgvCustomers);
        }

        private void CustomersPage_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlSearch);
            Theme.MakeCard(pnlList);
            Theme.DarkButton(btnAdd);
            Theme.WhiteButton(btnEdit);
            Theme.WhiteButton(btnDelete);
            lblSearchIcon.Image = Theme.Icon(Theme.IconSearch, Theme.Gray, 18);
            btnAdd.Image = Theme.Icon(Theme.IconAdd, Color.White, 16);
            btnEdit.Image = Theme.Icon(Theme.IconEdit, Theme.Text, 16);
            btnDelete.Image = Theme.Icon(Theme.IconDelete, Theme.Red, 16);

            cboFilter.Items.Add("All Levels");
            cboFilter.Items.Add("Member");
            cboFilter.Items.Add("VIP");

            // Permission: only admin can delete a customer
            btnDelete.Visible = user.CanDeleteCustomer();

            cboFilter.SelectedIndex = 0; // this also calls ShowCustomers()
        }

        private void ShowCustomers()
        {
            List<Customer> list = shop.SearchCustomers(txtSearch.Text);

            dgvCustomers.Rows.Clear();
            int count = 0;
            foreach (Customer c in list)
            {
                if (cboFilter.SelectedIndex > 0 && c.GetLevel() != cboFilter.Text)
                {
                    continue;
                }
                int index = dgvCustomers.Rows.Add(c.CustomerId, c.Name, c.Phone, c.GetLevel(), (c.GetDiscountRate() * 100) + "%",
                    c.Points, Theme.Money(c.TotalSpent), c.JoinDate.ToString("dd MMM yyyy"), shop.CountOrdersOf(c.CustomerId));
                Theme.StatusCell(dgvCustomers.Rows[index].Cells[colLevel.Index], c.GetLevel());
                count++;
            }
            dgvCustomers.ClearSelection();
            lblCount.Text = "Showing " + count + " of " + shop.Customers.Count + " customers";
        }

        private Customer GetSelected()
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please click a customer in the list first.", "Customers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            string id = dgvCustomers.SelectedRows[0].Cells[colId.Index].Value.ToString();
            return shop.FindCustomer(id);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CustomerForm f = new CustomerForm(shop);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                ShowCustomers();
            }
        }

        private void EditCustomer()
        {
            Customer c = GetSelected();
            if (c == null)
            {
                return;
            }
            CustomerForm f = new CustomerForm(shop, c);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                ShowCustomers();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditCustomer();
        }

        private void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditCustomer();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Customer c = GetSelected();
            if (c == null)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Do you want to delete \"" + c.Name + "\"?" + Environment.NewLine + "Old receipts will still show the name.", "Delete Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                shop.DeleteCustomer(c.CustomerId);
                ShowCustomers();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            lblHint.Visible = txtSearch.Text == "";
            ShowCustomers();
        }

        private void lblHint_Click(object sender, EventArgs e)
        {
            txtSearch.Focus();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowCustomers();
        }
    }
}
