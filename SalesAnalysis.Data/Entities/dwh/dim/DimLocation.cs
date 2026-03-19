using SalesAnalysis.Data.Entities.dwh.facts;

namespace SalesAnalysis.Data.Entities.dwh.dim
{
    public class DimLocation
    {
        public int CityID { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }

        public ICollection<DimCustomer> Customers { get; set; }
        public ICollection<FactSales> Sales { get; set; }
    }
}
