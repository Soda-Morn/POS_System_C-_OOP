using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Inheritance: Customer is a child of Person (it has Name and Phone too)
    // A normal member gets 5% discount
    public class Customer : Person
    {
        private string _customerId;
        private DateTime _joinDate;
        private int _points;
        private double _totalSpent;

        public string CustomerId
        {
            get { return _customerId; }
        }
        public DateTime JoinDate
        {
            get { return _joinDate; }
        }
        // Only get: points change by AddPoints() and RemovePoints()
        public int Points
        {
            get { return _points; }
        }
        public double TotalSpent
        {
            get { return _totalSpent; }
        }

        // Default constructor
        public Customer() : base()
        {
            _customerId = "";
            _joinDate = DateTime.Today;
        }

        // Parameterized constructor
        public Customer(string customerId, string name, string phone, DateTime joinDate) : base(name, phone)
        {
            _customerId = customerId;
            _joinDate = joinDate;
        }

        // virtual: VipCustomer will override these
        public virtual string GetLevel()
        {
            return "Member";
        }

        public virtual double GetDiscountRate()
        {
            return 0.05;
        }

        // 1 point for every $1
        public void AddPoints(double amount)
        {
            _points = _points + (int)amount;
            _totalSpent = _totalSpent + amount;
        }

        public void RemovePoints(double amount)
        {
            _points = _points - (int)amount;
            _totalSpent = _totalSpent - amount;
            if (_points < 0)
            {
                _points = 0;
            }
        }

        // Use when we load the customer from the database
        public void SetHistory(int points, double totalSpent)
        {
            _points = points;
            _totalSpent = totalSpent;
        }

        // Use when we change Member to VIP: keep the old points and join date
        public void CopyHistory(Customer old)
        {
            _points = old.Points;
            _totalSpent = old.TotalSpent;
            _joinDate = old.JoinDate;
        }

        public override string GetInfo()
        {
            return Name + " - " + GetLevel();
        }
    }

    // VIP customer gets 10% discount
    public class VipCustomer : Customer
    {
        public VipCustomer(string customerId, string name, string phone, DateTime joinDate) : base(customerId, name, phone, joinDate)
        {
        }

        public override string GetLevel()
        {
            return "VIP";
        }

        public override double GetDiscountRate()
        {
            return 0.10;
        }
    }
}
