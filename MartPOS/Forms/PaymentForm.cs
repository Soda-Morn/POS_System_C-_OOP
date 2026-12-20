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
    // Popup to take the money: Cash, ABA KHQR or Card
    public partial class PaymentForm : Form
    {
        private Shop shop;
        private double total;
        private string _paymentMethod = "Cash";
        private double _cashReceived = 0;

        // The Sell page reads these after the user clicks Confirm
        public string PaymentMethod
        {
            get { return _paymentMethod; }
        }
        public double CashReceived
        {
            get { return _cashReceived; }
        }

        public PaymentForm(Shop s, double totalToPay)
        {
            InitializeComponent();
            shop = s;
            total = totalToPay;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            Theme.MakeRound(pnlTotalBox);
            Theme.MakeCard(pnlCashBox);
            Theme.WhiteButton(btnCancel);
            Theme.DarkButton(btnConfirm);
            btnConfirm.Image = Theme.Icon(Theme.IconCheck, Color.White, 16);

            RadioButton[] methods = { rdoCash, rdoQR, rdoCard };
            foreach (RadioButton r in methods)
            {
                Theme.MakeCard(r);
            }
            Button[] quick = { btnExact, btn5, btn10, btn20, btn50, btn100 };
            foreach (Button b in quick)
            {
                Theme.WhiteButton(b);
            }

            lblTotal.Text = Theme.Money(total);
            lblTotalRiel.Text = shop.ToRiel(total).ToString("#,##0") + " Riel";
            rdoCash.Checked = true;
            ShowMethod();
            ShowChange();
            ActiveControl = txtCash;
        }

        // Show the cash box only when the customer pays by cash
        private void ShowMethod()
        {
            RadioButton[] methods = { rdoCash, rdoQR, rdoCard };
            string[] icons = { "", "", "" };
            for (int i = 0; i < methods.Length; i++)
            {
                if (methods[i].Checked)
                {
                    methods[i].BackColor = Theme.Navy;
                    methods[i].ForeColor = Color.White;
                    methods[i].Image = Theme.Icon(icons[i], Color.White, 20);
                }
                else
                {
                    methods[i].BackColor = Color.White;
                    methods[i].ForeColor = Theme.Text;
                    methods[i].Image = Theme.Icon(icons[i], Theme.Text, 20);
                }
            }

            if (rdoCash.Checked)
            {
                _paymentMethod = "Cash";
                pnlCash.Visible = true;
                lblNote.Visible = false;
                txtCash.Focus();
            }
            else if (rdoQR.Checked)
            {
                _paymentMethod = "ABA KHQR";
                pnlCash.Visible = false;
                lblNote.Visible = true;
                lblNote.Text = "Ask the customer to scan the KHQR code." + Environment.NewLine + "Click Confirm after you see the payment message.";
            }
            else
            {
                _paymentMethod = "Card";
                pnlCash.Visible = false;
                lblNote.Visible = true;
                lblNote.Text = "Tap or insert the card on the card machine." + Environment.NewLine + "Click Confirm after the machine prints the slip.";
            }
            lblError.Text = "";
        }

        private void rdoMethod_CheckedChanged(object sender, EventArgs e)
        {
            ShowMethod();
        }

        private void ShowChange()
        {
            lblError.Text = "";
            if (double.TryParse(txtCash.Text, out double cash) == false)
            {
                lblChange.Text = "$0.00";
                lblChange.ForeColor = Theme.Gray;
                lblChangeRiel.Text = "";
                return;
            }
            double change = Math.Round(cash - total, 2);
            if (change < 0)
            {
                lblChange.Text = "Need " + Theme.Money(-change) + " more";
                lblChange.ForeColor = Theme.Red;
                lblChangeRiel.Text = "";
            }
            else
            {
                lblChange.Text = Theme.Money(change);
                lblChange.ForeColor = Theme.Green;
                lblChangeRiel.Text = "or " + shop.ToRiel(change).ToString("#,##0") + " Riel";
            }
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            ShowChange();
        }

        // Quick money buttons: Tag = amount, or "Exact"
        private void btnQuick_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Tag.ToString() == "Exact")
            {
                txtCash.Text = total.ToString("0.00");
            }
            else
            {
                txtCash.Text = b.Tag.ToString();
            }
            txtCash.Focus();
            txtCash.SelectionStart = txtCash.Text.Length;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (rdoCash.Checked)
            {
                if (double.TryParse(txtCash.Text, out double cash) == false)
                {
                    lblError.Text = "Please enter the cash amount (number only).";
                    txtCash.Focus();
                    return;
                }
                if (Math.Round(cash, 2) < Math.Round(total, 2))
                {
                    lblError.Text = "Cash is not enough. Total is " + Theme.Money(total) + ".";
                    txtCash.Focus();
                    return;
                }
                _cashReceived = cash;
            }
            else
            {
                _cashReceived = total; // QR and card pay the exact amount
            }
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
