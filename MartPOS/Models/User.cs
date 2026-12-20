using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Inheritance: User is a child of Person
    // Admin and Cashier are children of User
    public class User : Person
    {
        // Encapsulation: nobody can read the password from outside
        private string _username;
        private string _password;

        public string Username
        {
            get { return _username; }
        }

        public User(string username, string password, string name) : base(name, "")
        {
            _username = username;
            _password = password;
        }

        public bool CheckPassword(string password)
        {
            return _password == password;
        }

        // virtual: each role will override these methods
        public virtual string GetRole()
        {
            return "User";
        }

        public virtual bool CanManageProducts()
        {
            return false;
        }

        public virtual bool CanDeleteCustomer()
        {
            return false;
        }

        public virtual bool CanVoidSale()
        {
            return false;
        }

        public override string GetInfo()
        {
            return Name + " (" + GetRole() + ")";
        }
    }

    // Admin (shop owner) can do everything
    public class Admin : User
    {
        public Admin(string username, string password, string name) : base(username, password, name)
        {
        }

        public override string GetRole()
        {
            return "Admin";
        }

        public override bool CanManageProducts()
        {
            return true;
        }

        public override bool CanDeleteCustomer()
        {
            return true;
        }

        public override bool CanVoidSale()
        {
            return true;
        }
    }

    // Cashier can sell and add customers, but can not change products or void a sale
    public class Cashier : User
    {
        public Cashier(string username, string password, string name) : base(username, password, name)
        {
        }

        public override string GetRole()
        {
            return "Cashier";
        }
    }
}
