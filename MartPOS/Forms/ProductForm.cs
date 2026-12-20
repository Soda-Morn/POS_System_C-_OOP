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
    // Popup to add a new product or edit a product
    public partial class ProductForm : Form
    {
        private Shop shop;
        private Product oldProduct = null; // null = add new
        private string imagePath = "";

        // Constructor for Add
        public ProductForm(Shop s)
        {
            InitializeComponent();
            shop = s;
        }

        // Constructor for Edit
        public ProductForm(Shop s, Product p)
        {
            InitializeComponent();
            shop = s;
            oldProduct = p;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlName);
            Theme.MakeCard(pnlBarcode);
            Theme.MakeCard(pnlPrice);
            Theme.MakeCard(pnlStock);
            Theme.MakeCard(pnlSize);
            Theme.MakeRound(picPreview);
            Theme.WhiteButton(btnPhoto);
            Theme.WhiteButton(btnCancel);
            Theme.DarkButton(btnSave);
            btnSave.Image = Theme.Icon(Theme.IconCheck, Color.White, 16);
            btnPhoto.Image = Theme.Icon("", Theme.Text, 16);

            foreach (string c in shop.GetCategories())
            {
                cboCategory.Items.Add(c);
            }
            dtpExpiry.Value = DateTime.Today.AddMonths(6);

            if (oldProduct == null)
            {
                lblTitle.Text = "Add Product";
                lblSub.Text = "Fill in the new product information.";
                cboCategory.SelectedIndex = 0;
            }
            else
            {
                lblTitle.Text = "Edit Product " + oldProduct.ProductId;
                lblSub.Text = "Change the information and click Save.";
                txtName.Text = oldProduct.Name;
                txtBarcode.Text = oldProduct.Barcode;
                txtPrice.Text = oldProduct.Price.ToString("0.00");
                txtStock.Text = oldProduct.Stock.ToString();
                cboCategory.SelectedItem = oldProduct.Category;
                imagePath = oldProduct.ImagePath;

                // Type changing with "is": read the extra field of the child class
                if (oldProduct is FoodProduct)
                {
                    FoodProduct f = (FoodProduct)oldProduct;
                    dtpExpiry.Value = f.ExpiryDate;
                }
                else if (oldProduct is DrinkProduct)
                {
                    DrinkProduct d = (DrinkProduct)oldProduct;
                    txtSize.Text = d.Size.ToString();
                }
            }
            ShowExtra();
            ShowPreview();
            ActiveControl = txtName;
        }

        // Drinks need size, Food and Snacks need expiry date
        private void ShowExtra()
        {
            string category = cboCategory.Text;
            if (category == "Drinks")
            {
                lblExtra.Text = "Size (ml)";
                lblExtra.Visible = true;
                pnlSize.Visible = true;
                dtpExpiry.Visible = false;
                lblType.Text = "Type: Drink  (has size)";
            }
            else if (category == "Food" || category == "Snacks")
            {
                lblExtra.Text = "Expiry Date";
                lblExtra.Visible = true;
                pnlSize.Visible = false;
                dtpExpiry.Visible = true;
                lblType.Text = "Type: Food  (has expiry date, can not sell after expiry)";
            }
            else
            {
                lblExtra.Visible = false;
                pnlSize.Visible = false;
                dtpExpiry.Visible = false;
                lblType.Text = "Type: General product";
            }
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowExtra();
            ShowPreview();
        }

        private void ShowPreview()
        {
            string id = "NEW";
            if (oldProduct != null)
            {
                id = oldProduct.ProductId;
            }
            Product temp = new Product(id, "", "", cboCategory.Text, 0, 0);
            temp.ImagePath = imagePath;
            picPreview.Image = Theme.ProductImage(temp, picPreview.Width, picPreview.Height);
        }

        private void btnPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Choose product photo";
            ofd.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                ShowPreview();
            }
        }

        private void lnkRemovePhoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            imagePath = "";
            ShowPreview();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Check the input
            string name = txtName.Text.Trim();
            string barcode = txtBarcode.Text.Trim();
            string category = cboCategory.Text;
            string oldId = "";
            if (oldProduct != null)
            {
                oldId = oldProduct.ProductId;
            }

            if (name == "")
            {
                ShowError("Please enter the product name.", txtName);
                return;
            }
            if (barcode != "" && shop.BarcodeExists(barcode, oldId))
            {
                ShowError("This barcode is already used by another product.", txtBarcode);
                return;
            }
            if (double.TryParse(txtPrice.Text, out double price) == false || price <= 0)
            {
                ShowError("Price must be a number bigger than 0. Example: 1.50", txtPrice);
                return;
            }
            if (int.TryParse(txtStock.Text, out int stock) == false || stock < 0)
            {
                ShowError("Stock must be a whole number (0 or more).", txtStock);
                return;
            }
            int size = 0;
            if (category == "Drinks")
            {
                if (int.TryParse(txtSize.Text, out size) == false || size <= 0)
                {
                    ShowError("Size must be a whole number in ml. Example: 330", txtSize);
                    return;
                }
            }

            // 2. Make the right object (Polymorphism: all of them are Product)
            string id = oldId;
            if (oldProduct == null)
            {
                id = shop.NewProductId();
            }

            Product p;
            if (category == "Drinks")
            {
                p = new DrinkProduct(id, barcode, name, category, price, stock, size);
            }
            else if (category == "Food" || category == "Snacks")
            {
                p = new FoodProduct(id, barcode, name, category, price, stock, dtpExpiry.Value.Date);
            }
            else
            {
                p = new Product(id, barcode, name, category, price, stock);
            }
            p.ImagePath = imagePath;

            // 3. Save
            if (oldProduct == null)
            {
                shop.AddProduct(p);
            }
            else
            {
                shop.UpdateProduct(p);
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowError(string message, Control box)
        {
            lblError.Text = message;
            box.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
