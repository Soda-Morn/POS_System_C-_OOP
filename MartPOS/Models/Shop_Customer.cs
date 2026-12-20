using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: the Customer part of Shop
    public partial class Shop
    {
        // Make a new ID: C001, C002, ...
        public string NewCustomerId()
        {
            string id = "C" + _nextCustomerNo.ToString("000");
            _nextCustomerNo++;
            return id;
        }

        public void AddCustomer(Customer c)
        {
            _customers.Add(c);
            SaveCustomerToDatabase(c);
        }

        public Customer FindCustomer(string customerId)
        {
            foreach (Customer c in _customers)
            {
                if (c.CustomerId == customerId)
                {
                    return c;
                }
            }
            return null;
        }

        public bool PhoneExists(string phone, string exceptCustomerId)
        {
            foreach (Customer c in _customers)
            {
                if (c.Phone == phone && c.CustomerId != exceptCustomerId)
                {
                    return true;
                }
            }
            return false;
        }

        // Put the new object in the same place, and keep the old points
        public bool UpdateCustomer(Customer newCustomer)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].CustomerId == newCustomer.CustomerId)
                {
                    newCustomer.CopyHistory(_customers[i]);
                    _customers[i] = newCustomer;
                    SaveCustomerToDatabase(newCustomer);
                    return true;
                }
            }
            return false;
        }

        public bool DeleteCustomer(string customerId)
        {
            Customer c = FindCustomer(customerId);
            if (c == null)
            {
                return false;
            }
            _customers.Remove(c);
            DeleteRowFromDatabase(daCustomers, "Customers", "CustomerId", customerId);
            return true;
        }

        // How many times this customer bought (not void)
        public int CountOrdersOf(string customerId)
        {
            int count = 0;
            foreach (Sale s in _sales)
            {
                if (s.IsVoid == false && s.Customer != null && s.Customer.CustomerId == customerId)
                {
                    count++;
                }
            }
            return count;
        }

        // Search by ID, name or phone
        public List<Customer> SearchCustomers(string keyword)
        {
            List<Customer> result = new List<Customer>();
            string k = keyword.Trim().ToLower();
            foreach (Customer c in _customers)
            {
                if (c.CustomerId.ToLower().Contains(k) || c.Name.ToLower().Contains(k) || c.Phone.Contains(k))
                {
                    result.Add(c);
                }
            }
            return result;
        }
    }
}
