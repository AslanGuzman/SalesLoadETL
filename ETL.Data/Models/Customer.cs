using System.Collections.Generic;

namespace ETL.Data.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public int CityID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public City City { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
