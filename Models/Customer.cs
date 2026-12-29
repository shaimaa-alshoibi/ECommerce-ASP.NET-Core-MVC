using System;
using System.Collections.Generic;
using System.Text;

namespace MVC_Project.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }

        public Cart Cart { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Address> Addresses { get; set; } = new List<Address>();

    }
}
