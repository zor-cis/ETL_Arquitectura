using SalesAnalysis.Data.Entities.dwh.dim;

namespace SalesAnalysis.Data.Entities.dwh.facts
{
    public class FactSales
    {

        public int ProductID { get; set; }
        public int CustomerID { get; set; }
        public int CityID { get; set; }
        public int DateID { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string StatusName { get; set; } //alter 

        public DimProduct Product { get; set; }
        public DimCustomer Customer { get; set; }
        public DimLocation Location { get; set; }
        public DimDate Date { get; set; }
    }
}
