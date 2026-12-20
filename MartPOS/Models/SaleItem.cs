using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // One line in the cart or in the receipt: product + quantity
    public class SaleItem
    {
        private Product _product;
        private int _qty;
        private double _price; // keep the price at the time we sell

        public Product Product
        {
            get { return _product; }
        }
        public int Qty
        {
            get { return _qty; }
            set { _qty = value; }
        }
        public double Price
        {
            get { return _price; }
        }

        public SaleItem(Product product, int qty)
        {
            _product = product;
            _qty = qty;
            _price = product.Price;
        }

        // Use when we load an old sale from the database (keep the old price)
        public SaleItem(Product product, int qty, double price)
        {
            _product = product;
            _qty = qty;
            _price = price;
        }

        public double GetTotal()
        {
            return _price * _qty;
        }
    }
}
