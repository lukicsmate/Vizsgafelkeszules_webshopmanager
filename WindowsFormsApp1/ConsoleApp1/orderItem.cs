using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.webshop.DTO;

namespace WindowsFormsApp1.webshop.DTO
{
    public class orderItem
    {
        public Order Order { get; set; }
        public products Product { get; set; }
        public int Quantity { get; set; }
        public int Unit_Price { get; set; }
        public orderItem(Order order, products product, int Quantity, int Unit_Price)
        {
            this.Order = order;
            this.Product = product;
            this.Quantity = Quantity;
            this.Unit_Price = Unit_Price;
        }
    }
}
