using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Product is the parent class
    // FoodProduct and DrinkProduct are the child classes (in this file too)
    public class Product
    {
        // Encapsulation: private fields
        private string _productId;
        private string _barcode;
        private string _name;
        private string _category;
        private double _price;
        private int _stock;
        private string _imagePath;

        public string ProductId
        {
            get { return _productId; }
        }
        public string Barcode
        {
            get { return _barcode; }
            set { _barcode = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Category
        {
            get { return _category; }
            set { _category = value; }
        }
        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }
        // Only get: stock changes by AddStock() and TakeStock()
        public int Stock
        {
            get { return _stock; }
        }
        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; }
        }

        // Default constructor
        public Product()
        {
            _productId = "";
            _barcode = "";
            _name = "";
            _category = "";
            _imagePath = "";
        }

        // Parameterized constructor
        public Product(string productId, string barcode, string name, string category, double price, int stock)
        {
            _productId = productId;
            _barcode = barcode;
            _name = name;
            _category = category;
            _price = price;
            _stock = stock;
            _imagePath = "";
        }

        public void AddStock(int qty)
        {
            _stock = _stock + qty;
        }

        // Return false when we do not have enough stock
        public bool TakeStock(int qty)
        {
            if (qty > _stock)
            {
                return false;
            }
            _stock = _stock - qty;
            return true;
        }

        public bool IsLowStock()
        {
            return _stock > 0 && _stock <= 5;
        }

        // virtual: child classes override these methods
        public virtual string GetTypeName()
        {
            return "General";
        }

        // General product has no expiry or size, so show the category
        public virtual string GetDetail()
        {
            return _category;
        }

        public virtual bool CanSell()
        {
            return _stock > 0;
        }

        public virtual string GetStatus()
        {
            if (_stock == 0)
            {
                return "Out of stock";
            }
            else if (IsLowStock())
            {
                return "Low stock";
            }
            return "Available";
        }
    }

    // Food and snacks have an expiry date
    public class FoodProduct : Product
    {
        private DateTime _expiryDate;

        public DateTime ExpiryDate
        {
            get { return _expiryDate; }
            set { _expiryDate = value; }
        }

        public FoodProduct(string productId, string barcode, string name, string category, double price, int stock, DateTime expiryDate)
            : base(productId, barcode, name, category, price, stock)
        {
            _expiryDate = expiryDate;
        }

        public bool IsExpired()
        {
            return _expiryDate.Date < DateTime.Today;
        }

        public override string GetTypeName()
        {
            return "Food";
        }

        public override string GetDetail()
        {
            return "Exp: " + _expiryDate.ToString("dd MMM yyyy");
        }

        // We can not sell expired food
        public override bool CanSell()
        {
            return base.CanSell() && IsExpired() == false;
        }

        public override string GetStatus()
        {
            if (IsExpired())
            {
                return "Expired";
            }
            return base.GetStatus();
        }
    }

    // Drinks have a size (ml)
    public class DrinkProduct : Product
    {
        private int _size;

        public int Size
        {
            get { return _size; }
            set { _size = value; }
        }

        public DrinkProduct(string productId, string barcode, string name, string category, double price, int stock, int size)
            : base(productId, barcode, name, category, price, stock)
        {
            _size = size;
        }

        public override string GetTypeName()
        {
            return "Drink";
        }

        public override string GetDetail()
        {
            if (_size >= 1000)
            {
                double liter = _size / 1000.0;
                return "Size: " + liter.ToString("0.#") + " L";
            }
            return "Size: " + _size + " ml";
        }
    }
}
