using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: the Product part of Shop
    public partial class Shop
    {
        private string[] _categories = { "Drinks", "Snacks", "Food", "Household", "Personal Care" };

        public string[] GetCategories()
        {
            return _categories;
        }

        // Make a new ID: P001, P002, ...
        public string NewProductId()
        {
            string id = "P" + _nextProductNo.ToString("000");
            _nextProductNo++;
            return id;
        }

        // Polymorphism: the list is List<Product>, but we can add FoodProduct or DrinkProduct
        public void AddProduct(Product p)
        {
            _products.Add(p);
            SaveProductToDatabase(p);
        }

        public Product AddFood(string barcode, string name, string category, double price, int stock, DateTime expiry)
        {
            Product p = new FoodProduct(NewProductId(), barcode, name, category, price, stock, expiry);
            AddProduct(p);
            return p;
        }

        public Product AddDrink(string barcode, string name, string category, double price, int stock, int size)
        {
            Product p = new DrinkProduct(NewProductId(), barcode, name, category, price, stock, size);
            AddProduct(p);
            return p;
        }

        public Product AddGeneral(string barcode, string name, string category, double price, int stock)
        {
            Product p = new Product(NewProductId(), barcode, name, category, price, stock);
            AddProduct(p);
            return p;
        }

        public Product FindProduct(string productId)
        {
            foreach (Product p in _products)
            {
                if (p.ProductId == productId)
                {
                    return p;
                }
            }
            return null;
        }

        public Product FindByBarcode(string barcode)
        {
            foreach (Product p in _products)
            {
                if (p.Barcode == barcode.Trim())
                {
                    return p;
                }
            }
            return null;
        }

        // Check barcode is not used by another product
        public bool BarcodeExists(string barcode, string exceptProductId)
        {
            foreach (Product p in _products)
            {
                if (p.Barcode == barcode && p.ProductId != exceptProductId)
                {
                    return true;
                }
            }
            return false;
        }

        // Update = put the new object in the same place of the list (same ID)
        // We do this because the type can change (example: Food -> Drink)
        public bool UpdateProduct(Product newProduct)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].ProductId == newProduct.ProductId)
                {
                    _products[i] = newProduct;
                    SaveProductToDatabase(newProduct);
                    return true;
                }
            }
            return false;
        }

        public bool DeleteProduct(string productId)
        {
            Product p = FindProduct(productId);
            if (p == null)
            {
                return false;
            }
            _products.Remove(p);
            DeleteRowFromDatabase(daProducts, "Products", "ProductId", productId);
            return true;
        }

        // Search by ID, name or barcode, and by category ("All" = every category)
        public List<Product> SearchProducts(string keyword, string category)
        {
            List<Product> result = new List<Product>();
            string k = keyword.Trim().ToLower();
            foreach (Product p in _products)
            {
                bool matchText = p.ProductId.ToLower().Contains(k) || p.Name.ToLower().Contains(k) || p.Barcode.Contains(k);
                bool matchCategory = category == "All" || p.Category == category;
                if (matchText && matchCategory)
                {
                    result.Add(p);
                }
            }
            return result;
        }

        public int CountInCategory(string category)
        {
            if (category == "All")
            {
                return _products.Count;
            }
            int count = 0;
            foreach (Product p in _products)
            {
                if (p.Category == category)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
