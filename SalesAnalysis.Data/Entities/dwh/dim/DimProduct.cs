using SalesAnalysis.Data.Entities.dwh.facts;

namespace SalesAnalysis.Data.Entities.dwh.dim
{
    public class DimProduct
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }

        public ICollection<FactSales> Sales { get; set;}
    }
}
