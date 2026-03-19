namespace SalesAnalysis.Data.Entities.cvs
{
    public class Orders
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }

        public Customers Customer { get; set; }
        public ICollection<OrderDetails> OrderDetails { get; set; }
    }
}
