using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: numbers for the Dashboard (use Lambda and LINQ)
    public partial class Shop
    {
        // Only the sales that are not void
        private List<Sale> GetPaidSales(DateTime day)
        {
            return _sales.Where(s => s.IsVoid == false && s.Date.Date == day.Date).ToList();
        }

        public double TotalSalesOnDate(DateTime day)
        {
            return GetPaidSales(day).Sum(s => s.Total);
        }

        public int CountOrdersOnDate(DateTime day)
        {
            return GetPaidSales(day).Count;
        }

        public int CountItemsOnDate(DateTime day)
        {
            return GetPaidSales(day).Sum(s => s.CountItems());
        }

        // Products that need to buy more (stock 0 to 5)
        public List<Product> GetLowStock()
        {
            List<Product> result = _products.Where(p => p.Stock <= 5).ToList();
            result.Sort((x, y) => x.Stock.CompareTo(y.Stock));
            return result;
        }

        public List<Product> GetExpired()
        {
            List<Product> result = new List<Product>();
            foreach (Product p in _products)
            {
                FoodProduct f = p as FoodProduct; // "as" gives null when p is not FoodProduct
                if (f != null && f.IsExpired())
                {
                    result.Add(p);
                }
            }
            return result;
        }

        // The products that sell the most
        public List<TopProduct> GetTopProducts(int count)
        {
            List<TopProduct> result = new List<TopProduct>();
            foreach (Product p in _products)
            {
                TopProduct t = new TopProduct();
                t.Name = p.Name;
                t.Category = p.Category;
                foreach (Sale s in _sales)
                {
                    if (s.IsVoid)
                    {
                        continue;
                    }
                    foreach (SaleItem item in s.Items)
                    {
                        if (item.Product.ProductId == p.ProductId)
                        {
                            t.Qty = t.Qty + item.Qty;
                            t.Amount = t.Amount + item.GetTotal();
                        }
                    }
                }
                if (t.Qty > 0)
                {
                    result.Add(t);
                }
            }
            result.Sort((x, y) => y.Qty.CompareTo(x.Qty));
            return result.Take(count).ToList();
        }

        public List<Sale> GetRecentSales(int count)
        {
            return SearchSales("", null).Take(count).ToList();
        }
    }
}
