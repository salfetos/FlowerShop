using Microsoft.Data.Sqlite;

namespace FlowerShop
{
    public class Database
    {
        private readonly string connectionString = "Data Source=FlowerShop.db";

        public void CreateDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS Categories (
                    CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Suppliers (
                    SupplierID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT,
                    Address TEXT
                );

                CREATE TABLE IF NOT EXISTS Customers (
                    CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Phone TEXT
                );

                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Position TEXT,
                    Phone TEXT
                );

                CREATE TABLE IF NOT EXISTS Flowers (
                    FlowerID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Price REAL NOT NULL,
                    CategoryID INTEGER,
                    SupplierID INTEGER,
                    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
                    FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
                );

                CREATE TABLE IF NOT EXISTS Orders (
                    OrderID INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerID INTEGER,
                    EmployeeID INTEGER,
                    OrderDate TEXT,
                    Status TEXT,
                    TotalAmount REAL,
                    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
                    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
                );

                CREATE TABLE IF NOT EXISTS OrderItems (
                    OrderItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderID INTEGER,
                    FlowerID INTEGER,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
                    FOREIGN KEY (FlowerID) REFERENCES Flowers(FlowerID)
                );

                CREATE TABLE IF NOT EXISTS Payments (
                    PaymentID INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderID INTEGER,
                    PaymentDate TEXT,
                    Amount REAL,
                    PaymentMethod TEXT,
                    Status TEXT,
                    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
                );";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}