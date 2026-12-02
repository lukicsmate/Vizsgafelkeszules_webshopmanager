using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.webshop.DTO
{
    public class customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Email { get; set; }

        public customer(int id, string name, string city, string email)
        {
            this.Id = id;
            this.Name = name;
            this.City = city;
            this.Email = email;
            
        }
    }
}
