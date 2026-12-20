using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Interface: any class that can make a receipt text
    public interface IPrintable
    {
        string GetReceiptText(Shop shop);
    }

    // Sale = one receipt (one payment)
    public class Sale : IPrintable
    {
        private string _saleId;
        private DateTime _date;
        private string _cashierName;
        private Customer _customer; // null = walk-in customer
        private List<SaleItem> _items;
        private double _subtotal;
        private double _discount;
        private double _tax;
        private double _total;
        private string _paymentMethod;
        private double _cashReceived;
        private bool _isVoid;

        public string SaleId
        {
            get { return _saleId; }
        }
        public DateTime Date
        {
            get { return _date; }
        }
        public string CashierName
        {
            get { return _cashierName; }
        }
        public Customer Customer
        {
            get { return _customer; }
        }
        public List<SaleItem> Items
        {
            get { return _items; }
        }
        public double Subtotal
        {
            get { return _subtotal; }
        }
        public double Discount
        {
            get { return _discount; }
        }
        public double Tax
        {
            get { return _tax; }
        }
        public double Total
        {
            get { return _total; }
        }
        public string PaymentMethod
        {
            get { return _paymentMethod; }
        }
        public double CashReceived
        {
            get { return _cashReceived; }
        }
        public bool IsVoid
        {
            get { return _isVoid; }
        }

        public Sale(string saleId, DateTime date, string cashierName, Customer customer, List<SaleItem> items,
            double subtotal, double discount, double tax, double total, string paymentMethod, double cashReceived)
        {
            _saleId = saleId;
            _date = date;
            _cashierName = cashierName;
            _customer = customer;
            _items = items;
            _subtotal = subtotal;
            _discount = discount;
            _tax = tax;
            _total = total;
            _paymentMethod = paymentMethod;
            _cashReceived = cashReceived;
            _isVoid = false;
        }

        public double GetChange()
        {
            return _cashReceived - _total;
        }

        public int CountItems()
        {
            int count = 0;
            foreach (SaleItem item in _items)
            {
                count = count + item.Qty;
            }
            return count;
        }

        public string GetCustomerName()
        {
            if (_customer == null)
            {
                return "Walk-in";
            }
            return _customer.Name;
        }

        public string GetStatus()
        {
            if (_isVoid)
            {
                return "Void";
            }
            return "Paid";
        }

        public void MakeVoid()
        {
            _isVoid = true;
        }

        // Make the receipt text (40 characters each line)
        public string GetReceiptText(Shop shop)
        {
            string line = new string('-', 40);
            string r = "";
            r = Center(shop.ShopName.ToUpper()) + Environment.NewLine;
            r += Center(shop.Address) + Environment.NewLine;
            r += Center("Tel: " + shop.Phone) + Environment.NewLine;
            r += line + Environment.NewLine;
            r += "Receipt : " + _saleId + Environment.NewLine;
            r += "Date    : " + _date.ToString("dd/MM/yyyy hh:mm tt") + Environment.NewLine;
            r += "Cashier : " + _cashierName + Environment.NewLine;
            if (_customer == null)
            {
                r += "Customer: Walk-in" + Environment.NewLine;
            }
            else
            {
                r += "Customer: " + _customer.Name + " (" + _customer.GetLevel() + ")" + Environment.NewLine;
            }
            r += line + Environment.NewLine;
            r += "Item".PadRight(20) + "Qty".PadLeft(4) + "Price".PadLeft(8) + "Total".PadLeft(8) + Environment.NewLine;
            foreach (SaleItem item in _items)
            {
                string name = item.Product.Name;
                if (name.Length > 19)
                {
                    name = name.Substring(0, 19);
                }
                r += name.PadRight(20) + item.Qty.ToString().PadLeft(4) + item.Price.ToString("0.00").PadLeft(8) + item.GetTotal().ToString("0.00").PadLeft(8) + Environment.NewLine;
            }
            r += line + Environment.NewLine;
            r += TwoSide("Subtotal", "$" + _subtotal.ToString("0.00")) + Environment.NewLine;
            if (_discount > 0)
            {
                r += TwoSide("Discount (" + (_customer.GetDiscountRate() * 100) + "%)", "-$" + _discount.ToString("0.00")) + Environment.NewLine;
            }
            r += TwoSide("VAT (" + (shop.TaxRate * 100) + "%)", "$" + _tax.ToString("0.00")) + Environment.NewLine;
            r += TwoSide("TOTAL", "$" + _total.ToString("0.00")) + Environment.NewLine;
            r += TwoSide("", shop.ToRiel(_total).ToString("#,##0") + " Riel") + Environment.NewLine;
            r += line + Environment.NewLine;
            r += TwoSide("Payment", _paymentMethod) + Environment.NewLine;
            if (_paymentMethod == "Cash")
            {
                r += TwoSide("Cash", "$" + _cashReceived.ToString("0.00")) + Environment.NewLine;
                r += TwoSide("Change", "$" + GetChange().ToString("0.00")) + Environment.NewLine;
            }
            if (_customer != null)
            {
                r += TwoSide("Points", _customer.Points.ToString()) + Environment.NewLine;
            }
            if (_isVoid)
            {
                r += line + Environment.NewLine;
                r += Center("*** VOID ***") + Environment.NewLine;
            }
            r += line + Environment.NewLine;
            r += Center("Thank you! Please come again.") + Environment.NewLine;
            return r;
        }

        // Put the text in the middle of 40 characters
        private string Center(string text)
        {
            int space = (40 - text.Length) / 2;
            if (space < 0)
            {
                space = 0;
            }
            return new string(' ', space) + text;
        }

        // Left text and right text in one line
        private string TwoSide(string left, string right)
        {
            return left.PadRight(40 - right.Length) + right;
        }
    }
}
