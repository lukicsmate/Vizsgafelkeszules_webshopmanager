using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.webshop.DTO;


namespace WindowsFormsApp1
{
    public class csvBeolvasas
    {
        public static List<products> productsListaa = new List<products>();
        public static List<Order> orderListaa = new List<Order>();
        public static List<Category> categoriesListaa = new List<Category>();
        public static List<customer> customersListaa = new List<customer>();
        public static List<orderItem> orderItemsListaa = new List<orderItem>();
        public static List<Category> CsvCategories()
        {
            try
            {
                using (StreamReader sr = new StreamReader("products.csv", Encoding.UTF8))
                {
                    sr.ReadLine();
                    while (!sr.EndOfStream)
                    {
                        var sor = sr.ReadLine();
                        var sorSplit = sor.Split(';');
                        var categoryName = sorSplit[2];
                        bool isCategoryIn = false;
                        if (categoriesListaa.Count > 0)
                        {
                            foreach (var item in categoriesListaa)
                            {
                                if (item.Name == categoryName)
                                {
                                    isCategoryIn = true;
                                }
                            }
                        }
                        if (!isCategoryIn)
                        {
                            Category category = new Category(categoriesListaa.Count, categoryName);
                            categoriesListaa.Add(category);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a CsvCategories fájl olvasásakor: " + ex.Message);
            }
            return categoriesListaa;
        }

        public static List<customer> CsvCustomers()
        {
            try
            {
                using (StreamReader sr = new StreamReader("orders.csv", Encoding.UTF8))
                {
                    sr.ReadLine();
                    while (!sr.EndOfStream)
                    {
                        var sor = sr.ReadLine();
                        var sorSplit = sor.Split(';');
                        var email = sorSplit[2];
                        var customerName = sorSplit[3];
                        var city = sorSplit[4];
                        bool isCustomerIn = false;
                        if (customersListaa.Count > 0)
                        {
                            foreach (var item in customersListaa)
                            {
                                if (item.Email == email)
                                {
                                    isCustomerIn = true;
                                }
                            }
                        }
                        if (!isCustomerIn)
                        {
                            customer customer = new customer(categoriesListaa.Count, customerName, city, email);
                            customersListaa.Add(customer);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a CsvCustomers fájl olvasásakor: " + ex.Message);
            }
            return customersListaa;
        }

        public static List<products> CsvProducts()
        {
            try
            {
                using (StreamReader sr = new StreamReader("products.csv", Encoding.UTF8))
                {
                    sr.ReadLine();
                    int index = 0;
                    while (!sr.EndOfStream)
                    {
                        var sor = sr.ReadLine();
                        var sorSplit = sor.Split(';');
                        var code = sorSplit[0];
                        var name = sorSplit[1];
                        var categoryName = sorSplit[2];
                        Category category = null;
                        foreach (var item in CsvCategories())
                        {
                            if (item.Name == categoryName)
                            {
                                category = item;
                            }
                        }
                        var unit = sorSplit[3];
                        var price = int.Parse(sorSplit[4]);
                        products products = new products(index, code, name, category, unit, price);
                        productsListaa.Add(products);
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a CsvProducts fájl olvasásakor: " + ex.Message);
            }
            return productsListaa;
        }

        public static List<Order> CsvOrders()
        {
            try
            {
                using (StreamReader sr = new StreamReader("orders.csv", Encoding.UTF8))
                {
                    sr.ReadLine();
                    int index = 0;
                    while (!sr.EndOfStream)
                    {
                        var sor = sr.ReadLine();
                        var sorSplit = sor.Split(';');
                        var order_number = sorSplit[0];
                        DateTime OutOrderDate = DateTime.Now;
                        DateTime.TryParseExact(sorSplit[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out OutOrderDate);
                        int id = 0;
                        var customer_email = sorSplit[2];
                        var customer_name = sorSplit[3];
                        bool isCustomerFound = false;
                        bool isOrderFound = false;
                        var city = sorSplit[4];
                        var status = "New";
                        foreach (var item in customersListaa)
                        {
                            if (item.Email == customer_email && item.Name == customer_name)
                            {
                                isCustomerFound = true;
                                id = item.Id;
                            }
                        }
                        foreach (var item in orderListaa)
                        {
                            if (item.number == order_number) isOrderFound = true;
                        }
                        if (isCustomerFound && !isOrderFound)
                        {
                            customer customer = new customer(id, customer_name, sorSplit[4], customer_email);
                            Order order = new Order(index, order_number, OutOrderDate, customer, city,status);
                            orderListaa.Add(order);
                            index++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a CsvOrders fájl olvasásakor: " + ex.Message);
            }
            return orderListaa;
        }

        public static List<orderItem> CsvOrderItems()
        {
            try
            {
                using (StreamReader sr = new StreamReader("orders.csv", Encoding.UTF8))
                {
                    sr.ReadLine();
                    int index = 0;
                    while (!sr.EndOfStream)
                    {
                        var sor = sr.ReadLine();
                        var sorSplit = sor.Split(';');
                        var order_number = sorSplit[0];
                        var product_code = sorSplit[5];
                        var quantity = int.Parse(sorSplit[6]);
                        var unit_price = int.Parse(sorSplit[7]);

                        Order order = null;
                        foreach (var item in orderListaa)
                        {
                            if (item.number == order_number)
                            {
                                order = item;
                            }
                        }
                        products product = null;
                        foreach (var item in productsListaa)
                        {
                            if (product_code == item.Code)
                            {
                                product = item;
                            }
                        }
                        if (product != null && order != null)
                        {
                            orderItem orderItem = new orderItem(order, product, quantity, unit_price);
                            orderItemsListaa.Add(orderItem);
                            index++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a CsvOrderItems fájl olvasásakor: " + ex.Message);
            }
            return orderItemsListaa;
        }

    }
}
