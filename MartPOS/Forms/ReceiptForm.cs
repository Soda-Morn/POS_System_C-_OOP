using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MartPOS
{
    // Show the receipt and print it
    public partial class ReceiptForm : Form
    {
        private Shop shop;
        private Sale sale;

        public ReceiptForm(Shop s, Sale saleToShow)
        {
            InitializeComponent();
            shop = s;
            sale = saleToShow;
        }

        private void ReceiptForm_Load(object sender, EventArgs e)
        {
            Theme.MakeCard(pnlPaper);
            Theme.WhiteButton(btnClose);
            Theme.DarkButton(btnPrint);
            btnPrint.Image = Theme.Icon(Theme.IconPrint, Color.White, 18);

            // Use the interface: Sale is IPrintable
            IPrintable p = sale;
            txtReceipt.Text = p.GetReceiptText(shop);
            txtReceipt.SelectionStart = 0;
            Text = "Receipt " + sale.SaleId;
            ActiveControl = btnPrint;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Small paper like a real receipt printer (80mm). Unit = 1/100 inch
            int lines = txtReceipt.Lines.Length;
            printDocument1.DefaultPageSettings.PaperSize = new PaperSize("Receipt 80mm", 315, lines * 15 + 80);
            printDocument1.DefaultPageSettings.Margins = new Margins(20, 20, 30, 30);
            printDocument1.DocumentName = "Receipt " + sale.SaleId;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Width = 520;
            printPreviewDialog1.Height = 760;
            printPreviewDialog1.ShowDialog(this);
        }

        // Draw the receipt text on the paper
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 8F);
            e.Graphics.DrawString(txtReceipt.Text, font, Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top);
            font.Dispose();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
