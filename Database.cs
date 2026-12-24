using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using FlowerShop.Models;

namespace FlowerShop
{
    public class Database
    {
        private readonly string connectionString = "Data Source=FlowerShop.db";

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }

        public void CreateDatabase()
        {
            using (var connection = GetConnection())
            {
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
                    Phone TEXT,
                    Login TEXT NOT NULL,
                    Password TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Position TEXT,
                    Phone TEXT,
                    Login TEXT NOT NULL,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Flowers (
                    FlowerID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL DEFAULT 0,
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

        public void SeedData()
        {
            using (var connection = GetConnection())
            {
                string checkSql = "SELECT COUNT(*) FROM Categories";
                using (var checkCmd = new SqliteCommand(checkSql, connection))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0) return;
                }

                string sql = @"
                INSERT INTO Categories (Name) VALUES ('Розы'), ('Тюльпаны'), ('Букеты');

                INSERT INTO Suppliers (Name, Phone, Address) VALUES 
                    ('Цветочная база №1', '123-456', 'ул. Садовая, 1'),
                    ('ИмпортФлор', '789-012', 'ул. Лесная, 5');

                INSERT INTO Customers (FirstName, LastName, Phone, Login, Password) VALUES 
                    ('Иван', 'Иванов', '111-222', 'ivan', '1234'),
                    ('Мария', 'Петрова', '333-444', 'maria', '1234');

                INSERT INTO Employees (FirstName, LastName, Position, Phone, Login, Password, Role) VALUES 
                    ('Анна', 'Сидорова', 'Администратор', '555-666', 'admin', 'admin123', 'Admin'),
                    ('Петр', 'Козлов', 'Менеджер', '777-888', 'manager', 'manager123', 'Manager');

                INSERT INTO Flowers (Name, Price, Stock, CategoryID, SupplierID) VALUES 
                    ('Роза красная', 150.0, 100, 1, 1),
                    ('Роза белая', 160.0, 50, 1, 1),
                    ('Тюльпан желтый', 80.0, 200, 2, 2),
                    ('Букет весенний', 1200.0, 10, 3, 2),
                    ('Букет премиум', 3500.0, 5, 3, 1);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // ===== АВТОРИЗАЦИЯ =====

        public Customer? LoginCustomer(string login, string password)
        {
            using var connection = GetConnection();
            string sql = "SELECT * FROM Customers WHERE Login = @login AND Password = @password";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Customer
                {
                    CustomerID = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Login = reader.GetString(4),
                    Password = reader.GetString(5)
                };
            }
            return null;
        }

        public Employee? LoginEmployee(string login, string password)
        {
            using var connection = GetConnection();
            string sql = "SELECT * FROM Employees WHERE Login = @login AND Password = @password";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Employee
                {
                    EmployeeID = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Position = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Login = reader.GetString(5),
                    Password = reader.GetString(6),
                    Role = reader.GetString(7)
                };
            }
            return null;
        }

        // ===== ТОВАРЫ =====

        public List<Flower> GetFlowers(string? search = null, int? categoryId = null, double? minPrice = null, double? maxPrice = null, string sortBy = "name")
        {
            using var connection = GetConnection();
            var sql = "SELECT FlowerID, Name, Price, Stock, CategoryID, SupplierID FROM Flowers WHERE 1=1";
            var cmd = new SqliteCommand();
            cmd.Connection = connection;

            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND Name LIKE @search";
                cmd.Parameters.AddWithValue("@search", $"%{search}%");
            }
            if (categoryId.HasValue)
            {
                sql += " AND CategoryID = @cat";
                cmd.Parameters.AddWithValue("@cat", categoryId.Value);
            }
            if (minPrice.HasValue)
            {
                sql += " AND Price >= @min";
                cmd.Parameters.AddWithValue("@min", minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                sql += " AND Price <= @max";
                cmd.Parameters.AddWithValue("@max", maxPrice.Value);
            }

            sql += sortBy switch
            {
                "price_asc" => " ORDER BY Price ASC",
                "price_desc" => " ORDER BY Price DESC",
                "name" => " ORDER BY Name ASC",
                _ => " ORDER BY FlowerID ASC"
            };

            cmd.CommandText = sql;
            var list = new List<Flower>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Flower
                {
                    FlowerID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDouble(2),
                    Stock = reader.GetInt32(3),
                    CategoryID = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    SupplierID = reader.IsDBNull(5) ? 0 : reader.GetInt32(5)
                });
            }
            return list;
        }

        public Flower? GetFlowerById(int id)
        {
            using var connection = GetConnection();
            string sql = "SELECT FlowerID, Name, Price, Stock, CategoryID, SupplierID FROM Flowers WHERE FlowerID = @id";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Flower
                {
                    FlowerID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDouble(2),
                    Stock = reader.GetInt32(3),
                    CategoryID = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    SupplierID = reader.IsDBNull(5) ? 0 : reader.GetInt32(5)
                };
            }
            return null;
        }

        public bool AddFlower(Flower flower)
        {
            using var connection = GetConnection();
            string sql = "INSERT INTO Flowers (Name, Price, Stock, CategoryID, SupplierID) VALUES (@name, @price, @stock, @cat, @sup)";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", flower.Name);
            cmd.Parameters.AddWithValue("@price", flower.Price);
            cmd.Parameters.AddWithValue("@stock", flower.Stock);
            cmd.Parameters.AddWithValue("@cat", flower.CategoryID);
            cmd.Parameters.AddWithValue("@sup", flower.SupplierID);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateFlower(Flower flower)
        {
            using var connection = GetConnection();
            string sql = "UPDATE Flowers SET Name = @name, Price = @price, Stock = @stock, CategoryID = @cat, SupplierID = @sup WHERE FlowerID = @id";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", flower.Name);
            cmd.Parameters.AddWithValue("@price", flower.Price);
            cmd.Parameters.AddWithValue("@stock", flower.Stock);
            cmd.Parameters.AddWithValue("@cat", flower.CategoryID);
            cmd.Parameters.AddWithValue("@sup", flower.SupplierID);
            cmd.Parameters.AddWithValue("@id", flower.FlowerID);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ===== ЗАКАЗЫ =====

        public int CreateOrder(int customerId, double totalAmount)
        {
            using var connection = GetConnection();
            string sql = @"INSERT INTO Orders (CustomerID, OrderDate, Status, TotalAmount) 
                           VALUES (@cid, @date, 'Новый', @total);
                           SELECT last_insert_rowid();";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@cid", customerId);
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("@total", totalAmount);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void AddOrderItem(int orderId, int flowerId, int quantity, double unitPrice)
        {
            using var connection = GetConnection();
            string sql = "INSERT INTO OrderItems (OrderID, FlowerID, Quantity, UnitPrice) VALUES (@oid, @fid, @qty, @price)";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@oid", orderId);
            cmd.Parameters.AddWithValue("@fid", flowerId);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@price", unitPrice);
            cmd.ExecuteNonQuery();

            string stockSql = "UPDATE Flowers SET Stock = Stock - @qty WHERE FlowerID = @fid";
            using var stockCmd = new SqliteCommand(stockSql, connection);
            stockCmd.Parameters.AddWithValue("@qty", quantity);
            stockCmd.Parameters.AddWithValue("@fid", flowerId);
            stockCmd.ExecuteNonQuery();
        }

        public List<Order> GetOrders()
        {
            using var connection = GetConnection();
            string sql = "SELECT OrderID, CustomerID, EmployeeID, OrderDate, Status, TotalAmount FROM Orders ORDER BY OrderID DESC";
            using var cmd = new SqliteCommand(sql, connection);
            var list = new List<Order>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Order
                {
                    OrderID = reader.GetInt32(0),
                    CustomerID = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    EmployeeID = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    OrderDate = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Status = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    TotalAmount = reader.IsDBNull(5) ? 0 : reader.GetDouble(5)
                });
            }
            return list;
        }

        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            using var connection = GetConnection();
            string sql = "UPDATE Orders SET Status = @status WHERE OrderID = @id";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@status", newStatus);
            cmd.Parameters.AddWithValue("@id", orderId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            using var connection = GetConnection();
            string sql = @"SELECT oi.OrderItemID, oi.OrderID, oi.FlowerID, f.Name, oi.Quantity, oi.UnitPrice
                           FROM OrderItems oi
                           JOIN Flowers f ON oi.FlowerID = f.FlowerID
                           WHERE oi.OrderID = @oid";
            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@oid", orderId);
            var list = new List<OrderItem>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderItem
                {
                    OrderItemID = reader.GetInt32(0),
                    OrderID = reader.GetInt32(1),
                    FlowerID = reader.GetInt32(2),
                    FlowerName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDouble(5)
                });
            }
            return list;
        }
    }
}