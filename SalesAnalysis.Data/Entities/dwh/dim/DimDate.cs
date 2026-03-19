using SalesAnalysis.Data.Entities.dwh.facts;

namespace SalesAnalysis.Data.Entities.dwh.dim
{
    public class DimDate
    {
        public int DateID { get; set; }
        public DateTime FullDate { get; set; }
        public int Day { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; }
        public int Quarter { get; set; }
        public int Year { get; set; }

        public ICollection<FactSales> Sales { get; set; }
    }
}
