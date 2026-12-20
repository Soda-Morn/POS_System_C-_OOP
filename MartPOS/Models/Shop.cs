using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: Shop is one class but we split it into 7 files
    // Shop.cs          - lists, constructor
    // Shop_Product.cs  - add, update, delete, search products
    // Shop_Customer.cs - add, update, delete, search customers
    // Shop_Sale.cs     - checkout (pay), void sale, search sales
    // Shop_Report.cs   - numbers for the dashboard
    // Shop_User.cs     - login users
    // Shop_Database.cs - load and save the data in MS Access
    public partial class Shop
    {
        // Composition: Shop has a list of products, customers, sales and users
        private List<Product> _products = new List<Product>();
        private List<Customer> _customers = new List<Customer>();
        private List<Sale> _sales = new List<Sale>();
        private List<User> _users = new List<User>();

        // Use these numbers to make new ID (P001, C001, S0001)
        private int _nextProductNo = 1;
        private int _nextCustomerNo = 1;
        private int _nextSaleNo = 1;

        private string _shopName;
        private string _address;
        private string _phone;
        private double _taxRate = 0.10;    // VAT 10%
        private double _exchangeRate = 4100; // 1$ = 4100 Riel

        public string ShopName
        {
            get { return _shopName; }
        }
        public string Address
        {
            get { return _address; }
        }
        public string Phone
        {
            get { return _phone; }
        }
        public double TaxRate
        {
            get { return _taxRate; }
        }
        public double ExchangeRate
        {
            get { return _exchangeRate; }
        }
        public List<Product> Products
        {
            get { return _products; }
        }
        public List<Customer> Customers
        {
            get { return _customers; }
        }
        public List<Sale> Sales
        {
            get { return _sales; }
        }

        // Default constructor
        public Shop()
        {
            _shopName = "My Mart";
            _address = "";
            _phone = "";
        }

        // Parameterized constructor
        public Shop(string shopName, string address, string phone)
        {
            _shopName = shopName;
            _address = address;
            _phone = phone;

            // Read the data from the Access file
            LoadFromDatabase();
        }

        // Change dollar to riel (round to 100 riel, because we do not have small riel)
        public double ToRiel(double dollar)
        {
            return Math.Round(dollar * _exchangeRate / 100) * 100;
        }
    }
}
