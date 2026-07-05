using System.Collections.Generic;

namespace ETL.Data.Models
{
    public class Country
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
