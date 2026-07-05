using System.Collections.Generic;

namespace ETL.Data.Models
{
    public class City
    {
        public int CityID { get; set; }
        public int CountryID { get; set; }
        public string CityName { get; set; }
        public Country Country { get; set; }
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
