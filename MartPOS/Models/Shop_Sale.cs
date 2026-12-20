using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: the Sale part of Shop
    public partial class Shop
    {
        // Show the next receipt number on the screen (do not add 1 yet)
        public string GetNextSaleId()
        {
            return "S" + _nextSaleNo.ToString("0000");
        }

        // Pay: make a Sale from the cart, cut the stock and give points
        // Return null when a product does not have enough stock
        public Sale Checkout(Cart cart, Customer c, User cashier, string paymentMethod, double cashReceived, DateTime date)
        {
            foreach (SaleItem item in cart.Items)
            {
                if (item.Qty > item.Product.Stock)
                {
                    return null;
                }
            }

            // Copy the items, because the cart will be cleared after this
            List<SaleItem> items = new List<SaleItem>();
            foreach (SaleItem item in cart.Items)
            {
                items.Add(new SaleItem(item.Product, item.Qty));
                item.Product.TakeStock(item.Qty);
            }

            double subtotal = cart.GetSubtotal();
            double discount = cart.GetDiscount(c);
            double tax = cart.GetTax(c, _taxRate);
            double total = cart.GetTotal(c, _taxRate);

            Sale s = new Sale(GetNextSaleId(), date, cashier.Name, c, items, subtotal, discount, tax, total, paymentMethod, cashReceived);
            _sales.Add(s);
            _nextSaleNo++;

            if (c != null)
            {
                c.AddPoints(total);
            }

            // Save the sale, the new stock and the new points
            SaveSaleToDatabase(s);
            foreach (SaleItem item in items)
            {
                SaveProductToDatabase(item.Product);
            }
            if (c != null)
            {
                SaveCustomerToDatabase(c);
            }
            return s;
        }

        public Sale FindSale(string saleId)
        {
            foreach (Sale s in _sales)
            {
                if (s.SaleId == saleId)
                {
                    return s;
                }
            }
            return null;
        }

        // Void (cancel) a sale: put the stock back and take the points back
        public bool VoidSale(string saleId)
        {
            Sale s = FindSale(saleId);
            if (s == null || s.IsVoid)
            {
                return false;
            }
            // Find by ID again, because the product or customer may be edited after the sale
            foreach (SaleItem item in s.Items)
            {
                Product p = FindProduct(item.Product.ProductId);
                if (p != null)
                {
                    p.AddStock(item.Qty);
                    SaveProductToDatabase(p);
                }
            }
            if (s.Customer != null)
            {
                Customer c = FindCustomer(s.Customer.CustomerId);
                if (c != null)
                {
                    c.RemovePoints(s.Total);
                    SaveCustomerToDatabase(c);
                }
            }
            s.MakeVoid();
            SaveSaleToDatabase(s);
            return true;
        }

        // Nullable: day = null means every day
        public List<Sale> SearchSales(string keyword, DateTime? day)
        {
            List<Sale> result = new List<Sale>();
            string k = keyword.Trim().ToLower();
            foreach (Sale s in _sales)
            {
                bool matchText = s.SaleId.ToLower().Contains(k) || s.GetCustomerName().ToLower().Contains(k) || s.CashierName.ToLower().Contains(k);
                bool matchDay = day == null || s.Date.Date == day.Value.Date;
                if (matchText && matchDay)
                {
                    result.Add(s);
                }
            }
            // Newest receipt first
            result.Sort((x, y) => y.Date.CompareTo(x.Date));
            return result;
        }
    }
}
