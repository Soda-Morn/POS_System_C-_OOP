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
    // Products page: add, edit, delete and search products
    public partial class ProductsPage : UserControl
    {
        private Shop shop;
        private User user;

        public ProductsPage(Shop s, User loginUser)
        {
            InitializeComponent();
            shop = s;
            user = loginUser;
            Theme.StyleGrid(dgvProducts);
        }

        private void ProductsPage_Load(object sender, EventArgs e)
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

            cboFilter.Items.Add("All Categories");
            foreach (string c in shop.GetCategories())
            {
                cboFilter.Items.Add(c);
            }

            // Permission: cashier can only see the products
            btnAdd.Visible = user.CanManageProducts();
            btnEdit.Visible = user.CanManageProducts();
            btnDelete.Visible = user.CanManageProducts();

            cboFilter.SelectedIndex = 0; // this also calls ShowProducts()
        }

        private void ShowProducts()
        {
            string category = "All";
            if (cboFilter.SelectedIndex > 0)
            {
                category = cboFilter.Text;
            }
            List<Product> list = shop.SearchProducts(txtSearch.Text, category);

            dgvProducts.Rows.Clear();
            foreach (Product p in list)
            {
                // Polymorphism: GetTypeName(), GetDetail() and GetStatus() run the child class version
                int index = dgvProducts.Rows.Add(p.ProductId, p.Barcode, p.Name, p.Category, p.GetTypeName(),
                    Theme.Money(p.Price), p.Stock, p.GetDetail(), p.GetStatus());
                Theme.StatusCell(dgvProducts.Rows[index].Cells[colStatus.Index], p.GetStatus());
            }
            dgvProducts.ClearSelection();

            lblCount.Text = "Showing " + list.Count + " of " + shop.Products.Count + " products   -   "
                + shop.GetLowStock().Count + " low stock   -   " + shop.GetExpired().Count + " expired";
        }

        // Get the product of the selected row (null = no row selected)
        private Product GetSelected()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please click a product in the list first.", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            string id = dgvProducts.SelectedRows[0].Cells[colId.Index].Value.ToString();
            return shop.FindProduct(id);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProductForm f = new ProductForm(shop);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                ShowProducts();
            }
        }

        private void EditProduct()
        {
            if (user.CanManageProducts() == false)
            {
                return;
            }
            Product p = GetSelected();
            if (p == null)
            {
                return;
            }
            ProductForm f = new ProductForm(shop, p);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                ShowProducts();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditProduct();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditProduct();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Product p = GetSelected();
            if (p == null)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Do you want to delete \"" + p.Name + "\"?", "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                shop.DeleteProduct(p.ProductId);
                ShowProducts();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            lblHint.Visible = txtSearch.Text == "";
            ShowProducts();
        }

        private void lblHint_Click(object sender, EventArgs e)
        {
            txtSearch.Focus();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProducts();
        }
    }
}
