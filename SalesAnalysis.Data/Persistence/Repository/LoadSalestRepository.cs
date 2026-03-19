using Microsoft.Data.SqlClient;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Entities.dwh.dim;
using SalesAnalysis.Data.Entities.dwh.facts;
using SalesAnalysis.Data.Persistence.Connection;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class LoadSalestRepository
    {
        public readonly DbConnectionFactory ConnectionFactory;

        public LoadSalestRepository(DbConnectionFactory ConnectionFactory) 
        { 
            this.ConnectionFactory = ConnectionFactory;
        }

        public void loadFactSales(IEnumerable<Orders> orders, IEnumerable<OrderDetails> orderDetails, IEnumerable<Customers> customers, List<DimLocation> locations, List<DimDate> dates)
        {
            var factSales = orderDetails.Select(od =>
            {
                var order = orders.First(o => o.OrderId == od.OrderId);
                var customer = customers.First(c => c.CustomerId == order.CustomerId);

                var location = locations.First(l =>
                    l.CityName == customer.City &&
                    l.CountryName == customer.Country);

                var date = dates.First(d =>
                    d.FullDate.Date == order.OrderDate.Date);

                return new FactSales
                {
                    ProductID = od.ProductId,
                    CustomerID = customer.CustomerId,
                    CityID = location.CityID,
                    DateID = date.DateID,
                    Quantity = od.Quantity,
                    TotalAmount = od.TotalPrice,
                    StatusName = order.Status
                };
            }).ToList();

            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("CustomerID", typeof(int));
            dt.Columns.Add("CityID", typeof(int));
            dt.Columns.Add("DateID", typeof(int));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("TotalAmount", typeof(decimal));
            dt.Columns.Add("StatusName", typeof(string));

            foreach (var f in factSales)
            {
                dt.Rows.Add(
                    f.ProductID,
                    f.CustomerID,
                    f.CityID,
                    f.DateID,
                    f.Quantity,
                    f.TotalAmount,
                    f.StatusName
                );
            }

            using (var conn = (SqlConnection)ConnectionFactory.createConnection())
            {
                conn.Open();

                using (var bulk = new SqlBulkCopy(conn))
                {
                    bulk.DestinationTableName = "FactSales";

                    bulk.ColumnMappings.Add("ProductID", "ProductID");
                    bulk.ColumnMappings.Add("CustomerID", "CustomerID");
                    bulk.ColumnMappings.Add("CityID", "CityID");
                    bulk.ColumnMappings.Add("DateID", "DateID");
                    bulk.ColumnMappings.Add("Quantity", "Quantity");
                    bulk.ColumnMappings.Add("TotalAmount", "TotalAmount");
                    bulk.ColumnMappings.Add("StatusName", "StatusName");

                    bulk.WriteToServer(dt);
                }
            }
        }
    }
}
