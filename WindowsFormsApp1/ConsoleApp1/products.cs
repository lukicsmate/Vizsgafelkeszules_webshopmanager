using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.webshop.DTO
{
    public class products
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public Category Category{ get; set; }
        public string Unit { get; set; }
        public int Price { get; set; }
        public products(int id, string code, string name, Category category, string unit, int price)
        {
            this.Id = id;
            this.Code = code;
            this.Name = name;
            this.Category = category;
            this.Unit = unit;
            this.Price = price;
        }
    }
}
