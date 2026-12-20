using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace MartPOS
{
    // Partial class: the database part of Shop (MS Access + OleDb)
    // Load: read all tables into the DataSet, then make objects for the lists
    // Save: change the row in the DataSet, then da.Update() writes it to the Access file
    public partial class Shop
    {
        OleDbConnection Conn = new OleDbConnection();
        DataSet ds = new DataSet();
        OleDbDataAdapter daUsers;
        OleDbDataAdapter daProducts;
        OleDbDataAdapter daCustomers;
        OleDbDataAdapter daSales;
        OleDbDataAdapter daItems;

        // 1. Open the connection
        private void OpenDatabase()
        {
            string strConn;
            strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\AnajakMart.accdb";

            if (Conn.State == ConnectionState.Open)
            {
                Conn.Close();
            }
            Conn.ConnectionString = strConn;
            Conn.Open();
        }

        // Make an adapter for one table and fill it into the DataSet
        // The command builder makes INSERT, UPDATE, DELETE for da.Update()
        private OleDbDataAdapter MakeAdapter(string sql, string tableName)
        {
            OleDbDataAdapter da = new OleDbDataAdapter(sql, Conn);
            OleDbCommandBuilder cbd = new OleDbCommandBuilder(da);
            cbd.QuotePrefix = "[";   // put [ ] around column names
            cbd.QuoteSuffix = "]";
            cbd.ConflictOption = ConflictOption.OverwriteChanges; // find the row by ID only
            da.Fill(ds, tableName);
            return da;
        }

        // 2. Read all tables and make the objects
        private void LoadFromDatabase()
        {
            OpenDatabase();

            daUsers = MakeAdapter("SELECT * FROM Users", "Users");
            daProducts = MakeAdapter("SELECT * FROM Products ORDER BY ProductId", "Products");
            daCustomers = MakeAdapter("SELECT * FROM Customers ORDER BY CustomerId", "Customers");
            daSales = MakeAdapter("SELECT * FROM Sales ORDER BY SaleDate", "Sales");
            daItems = MakeAdapter("SELECT * FROM SaleItems ORDER BY ItemId", "SaleItems");

            // Users
            foreach (DataRow r in ds.Tables["Users"].Rows)
            {
                User u;
                if (r["UserRole"].ToString() == "Admin")
                {
                    u = new Admin(r["Username"].ToString(), r["UserPassword"].ToString(), r["FullName"].ToString());
                }
                else
                {
                    u = new Cashier(r["Username"].ToString(), r["UserPassword"].ToString(), r["FullName"].ToString());
                }
                _users.Add(u);
            }

            // Products: make Food, Drink or normal Product by the ProductType column
            foreach (DataRow r in ds.Tables["Products"].Rows)
            {
                string id = r["ProductId"].ToString();
                string barcode = r["Barcode"].ToString();
                string name = r["ProductName"].ToString();
                string category = r["Category"].ToString();
                double price = Convert.ToDouble(r["Price"]);
                int stock = Convert.ToInt32(r["Stock"]);
                string type = r["ProductType"].ToString();

                Product p;
                if (type == "Food")
                {
                    p = new FoodProduct(id, barcode, name, category, price, stock, Convert.ToDateTime(r["ExpiryDate"]));
                }
                else if (type == "Drink")
                {
                    p = new DrinkProduct(id, barcode, name, category, price, stock, Convert.ToInt32(r["SizeMl"]));
                }
                else
                {
                    p = new Product(id, barcode, name, category, price, stock);
                }
                p.ImagePath = r["ImagePath"].ToString();
                _products.Add(p);
            }

            // Customers
            foreach (DataRow r in ds.Tables["Customers"].Rows)
            {
                string id = r["CustomerId"].ToString();
                string name = r["CustomerName"].ToString();
                string phone = r["Phone"].ToString();
                DateTime joinDate = Convert.ToDateTime(r["JoinDate"]);

                Customer c;
                if (r["CustomerLevel"].ToString() == "VIP")
                {
                    c = new VipCustomer(id, name, phone, joinDate);
                }
                else
                {
                    c = new Customer(id, name, phone, joinDate);
                }
                c.SetHistory(Convert.ToInt32(r["Points"]), Convert.ToDouble(r["TotalSpent"]));
                _customers.Add(c);
            }

            // Sales and the items of each sale
            foreach (DataRow r in ds.Tables["Sales"].Rows)
            {
                string saleId = r["SaleId"].ToString();

                List<SaleItem> items = new List<SaleItem>();
                foreach (DataRow ri in ds.Tables["SaleItems"].Rows)
                {
                    if (ri["SaleId"].ToString() == saleId)
                    {
                        int qty = Convert.ToInt32(ri["Qty"]);
                        double price = Convert.ToDouble(ri["Price"]);
                        Product p = FindProduct(ri["ProductId"].ToString());
                        if (p == null)
                        {
                            // The product was deleted, so make a simple one only for the receipt
                            p = new Product(ri["ProductId"].ToString(), "", ri["ProductName"].ToString(), "", price, 0);
                        }
                        items.Add(new SaleItem(p, qty, price));
                    }
                }

                // Empty CustomerId = walk-in customer (null)
                Customer c = null;
                string customerId = r["CustomerId"].ToString();
                if (customerId != "")
                {
                    c = FindCustomer(customerId);
                    if (c == null)
                    {
                        // The customer was deleted, keep the name for the receipt
                        c = new Customer(customerId, r["CustomerName"].ToString(), "", DateTime.Today);
                    }
                }

                Sale s = new Sale(saleId, Convert.ToDateTime(r["SaleDate"]), r["CashierName"].ToString(), c, items,
                    Convert.ToDouble(r["Subtotal"]), Convert.ToDouble(r["Discount"]), Convert.ToDouble(r["Tax"]),
                    Convert.ToDouble(r["Total"]), r["PaymentMethod"].ToString(), Convert.ToDouble(r["CashReceived"]));
                if (Convert.ToBoolean(r["IsVoid"]))
                {
                    s.MakeVoid();
                }
                _sales.Add(s);
            }

            // Next ID = the biggest number + 1 (P030 -> P031)
            foreach (Product p in _products)
            {
                int no = Convert.ToInt32(p.ProductId.Substring(1));
                if (no >= _nextProductNo)
                {
                    _nextProductNo = no + 1;
                }
            }
            foreach (Customer c in _customers)
            {
                int no = Convert.ToInt32(c.CustomerId.Substring(1));
                if (no >= _nextCustomerNo)
                {
                    _nextCustomerNo = no + 1;
                }
            }
            foreach (Sale s in _sales)
            {
                int no = Convert.ToInt32(s.SaleId.Substring(1));
                if (no >= _nextSaleNo)
                {
                    _nextSaleNo = no + 1;
                }
            }
        }

        // Find a row in the DataSet by its ID, return null if not found
        private DataRow FindRow(string tableName, string columnName, string id)
        {
            foreach (DataRow r in ds.Tables[tableName].Rows)
            {
                if (r[columnName].ToString() == id)
                {
                    return r;
                }
            }
            return null;
        }

        // 3. Save one product (add a new row or change the old row)
        private void SaveProductToDatabase(Product p)
        {
            DataRow r = FindRow("Products", "ProductId", p.ProductId);
            if (r == null)
            {
                r = ds.Tables["Products"].NewRow();
                r["ProductId"] = p.ProductId;
                ds.Tables["Products"].Rows.Add(r);
            }
            r["Barcode"] = p.Barcode;
            r["ProductName"] = p.Name;
            r["Category"] = p.Category;
            r["Price"] = p.Price;
            r["Stock"] = p.Stock;
            r["ImagePath"] = p.ImagePath;
            r["ProductType"] = "General";
            r["ExpiryDate"] = DBNull.Value;
            r["SizeMl"] = 0;

            // as: get the child class to save the extra field
            FoodProduct f = p as FoodProduct;
            if (f != null)
            {
                r["ProductType"] = "Food";
                r["ExpiryDate"] = f.ExpiryDate;
            }
            DrinkProduct d = p as DrinkProduct;
            if (d != null)
            {
                r["ProductType"] = "Drink";
                r["SizeMl"] = d.Size;
            }

            daProducts.Update(ds, "Products");
        }

        private void SaveCustomerToDatabase(Customer c)
        {
            DataRow r = FindRow("Customers", "CustomerId", c.CustomerId);
            if (r == null)
            {
                r = ds.Tables["Customers"].NewRow();
                r["CustomerId"] = c.CustomerId;
                ds.Tables["Customers"].Rows.Add(r);
            }
            r["CustomerName"] = c.Name;
            r["Phone"] = c.Phone;
            r["CustomerLevel"] = c.GetLevel();
            r["JoinDate"] = c.JoinDate;
            r["Points"] = c.Points;
            r["TotalSpent"] = c.TotalSpent;

            daCustomers.Update(ds, "Customers");
        }

        // A new sale adds 1 row in Sales and the items in SaleItems
        // An old sale only changes IsVoid
        private void SaveSaleToDatabase(Sale s)
        {
            DataRow r = FindRow("Sales", "SaleId", s.SaleId);
            if (r == null)
            {
                r = ds.Tables["Sales"].NewRow();
                r["SaleId"] = s.SaleId;
                r["SaleDate"] = s.Date;
                r["CashierName"] = s.CashierName;
                r["CustomerId"] = "";
                if (s.Customer != null)
                {
                    r["CustomerId"] = s.Customer.CustomerId;
                }
                r["CustomerName"] = s.GetCustomerName();
                r["Subtotal"] = s.Subtotal;
                r["Discount"] = s.Discount;
                r["Tax"] = s.Tax;
                r["Total"] = s.Total;
                r["PaymentMethod"] = s.PaymentMethod;
                r["CashReceived"] = s.CashReceived;
                ds.Tables["Sales"].Rows.Add(r);

                for (int i = 0; i < s.Items.Count; i++)
                {
                    SaleItem item = s.Items[i];
                    DataRow ri = ds.Tables["SaleItems"].NewRow();
                    ri["ItemId"] = s.SaleId + "-" + (i + 1).ToString("00"); // S0001-01, S0001-02 ...
                    ri["SaleId"] = s.SaleId;
                    ri["ProductId"] = item.Product.ProductId;
                    ri["ProductName"] = item.Product.Name;
                    ri["Qty"] = item.Qty;
                    ri["Price"] = item.Price;
                    ds.Tables["SaleItems"].Rows.Add(ri);
                }
            }
            r["IsVoid"] = s.IsVoid;

            daSales.Update(ds, "Sales");
            daItems.Update(ds, "SaleItems");
        }

        // 4. Delete one row (example: DeleteRowFromDatabase(daProducts, "Products", "ProductId", "P001"))
        private void DeleteRowFromDatabase(OleDbDataAdapter da, string tableName, string columnName, string id)
        {
            DataRow r = FindRow(tableName, columnName, id);
            if (r != null)
            {
                r.Delete();
                da.Update(ds, tableName);
            }
        }
    }
}
