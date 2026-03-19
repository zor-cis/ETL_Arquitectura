namespace SalesAnalysis.Data.Entities.cvs
{
    public class OrderDetails
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public Orders Order { get; set; }
        public Products Product {get; set;}
    }
}
