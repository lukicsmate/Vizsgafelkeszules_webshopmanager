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
            using (StreamReader sr = new StreamReader("products.csv"))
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
            return categoriesListaa;
        }
        public static List<customer> CsvCustomers()
        {
            using (StreamReader sr = new StreamReader("orders.csv"))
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
                        customer customer = new customer(categoriesListaa.Count,customerName,city,email);
                        customersListaa.Add(customer);
                    }
                }

            }
            return customersListaa;
        }
        public static List<products> CsvProducts()
        {
            using (StreamReader sr = new StreamReader("products.csv"))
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
                    foreach ( var item in CsvCategories())
                    {
                        if (item.Name == categoryName)
                        {
                            category = item;
                        }
                    }
                    var unit = sorSplit[3];
                    var price = int.Parse(sorSplit[4]);
                    products products = new products(index,code, name, category, unit, price);
                    productsListaa.Add(products);
                    index++;
                }
            }
            return productsListaa;
        }
        public static List<Order> CsvOrders()
        {
            using (StreamReader sr = new StreamReader("orders.csv"))
            {
                sr.ReadLine();
                int index = 0;
                while (!sr.EndOfStream)
                {
                    var sor = sr.ReadLine();
                    var sorSplit = sor.Split(';');
                    var order_number = sorSplit[0];
                    DateTime OutOrderDate = DateTime.Now;
                    try
                    {
                        DateTime.TryParseExact(sorSplit[1], "yyyy-mm-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out OutOrderDate);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Hiba történt a dátum feldolgozása során: {ex.Message}");
                    }
                    int id = 0;
                    var customer_email = sorSplit[2];
                    var customer_name = sorSplit[3];
                    bool isCustomerFound = false;
                    var city = sorSplit[4];
                    foreach (var item in customersListaa)
                    {
                        if (item.Email == customer_email && item.Name == customer_name)
                        {
                            isCustomerFound = true;
                            id = item.Id;
                        }
                    }
                    if (isCustomerFound)
                    {
                        customer customer = new customer(id, customer_name, sorSplit[4], customer_email);
                        Order order = new Order(index, order_number, OutOrderDate,customer,city);
                        orderListaa.Add(order);
                        index++;
                    }


                }
            }
            return orderListaa;
        }
        public static List<orderItem> CsvOrderItems()
        {
            using (StreamReader sr = new StreamReader("orders.csv"))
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
                    int indexP = 0;
                    foreach (var item in productsListaa)
                    {
                        if (product_code == item.Code)
                        {
                            product = item;
                        }
                    }
                    if (product != null && order != null)
                    {
                        orderItem orderItem = new orderItem(order, product, quantity,unit_price);
                        orderItemsListaa.Add(orderItem);
                        index++;
                    }
                }
            }
            return orderItemsListaa;
        }
    }
}
