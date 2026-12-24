using System;
using System.Collections.Generic;
using FlowerShop.Models;
using Microsoft.Data.Sqlite;

namespace FlowerShop
{
    class Program
    {
        static Database db = new Database();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            db.CreateDatabase();
            db.SeedData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЦВЕТОЧНЫЙ МАГАЗИН ===");
                Console.WriteLine("1. Вход для покупателя");
                Console.WriteLine("2. Вход для сотрудника (админ/менеджер)");
                Console.WriteLine("3. Регистрация покупателя");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        LoginCustomerFlow();
                        break;
                    case "2":
                        LoginEmployeeFlow();
                        break;
                    case "3":
                        RegisterCustomerFlow();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void RegisterCustomerFlow()
        {
            Console.Clear();
            Console.WriteLine("=== РЕГИСТРАЦИЯ ПОКУПАТЕЛЯ ===");
            try
            {
                Console.Write("Введите логин: ");
                string login = Console.ReadLine() ?? "";
                Console.Write("Введите пароль: ");
                string password = Console.ReadLine() ?? "";
                Console.Write("Имя: ");
                string firstName = Console.ReadLine() ?? "";
                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine() ?? "";
                Console.Write("Телефон: ");
                string phone = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Логин и пароль не могут быть пустыми!");
                    Console.ReadKey();
                    return;
                }

                using var conn = db.GetConnection();
                string sql = "INSERT INTO Customers (FirstName, LastName, Phone, Login, Password) VALUES (@fn, @ln, @ph, @l, @p)";
                using var cmd = new SqliteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@fn", firstName);
                cmd.Parameters.AddWithValue("@ln", lastName);
                cmd.Parameters.AddWithValue("@ph", phone);
                cmd.Parameters.AddWithValue("@l", login);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.ExecuteNonQuery();

                Console.WriteLine("Покупатель зарегистрирован! Нажмите клавишу...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void LoginCustomerFlow()
        {
            Console.Clear();
            Console.WriteLine("=== ВХОД ПОКУПАТЕЛЯ ===");
            Console.Write("Логин: ");
            string login = Console.ReadLine() ?? "";
            Console.Write("Пароль: ");
            string password = Console.ReadLine() ?? "";

            try
            {
                var customer = db.LoginCustomer(login, password);
                if (customer == null)
                {
                    Console.WriteLine("Неверный логин или пароль!");
                    Console.ReadKey();
                    return;
                }
                CustomerMenu(customer);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка авторизации: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void LoginEmployeeFlow()
        {
            Console.Clear();
            Console.WriteLine("=== ВХОД СОТРУДНИКА ===");
            Console.Write("Логин: ");
            string login = Console.ReadLine() ?? "";
            Console.Write("Пароль: ");
            string password = Console.ReadLine() ?? "";

            try
            {
                var emp = db.LoginEmployee(login, password);
                if (emp == null)
                {
                    Console.WriteLine("Неверный логин или пароль!");
                    Console.ReadKey();
                    return;
                }
                EmployeeMenu(emp);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка авторизации: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void CustomerMenu(Customer customer)
        {
            Cart cart = new Cart();
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ ПОКУПАТЕЛЯ: {customer} ===");
                Console.WriteLine("1. Каталог цветов (поиск, фильтр, сортировка)");
                Console.WriteLine("2. Корзина");
                Console.WriteLine("3. Оформить заказ");
                Console.WriteLine("0. Выход в главное меню");
                Console.Write("Выберите пункт: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CatalogMenu(cart);
                        break;
                    case "2":
                        ShowCart(cart);
                        break;
                    case "3":
                        Checkout(cart, customer);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CatalogMenu(Cart cart)
        {
            Console.Clear();
            Console.WriteLine("=== КАТАЛОГ ===");
            Console.Write("Поиск по названию (Enter — без поиска): ");
            string? search = Console.ReadLine();

            Console.Write("Фильтр по категории (1-Розы, 2-Тюльпаны, 3-Букеты, Enter — все): ");
            string? catInput = Console.ReadLine();
            int? catId = int.TryParse(catInput, out int c) ? c : null;

            Console.Write("Мин. цена (Enter — без ограничения): ");
            string? minInput = Console.ReadLine();
            double? minPrice = double.TryParse(minInput, out double min) ? min : null;

            Console.Write("Макс. цена (Enter — без ограничения): ");
            string? maxInput = Console.ReadLine();
            double? maxPrice = double.TryParse(maxInput, out double max) ? max : null;

            Console.WriteLine("\nСортировка: 1-по названию, 2-по цене (возр), 3-по цене (убыв)");
            Console.Write("Выберите сортировку: ");
            string? sortChoice = Console.ReadLine();
            string sortBy = sortChoice switch
            {
                "2" => "price_asc",
                "3" => "price_desc",
                _ => "name"
            };

            try
            {
                var flowers = db.GetFlowers(search, catId, minPrice, maxPrice, sortBy);
                Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");
                if (flowers.Count == 0)
                {
                    Console.WriteLine("Ничего не найдено.");
                    Console.ReadKey();
                    return;
                }

                foreach (var f in flowers)
                    Console.WriteLine(f);

                Console.Write("\nВведите ID цветка для добавления в корзину (Enter — пропустить): ");
                string? idInput = Console.ReadLine();
                if (int.TryParse(idInput, out int flowerId))
                {
                    var flower = db.GetFlowerById(flowerId);
                    if (flower == null)
                    {
                        Console.WriteLine("Цветок не найден!");
                        Console.ReadKey();
                        return;
                    }

                    Console.Write("Количество: ");
                    string? qtyInput = Console.ReadLine();
                    if (!int.TryParse(qtyInput, out int qty) || qty <= 0)
                    {
                        Console.WriteLine("Некорректное количество!");
                        Console.ReadKey();
                        return;
                    }

                    if (qty > flower.Stock)
                    {
                        Console.WriteLine($"Ошибка: на складе только {flower.Stock} шт.!");
                        Console.ReadKey();
                        return;
                    }

                    cart.Add(flower, qty);
                    Console.WriteLine("Добавлено в корзину!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке каталога: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void ShowCart(Cart cart)
        {
            Console.Clear();
            Console.WriteLine("=== КОРЗИНА ===");
            if (cart.IsEmpty)
            {
                Console.WriteLine("Корзина пуста.");
                Console.ReadKey();
                return;
            }

            foreach (var item in cart.Items)
                Console.WriteLine($"{item.FlowerName} x{item.Quantity} = {item.Total} руб.");
            Console.WriteLine($"\nИтого: {cart.GetTotal()} руб.");

            Console.Write("Удалить позицию по ID цветка (Enter — оставить как есть): ");
            string? idInput = Console.ReadLine();
            if (int.TryParse(idInput, out int flowerId))
            {
                cart.Remove(flowerId);
                Console.WriteLine("Позиция удалена.");
            }
            Console.ReadKey();
        }

        static void Checkout(Cart cart, Customer customer)
        {
            Console.Clear();
            Console.WriteLine("=== ОФОРМЛЕНИЕ ЗАКАЗА ===");
            if (cart.IsEmpty)
            {
                Console.WriteLine("Корзина пуста! Нечего оформлять.");
                Console.ReadKey();
                return;
            }

            try
            {
                int orderId = db.CreateOrder(customer.CustomerID, cart.GetTotal());
                foreach (var item in cart.Items)
                    db.AddOrderItem(orderId, item.FlowerID, item.Quantity, item.UnitPrice);

                Console.WriteLine($"Заказ #{orderId} успешно оформлен! Сумма: {cart.GetTotal()} руб.");
                cart.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при оформлении заказа: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void EmployeeMenu(Employee emp)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ СОТРУДНИКА: {emp} ({emp.Role}) ===");
                Console.WriteLine("1. Просмотр всех заказов");
                Console.WriteLine("2. Изменить статус заказа");
                Console.WriteLine("3. Добавить товар");
                Console.WriteLine("4. Изменить товар");
                Console.WriteLine("5. Каталог (поиск/сортировка)");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ShowAllOrders();
                        break;
                    case "2":
                        ChangeOrderStatus();
                        break;
                    case "3":
                        AddFlowerFlow();
                        break;
                    case "4":
                        UpdateFlowerFlow();
                        break;
                    case "5":
                        CatalogMenu(new Cart());
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowAllOrders()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ЗАКАЗЫ ===");
            try
            {
                var orders = db.GetOrders();
                if (orders.Count == 0)
                {
                    Console.WriteLine("Заказов нет.");
                }
                else
                {
                    foreach (var o in orders)
                        Console.WriteLine(o);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void ChangeOrderStatus()
        {
            Console.Clear();
            Console.WriteLine("=== ИЗМЕНИТЬ СТАТУС ЗАКАЗА ===");
            var orders = db.GetOrders();
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                Console.ReadKey();
                return;
            }
            foreach (var o in orders)
                Console.WriteLine(o);

            Console.Write("Введите ID заказа: ");
            if (!int.TryParse(Console.ReadLine(), out int orderId))
            {
                Console.WriteLine("Некорректный ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Новый статус (Новый / В обработке / Выполнен / Отменен): ");
            string status = Console.ReadLine() ?? "Новый";

            try
            {
                if (db.UpdateOrderStatus(orderId, status))
                    Console.WriteLine("Статус обновлён!");
                else
                    Console.WriteLine("Заказ не найден!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void AddFlowerFlow()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВИТЬ ТОВАР ===");
            try
            {
                Console.Write("Название: ");
                string name = Console.ReadLine() ?? "";
                Console.Write("Цена: ");
                if (!double.TryParse(Console.ReadLine(), out double price))
                {
                    Console.WriteLine("Некорректная цена!");
                    Console.ReadKey();
                    return;
                }
                Console.Write("Количество на складе: ");
                if (!int.TryParse(Console.ReadLine(), out int stock))
                {
                    Console.WriteLine("Некорректное количество!");
                    Console.ReadKey();
                    return;
                }
                Console.Write("ID категории (1-Розы, 2-Тюльпаны, 3-Букеты): ");
                int.TryParse(Console.ReadLine(), out int cat);
                Console.Write("ID поставщика (1 или 2): ");
                int.TryParse(Console.ReadLine(), out int sup);

                var flower = new Flower
                {
                    Name = name,
                    Price = price,
                    Stock = stock,
                    CategoryID = cat,
                    SupplierID = sup
                };

                db.AddFlower(flower);
                Console.WriteLine("Товар добавлен!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void UpdateFlowerFlow()
        {
            Console.Clear();
            Console.WriteLine("=== ИЗМЕНИТЬ ТОВАР ===");
            try
            {
                Console.Write("ID товара для изменения: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Некорректный ID!");
                    Console.ReadKey();
                    return;
                }

                var flower = db.GetFlowerById(id);
                if (flower == null)
                {
                    Console.WriteLine("Товар не найден!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Текущее: {flower}");
                Console.Write($"Новое название (Enter — оставить '{flower.Name}'): ");
                string? name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name)) flower.Name = name;

                Console.Write($"Новая цена (Enter — оставить {flower.Price}): ");
                string? priceInput = Console.ReadLine();
                if (double.TryParse(priceInput, out double price)) flower.Price = price;

                Console.Write($"Новый остаток (Enter — оставить {flower.Stock}): ");
                string? stockInput = Console.ReadLine();
                if (int.TryParse(stockInput, out int stock)) flower.Stock = stock;

                db.UpdateFlower(flower);
                Console.WriteLine("Товар обновлён!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }
    }
}