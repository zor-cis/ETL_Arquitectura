using SalesAnalysis.Data.Entities.dwh.facts;

namespace SalesAnalysis.Data.Entities.dwh.dim
{
    public class DimCustomer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public int CityID { get; set; }

        public DimLocation Location { get; set; }
        public ICollection<FactSales> Sales { get; set; }
    }
}
