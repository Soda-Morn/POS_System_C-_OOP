using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartPOS
{
    // Partial class: the login part of Shop
    public partial class Shop
    {
        public User AddUser(User u)
        {
            _users.Add(u);
            return u;
        }

        // Return the user when username and password are correct, if not return null
        public User Login(string username, string password)
        {
            foreach (User u in _users)
            {
                if (u.Username == username.Trim().ToLower() && u.CheckPassword(password))
                {
                    return u;
                }
            }
            return null;
        }
    }
}
