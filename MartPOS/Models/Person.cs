using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Inheritance: Person is the parent class (base class) of User and Customer
    public class Person
    {
        // Encapsulation: fields are private, other classes use the properties
        private string _name;
        private string _phone;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        // Default constructor
        public Person()
        {
            _name = "";
            _phone = "";
        }

        // Parameterized constructor
        public Person(string name, string phone)
        {
            _name = name;
            _phone = phone;
        }

        // virtual: child class can change this method
        public virtual string GetInfo()
        {
            return _name + " (" + _phone + ")";
        }
    }
}
