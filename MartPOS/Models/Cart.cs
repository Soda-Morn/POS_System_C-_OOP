using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Cart: the order that the cashier is making now
    // Composition: Cart has a list of SaleItem
    public class Cart
    {
        private List<SaleItem> _items = new List<SaleItem>();

        public List<SaleItem> Items
        {
            get { return _items; }
        }

        public SaleItem FindItem(string productId)
        {
            foreach (SaleItem item in _items)
            {
                if (item.Product.ProductId == productId)
                {
                    return item;
                }
            }
            return null;
        }

        public int GetQty(string productId)
        {
            SaleItem item = FindItem(productId);
            if (item == null)
            {
                return 0;
            }
            return item.Qty;
        }

        // Add 1 product. Return false when we can not sell it or no more stock
        public bool AddProduct(Product p)
        {
            if (p.CanSell() == false)
            {
                return false;
            }
            SaleItem item = FindItem(p.ProductId);
            if (item == null)
            {
                _items.Add(new SaleItem(p, 1));
                return true;
            }
            if (item.Qty >= p.Stock)
            {
                return false;
            }
            item.Qty = item.Qty + 1;
            return true;
        }

        // Take 1 out. When qty is 0, remove the line
        public void MinusProduct(string productId)
        {
            SaleItem item = FindItem(productId);
            if (item == null)
            {
                return;
            }
            item.Qty = item.Qty - 1;
            if (item.Qty <= 0)
            {
                _items.Remove(item);
            }
        }

        public void RemoveProduct(string productId)
        {
            SaleItem item = FindItem(productId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void Clear()
        {
            _items.Clear();
        }

        public bool IsEmpty()
        {
            return _items.Count == 0;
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

        public double GetSubtotal()
        {
            double total = 0;
            foreach (SaleItem item in _items)
            {
                total = total + item.GetTotal();
            }
            return total;
        }

        // Walk-in customer (null) has no discount
        public double GetDiscount(Customer c)
        {
            if (c == null)
            {
                return 0;
            }
            return Math.Round(GetSubtotal() * c.GetDiscountRate(), 2);
        }

        public double GetTax(Customer c, double taxRate)
        {
            return Math.Round((GetSubtotal() - GetDiscount(c)) * taxRate, 2);
        }

        public double GetTotal(Customer c, double taxRate)
        {
            return GetSubtotal() - GetDiscount(c) + GetTax(c, taxRate);
        }
    }
}
