# Anajak Mart POS

A Point of Sale (POS) program for a small mart, made with **C# WinForms (.NET Framework 4.7.2)**.
It is my Major Assignment for **Object-Oriented Programming I**.

The cashier picks products on the left, the order shows on the right, then the customer pays and gets a receipt.

---

## 1. Features

### Login
- Login with username and password.
- Two roles: **Admin** and **Cashier** (see part 4).
- Logout goes back to the login screen.

### Dashboard (Admin)
- Today's sales, compared with yesterday (%).
- Orders today and average per order.
- Items sold today.
- Low stock and expired products count.
- Chart of sales for the last 7 days.
- Top selling products, recent sales and stock alert lists.

### Sell (POS)
- Products show as cards with a picture, price, stock and a status badge (Available / Low stock / Out of stock / Expired).
- Filter products by category tabs (with the number of products in each tab).
- Search by name, ID or barcode. Type a barcode and press **Enter** to add it to the cart.
- **Add to Cart** / **Add More (n)** / **Not Available** button on each card.
- Order Summary: change the quantity with + / -, or remove an item.
- Choose a customer or add a new customer quickly.
- Member gets **5%** discount, VIP gets **10%** discount.
- VAT **10%**, total in Dollar and Riel (1 USD = 4,100 Riel).
- Cannot sell more than the stock, and cannot sell expired food.

### Payment and Receipt
- Pay by **Cash**, **ABA KHQR** or **Card**.
- Quick cash buttons: Exact, $5, $10, $20, $50, $100.
- Shows the change in Dollar and Riel, or how much money is still missing.
- Receipt window, and **Print Receipt** with print preview (80mm paper).
- Customer gets points after buying.

### Products
- List all products with ID, barcode, name, category, type, price, stock, detail and status.
- Search and filter by category.
- **Add / Edit / Delete** product (Admin only).
- Food and Snacks have an expiry date. Drinks have a size (ml).
- Add a product photo (or it uses a picture with the category icon).

### Customers
- List customers with level, discount, points, total spent and number of orders.
- Search and filter by level (Member / VIP).
- Add and edit customers. Delete customer is for Admin only.
- Check phone number (digits only, at least 8 digits, not used by another customer).

### Sales History
- List all receipts with date, customer, cashier, items, payment, discount and total.
- Filter by day (Today, or the last 7 days) and search by receipt number, customer or cashier.
- View and print any receipt again.
- **Void Sale** (Admin only): puts the stock back and takes back the customer points.

---

## 2. Project Structure

```
MartPOS/
├── MartPOS.sln                  Solution file (open this in Visual Studio)
├── README.md                    This file
└── MartPOS/
    ├── Program.cs               Start of the program: login, then the main form
    ├── Theme.cs                 Colors, icons, rounded corners and grid style
    ├── App.config
    ├── AnajakMart.accdb         MS Access database (2 logins + 5 starting products)
    ├── Properties/
    │   └── AssemblyInfo.cs
    │
    ├── Models/                  Classes for the data (OOP part)
    │   ├── Person.cs            Base class for people (Name, Phone)
    │   ├── User.cs              User : Person, and Admin / Cashier : User
    │   ├── Customer.cs          Customer : Person, and VipCustomer : Customer
    │   ├── Product.cs           Product, FoodProduct : Product, DrinkProduct : Product
    │   ├── SaleItem.cs          One line in a sale (product, qty, price)
    │   ├── Cart.cs              The order that the cashier is making now
    │   ├── Sale.cs              IPrintable interface and the Sale class (receipt)
    │   ├── TopProduct.cs        Data for the top selling products list
    │   ├── Shop.cs              Main shop class (partial): lists and constructor
    │   ├── Shop_Product.cs      Shop (partial): add / update / delete / search products
    │   ├── Shop_Customer.cs     Shop (partial): add / update / delete / search customers
    │   ├── Shop_Sale.cs         Shop (partial): checkout, void and search sales
    │   ├── Shop_Report.cs       Shop (partial): reports with LINQ for the dashboard
    │   ├── Shop_User.cs         Shop (partial): users and login
    │   └── Shop_Database.cs     Shop (partial): load and save the data in MS Access (OleDb)
    │
    ├── Forms/                   Windows (dialogs)
    │   ├── LoginForm            Login screen
    │   ├── MainForm             Main window with the left menu and top bar
    │   ├── PaymentForm          Choose payment method and enter cash
    │   ├── ReceiptForm          Show and print the receipt
    │   ├── ProductForm          Add / edit a product
    │   └── CustomerForm         Add / edit a customer
    │
    ├── Pages/                   Pages that show inside the MainForm
    │   ├── DashboardPage        Summary cards, chart and lists
    │   ├── SellPage             POS screen (products left, order right)
    │   ├── ProductsPage         Product list
    │   ├── CustomersPage        Customer list
    │   └── SalesPage            Sales history
    │
    ├── Controls/                Small custom controls (UserControl)
    │   ├── ProductCard          One product card on the Sell page
    │   └── CartItemRow          One item row in the Order Summary
    │
    └── Images/                  Put product photos here (P001.jpg, P002.png ...)
```

### OOP topics in this project

| Topic | Where |
|---|---|
| Class and object | `Product`, `Customer`, `Sale`, `Cart`, `Shop` ... |
| Fields, properties, encapsulation | Private fields with `get` / `set`, e.g. `Product.Stock` can only change with `AddStock` / `TakeStock`, password is private in `User` |
| Default and parameterized constructor | `Product()` and `Product(id, name, ...)`, `Customer()` and `Customer(...)` |
| Methods with parameters and return values | `Cart.GetTotal(c, rate)`, `Shop.Checkout(...)`, `Shop.SearchProducts(keyword, category)` |
| Inheritance | `Person → User → Admin / Cashier`, `Person → Customer → VipCustomer`, `Product → FoodProduct / DrinkProduct` |
| Virtual / override | `GetRole()`, `GetLevel()`, `GetDiscountRate()`, `GetStatus()`, `CanSell()`, `GetDetail()` |
| Polymorphism | `List<Product>` holds Food and Drink products, `User` can be Admin or Cashier |
| Interface | `IPrintable` implemented by `Sale` |
| Partial class | `Shop` is split into 7 files, plus every Form `.cs` / `.Designer.cs` |
| `List<T>` | `List<Product>`, `List<Customer>`, `List<Sale>`, `List<SaleItem>`, `List<User>` |
| Add / update / delete / search | In `Shop_Product.cs`, `Shop_Customer.cs`, `Shop_Sale.cs` |
| Calculation | Subtotal, discount, VAT, total, change, Riel, points, reports |
| Input validation | `ProductForm`, `CustomerForm`, `PaymentForm`, `LoginForm` |
| `is` / `as` | `ProductForm`, `CustomerForm`, `Shop_Report.GetExpired()` |
| Nullable | `DateTime? day` in `SearchSales`, `Customer c = null` for walk-in |
| Lambda / LINQ | `Where`, `Sum`, `Sort((x, y) => ...)` in `Shop_Report.cs` |
| Database (MS Access + OleDb) | `Shop_Database.cs`: `OleDbConnection`, `OleDbDataAdapter`, `DataSet`, `OleDbCommandBuilder`, `da.Update()` |
| Event (delegate) | `ProductCard.AddClick`, `CartItemRow.PlusClick / MinusClick / RemoveClick` |

---

## 3. How to Set Up

### What you need
- Windows 10 or 11
- **Visual Studio 2019 or 2022** with the workload **.NET desktop development**
- **.NET Framework 4.7.2** (Visual Studio installs it with the workload)
- **Microsoft Access Database Engine** (ACE OLEDB 12.0, 64-bit). It comes with MS Office, or download "Microsoft Access Database Engine 2016 Redistributable" from Microsoft.

### Steps
1. Copy the `MartPOS` folder to your computer, for example `D:\Coding-Practice\CSharp\MartPOS`.
2. Open `MartPOS.sln` in Visual Studio.
3. Press **F5** (or click **Start**) to build and run.
4. Login with one of the accounts below.

### Login accounts

| Role | Username | Password | Name |
|---|---|---|---|
| Admin | `admin` | `admin123` | Soda MORN |
| Cashier | `cashier` | `1234` | Nary |

You can change the accounts in the **Users** table of the database (see part 4 below).

### Product photos (optional)
- Put a photo in the `Images` folder with the product ID as the name: `P001.jpg` or `P001.png`.
- Or add a photo in the program: **Products → Edit → Photo...**
- If there is no photo, the program draws a picture with the category icon.

### Change the shop information
Open `Program.cs` and change this line:

```csharp
Shop shop = new Shop("Anajak Mart", "#25, St. 271, Phnom Penh", "012 345 678");
```

### Database (MS Access)
All data is saved in `AnajakMart.accdb`, so nothing is lost when you close the program.

| Table | What it keeps |
|---|---|
| Users | Username, UserPassword, FullName, UserRole (Admin / Cashier) |
| Products | ProductId, Barcode, ProductName, Category, ProductType (Food / Drink / General), Price, Stock, ExpiryDate, SizeMl, ImagePath |
| Customers | CustomerId, CustomerName, Phone, CustomerLevel (Member / VIP), JoinDate, Points, TotalSpent |
| Sales | SaleId, SaleDate, CashierName, CustomerId, CustomerName, Subtotal, Discount, Tax, Total, PaymentMethod, CashReceived, IsVoid |
| SaleItems | ItemId, SaleId, ProductId, ProductName, Qty, Price |

How it works:
1. When the program starts, `LoadFromDatabase()` reads all tables into a `DataSet` and makes the objects (`FoodProduct`, `VipCustomer`, `Sale` ...).
2. When you add, edit or delete (product, customer) or pay / void a sale, the `Shop` method changes the list **and** the row in the `DataSet`, then `da.Update()` saves it to the Access file.
3. The database starts with 5 products (one in each category) and no customers or sales. Add your own data in the program and it is saved.

Important:
- Visual Studio copies `AnajakMart.accdb` to `bin\Debug\` when you build. **The program uses the copy in `bin\Debug`**, so open that file to see your data.
- To start again from the 5 products, close the program and delete `bin\Debug\AnajakMart.accdb`, then build and run again (Visual Studio copies the clean file back).
- To change a login (for example the admin password), close the program, open `bin\Debug\AnajakMart.accdb` in MS Access, and edit the **Users** table.
- Close MS Access before you run the program, so the file is not locked.

---

## 4. Roles

| Feature | Admin | Cashier |
|---|:---:|:---:|
| Dashboard | ✔ | ✔ |
| Sell (POS), payment, print receipt | ✔ | ✔ |
| View products | ✔ | ✔ |
| Add / edit / delete product | ✔ | ✘ |
| View, add and edit customers | ✔ | ✔ |
| Delete customer | ✔ | ✘ |
| View sales history and receipts | ✔ | ✔ |
| Void sale | ✔ | ✘ |
| First page after login | Dashboard | Sell (POS) |

The rules are in `Models/User.cs`:
- `User` has virtual methods `CanManageProducts()`, `CanDeleteCustomer()` and `CanVoidSale()` that return `false`.
- `Admin` overrides them to return `true`.
- `Cashier` only overrides `GetRole()`.

### Customer levels

| Level | Discount | Class |
|---|---|---|
| Walk-in | 0% | (no customer) |
| Member | 5% | `Customer` |
| VIP | 10% | `VipCustomer` |

---

## 5. Author

- **Name:** Soda MORN
- **Subject:** Object-Oriented Programming I – Major Assignment
