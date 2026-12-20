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
    // Popup to add a new customer (member) or edit a customer
    public partial class CustomerForm : Form
    {
        private Shop shop;
        private Customer oldCustomer = null; // null = add new
        private Customer _savedCustomer = null;

        // The Sell page uses this to select the new customer
        public Customer SavedCustomer
        {
            get { return _savedCustomer; }
        }

        // Constructor for Add
        public CustomerForm(Shop s)
        {
            InitializeComponent();
            shop = s;
        }

        // Constructor for Edit
        public CustomerForm(Shop s, Customer c)
        {
            InitializeComponent();
            shop = s;
            oldCustomer = c;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlName);
            Theme.MakeCard(pnlPhone);
            Theme.WhiteButton(btnCancel);
            Theme.DarkButton(btnSave);
            btnSave.Image = Theme.Icon(Theme.IconCheck, Color.White, 16);

            cboLevel.Items.Add("Member  (5% discount)");
            cboLevel.Items.Add("VIP  (10% discount)");

            if (oldCustomer == null)
            {
                lblTitle.Text = "New Customer";
                lblSub.Text = "Register a member to give discount and points.";
                cboLevel.SelectedIndex = 0;
            }
            else
            {
                lblTitle.Text = "Edit Customer " + oldCustomer.CustomerId;
                lblSub.Text = "Points: " + oldCustomer.Points + "   -   Total spent: " + Theme.Money(oldCustomer.TotalSpent);
                txtName.Text = oldCustomer.Name;
                txtPhone.Text = oldCustomer.Phone;
                if (oldCustomer is VipCustomer)
                {
                    cboLevel.SelectedIndex = 1;
                }
                else
                {
                    cboLevel.SelectedIndex = 0;
                }
            }
            ActiveControl = txtName;
        }

        // Phone must have only numbers and spaces, at least 8 numbers
        private bool IsPhoneOk(string phone)
        {
            int count = 0;
            foreach (char ch in phone)
            {
                if (char.IsDigit(ch))
                {
                    count++;
                }
                else if (ch != ' ')
                {
                    return false;
                }
            }
            return count >= 8;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string oldId = "";
            if (oldCustomer != null)
            {
                oldId = oldCustomer.CustomerId;
            }

            if (name == "")
            {
                lblError.Text = "Please enter the customer name.";
                txtName.Focus();
                return;
            }
            if (IsPhoneOk(phone) == false)
            {
                lblError.Text = "Phone must be numbers only (8 numbers or more). Example: 012 345 678";
                txtPhone.Focus();
                return;
            }
            if (shop.PhoneExists(phone, oldId))
            {
                lblError.Text = "This phone number is already registered.";
                txtPhone.Focus();
                return;
            }

            string id = oldId;
            DateTime joinDate = DateTime.Today;
            if (oldCustomer == null)
            {
                id = shop.NewCustomerId();
            }
            else
            {
                joinDate = oldCustomer.JoinDate;
            }

            // VIP is a child class of Customer
            Customer c;
            if (cboLevel.SelectedIndex == 1)
            {
                c = new VipCustomer(id, name, phone, joinDate);
            }
            else
            {
                c = new Customer(id, name, phone, joinDate);
            }

            if (oldCustomer == null)
            {
                shop.AddCustomer(c);
            }
            else
            {
                shop.UpdateCustomer(c);
            }
            _savedCustomer = c;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
