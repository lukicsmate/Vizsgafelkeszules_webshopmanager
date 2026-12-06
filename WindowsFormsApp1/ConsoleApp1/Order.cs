using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.webshop.DTO
{
    public class Order
    {
        public int id { get; set; }
        public string number { get; set; }
        public DateTime date { get; set; }
        public customer Customer { get; set; }
        public string city { get; set; }
        public string Status { get; set; }
        public Order(int id, string number, DateTime date, customer customer, string city, string status)
        {
            this.id = id;
            this.number = number;
            this.date = date;
            this.Customer = customer;
            this.city = city;
            this.Status = status;
        }
    }
}
