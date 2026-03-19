namespace SalesAnalysis.Data.Entities.cvs
{
    public class Products
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public ICollection<OrderDetails> OrderDetails { get; set; }
    }
}
