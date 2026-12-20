using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MartPOS
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // One Shop object for the whole app
            Shop shop = new Shop("Anajak Mart", "#25, St. 271, Phnom Penh", "012 345 678");

            // Show Login first. After Logout, show Login again.
            while (true)
            {
                LoginForm login = new LoginForm(shop);
                if (login.ShowDialog() != DialogResult.OK)
                {
                    break; // user closed the login window
                }
                MainForm main = new MainForm(shop, login.LoggedUser);
                Application.Run(main);
                if (main.IsLogout == false)
                {
                    break; // user closed the main window
                }
            }
        }
    }
}
