using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1;

namespace webshop.console
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================\n WEBSHOP MANAGER\n=========================================");
                Console.WriteLine("1. CSV-adatok importalasa\n2. Kimutatasok\n0. Kilepes");
                Console.Write("Valassz muveletet: ");
                string valasztas = Console.ReadLine();
                if (valasztas == "1") SQLupload();
                else if (valasztas == "2") KimutatasokMenu();
                else if (valasztas == "0") return;
                else Console.WriteLine("Ervenytelen valasztas.");
                Console.WriteLine("Nyomj ENTER-t a folytatashoz...");
                Console.ReadLine();
            }
        }
        public static void CreateDataBase()
        {
            try
            {
                using (var conn = new MySqlConnection())
                {
                    conn.ConnectionString = "server=localhost;user=root;port=3306;password=;CharSet=utf8mb4;";
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText = "CREATE DATABASE IF NOT EXISTS WebshopDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            try
            {
                using (var conn = new MySqlConnection())
                {
                    conn.ConnectionString = "server=localhost;user=root;database=WebshopDB;port=3306;password=;CharSet=utf8mb4;";
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        try
                        {
                            cmd.Connection = conn;
                            cmd.CommandText = @"
                                CREATE TABLE IF NOT EXISTS Categories (
                                    CategoryId INT AUTO_INCREMENT PRIMARY KEY,
                                    CategoryName VARCHAR(100) NOT NULL UNIQUE
                                );

                                CREATE TABLE IF NOT EXISTS Customers (
                                    CustomerId INT AUTO_INCREMENT PRIMARY KEY,
                                    Email VARCHAR(150) NOT NULL UNIQUE,
                                    CustomerName VARCHAR(150) NOT NULL,
                                    City VARCHAR(100) NOT NULL
                                );

                                CREATE TABLE IF NOT EXISTS Products (
                                    ProductId INT AUTO_INCREMENT PRIMARY KEY,
                                    ProductCode VARCHAR(20) NOT NULL UNIQUE,
                                    ProductName VARCHAR(150) NOT NULL,
                                    CategoryId INT NOT NULL,
                                    Unit VARCHAR(20) NOT NULL,
                                    ListPrice DECIMAL(12,2) NOT NULL CHECK (ListPrice >= 0),
                                    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
                                );

                                CREATE TABLE IF NOT EXISTS Orders (
                                    OrderId INT AUTO_INCREMENT PRIMARY KEY,
                                    OrderNumber VARCHAR(20) NOT NULL UNIQUE,
                                    OrderDate DATE NOT NULL,
                                    CustomerId INT NOT NULL,
                                    Status VARCHAR(20) NOT NULL
                                        CHECK (Status IN ('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')),
                                    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
                                );

                                CREATE TABLE IF NOT EXISTS OrderItems (
                                    OrderId INT NOT NULL,
                                    ProductId INT NOT NULL,
                                    Quantity INT NOT NULL CHECK (Quantity > 0),
                                    UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),
                                    PRIMARY KEY (OrderId, ProductId),
                                    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
                                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                                );

                                ALTER TABLE Categories CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                                ALTER TABLE Customers CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                                ALTER TABLE Products CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                                ALTER TABLE Orders CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                                ALTER TABLE OrderItems CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                                ";
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception)
                        {

                            throw;
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }


        }
        public static void SQLupload()
        {
            CreateDataBase();
            csvBeolvasas.categoriesListaa.Clear();
            csvBeolvasas.productsListaa.Clear();
            csvBeolvasas.customersListaa.Clear();
            csvBeolvasas.orderListaa.Clear();
            csvBeolvasas.orderItemsListaa.Clear();
            var categories = csvBeolvasas.CsvCategories();
            var products = csvBeolvasas.CsvProducts();
            var customers = csvBeolvasas.CsvCustomers();
            var orders = csvBeolvasas.CsvOrders();
            var orderItems = csvBeolvasas.CsvOrderItems();
            if (categories.Count == 0 || products.Count == 0 || customers.Count == 0 || orders.Count == 0 || orderItems.Count == 0)
            {
                Console.WriteLine("Hiba: a CSV-adatok betoltese nem sikerult.");
                return;
            }
            using (MySqlConnection conn = new MySqlConnection())
            {
                var connectionString = "server=localhost;user=root;database=WebshopDB;port=3306;password=;CharSet=utf8mb4;";
                conn.ConnectionString = connectionString;
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;
                    foreach (var item in categories)
                    {
                        cmd.CommandText = "INSERT IGNORE INTO categories(CategoryName) VALUES(@CatName)";
                        cmd.Parameters.AddWithValue("CatName", item.Name);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                    foreach (var item in customers)
                    {
                        cmd.CommandText = "INSERT IGNORE INTO customers(Email,CustomerName,City) VALUES(@Email,@CustName,@City)";
                        cmd.Parameters.AddWithValue("Email", item.Email);
                        cmd.Parameters.AddWithValue("CustName", item.Name);
                        cmd.Parameters.AddWithValue("City", item.City);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                    foreach (var item in products)
                    {
                        int categoryId = SqlSelectCatId(conn, cmd, item.Category.Name);
                        cmd.CommandText = "INSERT IGNORE INTO products(ProductCode,ProductName,CategoryId,Unit ,ListPrice) VALUES(@ProductCode,@ProdName,@CatId,@Unit ,@Price)";
                        cmd.Parameters.AddWithValue("ProductCode", item.Code);
                        cmd.Parameters.AddWithValue("ProdName", item.Name);
                        cmd.Parameters.AddWithValue("CatId", categoryId);
                        cmd.Parameters.AddWithValue("@Unit", item.Unit);
                        cmd.Parameters.AddWithValue("Price", item.Price);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                    foreach (var item in orders)
                    {
                        int customerId = SqlSelectCusId(conn, cmd, item.Customer.Email);
                        cmd.CommandText = "INSERT IGNORE INTO orders(OrderNumber, OrderDate,CustomerId,Status) VALUES(@OrderNumber, @OrderDate,@CustomerId,@status)";
                        cmd.Parameters.AddWithValue("OrderNumber", item.number);
                        cmd.Parameters.AddWithValue("CustomerId", customerId);
                        cmd.Parameters.AddWithValue("OrderDate", item.date);
                        cmd.Parameters.AddWithValue("status", item.Status);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                    foreach (var item in orderItems)
                    {
                        int productId = SqlSelectProdId(conn, cmd, item.Product.Code);
                        int orderId = SqlSelectOrderId(conn, cmd, item.Order.number);
                        cmd.CommandText = "INSERT IGNORE INTO orderitems(OrderId,ProductId,Quantity,UnitPrice) VALUES(@OrderId,@ProductId,@Quantity,@UnitPrice)";
                        cmd.Parameters.AddWithValue("ProductId", productId);
                        cmd.Parameters.AddWithValue("OrderId", orderId);
                        cmd.Parameters.AddWithValue("Quantity", item.Quantity);
                        cmd.Parameters.AddWithValue("UnitPrice", item.Unit_Price);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                }
            }
            Console.WriteLine("=========================================\n IMPORT EREDMENY\n=========================================");
            Console.WriteLine("Termekek szama: " + products.Count);
            Console.WriteLine("Kategoriak szama: " + categories.Count);
            Console.WriteLine("Vasarlok szama: " + customers.Count);
            Console.WriteLine("Rendelesek szama: " + orders.Count);
            Console.WriteLine("Rendelesi tetelek szama: " + orderItems.Count);
            Console.WriteLine("Adatbazisba mentes: SIKERES");
            Console.WriteLine("A feldolgozas befejezodott!");
        }
        private static void KimutatasokMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================\n KIMUTATASOK\n=========================================");
                Console.WriteLine("1. Legdragabb es legolcsobb termek\n2. Legnagyobb es legkisebb rendeles");
                Console.WriteLine("3. Vasarlok osszesitett vasarlasa\n4. Termekek rendezese es szurese");
                Console.WriteLine("5. Rendelesek keresese vasarlo alapjan\n6. Rendelesi statisztika\n0. Vissza");
                Console.Write("Valassz muveletet: ");
                string valasztas = Console.ReadLine();
                if (valasztas == "0") return;
                if (valasztas == "1") TermekArak();
                else if (valasztas == "2") RendelesekErteke();
                else if (valasztas == "3") VasarloiOsszesites();
                else if (valasztas == "4") TermekSzures();
                else if (valasztas == "5") VasarloRendelesei();
                else if (valasztas == "6") WebshopStatisztika();
                else Console.WriteLine("Ervenytelen valasztas.");
                Console.WriteLine("\nNyomj ENTER-t a folytatashoz...");
                Console.ReadLine();
            }
        }
        private static MySqlConnection Kapcsolat()
        {
            var conn = new MySqlConnection("server=localhost;user=root;database=WebshopDB;port=3306;password=;CharSet=utf8mb4;");
            conn.Open();
            return conn;
        }
        private static void TermekArak()
        {
            Console.WriteLine("TERMEKEK ARSTATISZTIKAJA");
            using (var conn = Kapcsolat())
            {
                foreach (string irany in new[] { "DESC", "ASC" })
                {
                    string cim = irany == "DESC" ? "LEGDRAGABB TERMEK" : "LEGOLCSOBB TERMEK";
                    string sql = "SELECT p.ProductName, c.CategoryName, p.ListPrice FROM Products p JOIN Categories c ON p.CategoryId=c.CategoryId ORDER BY p.ListPrice " + irany + " LIMIT 1";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n" + cim);
                        if (reader.Read())
                            Console.WriteLine("Termek neve: {0}\nKategoriaja: {1}\nAr: {2:N0} Ft", reader["ProductName"], reader["CategoryName"], reader["ListPrice"]);
                    }
                }
                using (var cmd = new MySqlCommand("SELECT AVG(ListPrice) FROM Products", conn))
                    Console.WriteLine("\nAtlagos termekar: {0:N0} Ft", cmd.ExecuteScalar());
            }
        }
        private static void RendelesekErteke()
        {
            using (var conn = Kapcsolat())
            {
                foreach (string irany in new[] { "DESC", "ASC" })
                {
                    string cim = irany == "DESC" ? "LEGNAGYOBB RENDELES" : "LEGKISEBB RENDELES";
                    string sql = "SELECT o.OrderNumber,c.CustomerName,o.OrderDate,COALESCE(SUM(i.Quantity*i.UnitPrice),0) AS Total FROM Orders o JOIN Customers c ON o.CustomerId=c.CustomerId LEFT JOIN OrderItems i ON o.OrderId=i.OrderId GROUP BY o.OrderId,o.OrderNumber,c.CustomerName,o.OrderDate ORDER BY Total " + irany + " LIMIT 1";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n" + cim);
                        if (reader.Read())
                            Console.WriteLine("Rendelesazonosito: {0}\nVasarlo: {1}\nDatum: {2:yyyy.MM.dd.}\nVegosszeg: {3:N0} Ft", reader["OrderNumber"], reader["CustomerName"], reader["OrderDate"], reader["Total"]);
                    }
                }
                string averageSql = "SELECT AVG(Total) FROM (SELECT COALESCE(SUM(i.Quantity*i.UnitPrice),0) AS Total FROM Orders o LEFT JOIN OrderItems i ON o.OrderId=i.OrderId GROUP BY o.OrderId) AS Rendelesek";
                using (var cmd = new MySqlCommand(averageSql, conn))
                    Console.WriteLine("\nAtlagos rendelesi ertek: {0:N0} Ft", cmd.ExecuteScalar());
            }
        }
        private static void VasarloiOsszesites()
        {
            string sql = "SELECT c.CustomerName,c.Email,c.City,COUNT(DISTINCT o.OrderId) AS OrderCount,COALESCE(SUM(i.Quantity*i.UnitPrice),0) AS Total FROM Customers c LEFT JOIN Orders o ON c.CustomerId=o.CustomerId LEFT JOIN OrderItems i ON o.OrderId=i.OrderId GROUP BY c.CustomerId,c.CustomerName,c.Email,c.City ORDER BY Total DESC";
            using (var conn = Kapcsolat())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("VASARLO | E-MAIL | TELEPULES | RENDELESEK | OSSZESEN");
                while (reader.Read())
                    Console.WriteLine("{0} | {1} | {2} | {3} | {4:N0} Ft", reader["CustomerName"], reader["Email"], reader["City"], reader["OrderCount"], reader["Total"]);
            }
        }
        private static void TermekSzures()
        {
            decimal minimum, maximum;
            Console.Write("Minimum ar (Ft): ");
            if (!Decimal.TryParse(Console.ReadLine(), out minimum) || minimum < 0) { Console.WriteLine("Hibas ar."); return; }
            Console.Write("Maximum ar (Ft): ");
            if (!Decimal.TryParse(Console.ReadLine(), out maximum) || maximum < minimum) { Console.WriteLine("Hibas arintervallum."); return; }
            Console.Write("Rendezes (1 - novekvo, 2 - csokkeno): ");
            string rendezes = Console.ReadLine();
            if (rendezes != "1" && rendezes != "2") { Console.WriteLine("Ervenytelen rendezes."); return; }
            string irany = rendezes == "2" ? "DESC" : "ASC";
            string sql = "SELECT p.ProductCode,p.ProductName,c.CategoryName,p.ListPrice FROM Products p JOIN Categories c ON p.CategoryId=c.CategoryId WHERE p.ListPrice BETWEEN @min AND @max ORDER BY p.ListPrice " + irany;
            using (var conn = Kapcsolat())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@min", minimum);
                cmd.Parameters.AddWithValue("@max", maximum);
                using (var reader = cmd.ExecuteReader())
                {
                    int count = 0;
                    while (reader.Read())
                    {
                        Console.WriteLine("{0} | {1} | {2} | {3:N0} Ft", reader["ProductCode"], reader["ProductName"], reader["CategoryName"], reader["ListPrice"]);
                        count++;
                    }
                    Console.WriteLine("Talalatok szama: " + count);
                }
            }
        }
        private static void VasarloRendelesei()
        {
            Console.Write("Add meg a vasarlo e-mail-cimet: ");
            string email = Console.ReadLine();
            string sql = "SELECT c.CustomerName,c.City,o.OrderNumber,o.OrderDate,o.Status,COUNT(DISTINCT i.ProductId) AS Products,COALESCE(SUM(i.Quantity*i.UnitPrice),0) AS Total FROM Customers c LEFT JOIN Orders o ON c.CustomerId=o.CustomerId LEFT JOIN OrderItems i ON o.OrderId=i.OrderId WHERE c.Email=@email GROUP BY c.CustomerId,c.CustomerName,c.City,o.OrderId,o.OrderNumber,o.OrderDate,o.Status ORDER BY o.OrderDate,o.OrderNumber";
            using (var conn = Kapcsolat())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) { Console.WriteLine("Nem talalhato ilyen vasarlo."); return; }
                    Console.WriteLine("Vasarlo: {0}\nTelepules: {1}", reader["CustomerName"], reader["City"]);
                    int count = 0;
                    decimal total = 0;
                    do
                    {
                        if (reader["OrderNumber"] == DBNull.Value) continue;
                        decimal orderTotal = Convert.ToDecimal(reader["Total"]);
                        Console.WriteLine("{0} | {1:yyyy.MM.dd.} | {2} | {3} | {4:N0} Ft", reader["OrderNumber"], reader["OrderDate"], reader["Status"], reader["Products"], orderTotal);
                        count++;
                        total += orderTotal;
                    } while (reader.Read());
                    Console.WriteLine("Rendelesek szama: {0}\nOsszes vasarlas: {1:N0} Ft", count, total);
                }
            }
        }
        private static void WebshopStatisztika()
        {
            using (var conn = Kapcsolat())
            {
                string sql = "SELECT (SELECT COUNT(*) FROM Orders) AS Orders,COUNT(*) AS Items,COALESCE(SUM(Quantity*UnitPrice),0) AS Revenue FROM OrderItems";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    Console.WriteLine("Osszes rendeles: {0}\nOsszes rendelesi tetel: {1}\nOsszes bevetel: {2:N0} Ft", reader["Orders"], reader["Items"], reader["Revenue"]);
                }
                string avgSql = "SELECT AVG(Total) FROM (SELECT COALESCE(SUM(i.Quantity*i.UnitPrice),0) AS Total FROM Orders o LEFT JOIN OrderItems i ON o.OrderId=i.OrderId GROUP BY o.OrderId) AS R";
                using (var cmd = new MySqlCommand(avgSql, conn)) Console.WriteLine("Atlagos rendelesi ertek: {0:N0} Ft", cmd.ExecuteScalar());
                string popularSql = "SELECT p.ProductName,SUM(i.Quantity) AS Sold FROM OrderItems i JOIN Products p ON p.ProductId=i.ProductId GROUP BY p.ProductId,p.ProductName ORDER BY Sold DESC LIMIT 1";
                using (var cmd = new MySqlCommand(popularSql, conn))
                using (var reader = cmd.ExecuteReader())
                    if (reader.Read()) Console.WriteLine("Legnepszerubb termek: {0} ({1} db)", reader["ProductName"], reader["Sold"]);
                string activeSql = "SELECT c.CustomerName,COUNT(*) AS Orders FROM Orders o JOIN Customers c ON c.CustomerId=o.CustomerId GROUP BY c.CustomerId,c.CustomerName ORDER BY Orders DESC LIMIT 1";
                using (var cmd = new MySqlCommand(activeSql, conn))
                using (var reader = cmd.ExecuteReader())
                    if (reader.Read()) Console.WriteLine("Legaktivabb vasarlo: {0} ({1} rendeles)", reader["CustomerName"], reader["Orders"]);
            }
        }
        public static int SqlSelectCatId(MySqlConnection conn,MySqlCommand cmd,string CategoryName)
        {
            cmd.Connection = conn;
            cmd.CommandText = "SELECT CategoryId FROM categories WHERE CategoryName = @CatName";
            cmd.Parameters.AddWithValue("CatName", CategoryName);
            var reader = cmd.ExecuteScalar();
            int ID = Convert.ToInt32(reader);
            cmd.Parameters.Clear();
            return ID;
        }
        public static int SqlSelectCusId(MySqlConnection conn, MySqlCommand cmd,string CustomerEmail)
        {
            cmd.Connection = conn;
            cmd.CommandText = "SELECT CustomerId FROM customers WHERE Email = @Email";
            cmd.Parameters.AddWithValue("Email", CustomerEmail);
            var reader = cmd.ExecuteScalar();
            int ID = Convert.ToInt32(reader);
            cmd.Parameters.Clear();
            return ID;
        }
        public static int SqlSelectProdId(MySqlConnection conn, MySqlCommand cmd,string ProdCode)
        {
            cmd.Connection = conn;
            cmd.CommandText = "SELECT ProductId FROM products WHERE ProductCode = @ProdCode";
            cmd.Parameters.AddWithValue("ProdCode", ProdCode);
            var reader = cmd.ExecuteScalar();
            int ID = Convert.ToInt32(reader);
            cmd.Parameters.Clear();
            return ID;
        }
        public static int SqlSelectOrderId(MySqlConnection conn, MySqlCommand cmd,string OrderNumber)
        {
            cmd.Connection = conn;
            cmd.CommandText = "SELECT OrderId FROM orders WHERE OrderNumber = @OrderNumber";
            cmd.Parameters.AddWithValue("OrderNumber", OrderNumber);
            var reader = cmd.ExecuteScalar();
            int ID = Convert.ToInt32(reader);
            cmd.Parameters.Clear();
            return ID;
        }
    }
}
