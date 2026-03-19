using Microsoft.Data.SqlClient;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Entities.dwh.dim;
using SalesAnalysis.Data.Persistence.Connection;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class LoadProductRepository
    {
        public readonly DbConnectionFactory ConnectionFactory;

        public LoadProductRepository(DbConnectionFactory ConnectionFactory) 
        { 
            this.ConnectionFactory = ConnectionFactory;
        }

        public void loadProduct(IEnumerable<Products> dataProducts)
        {
            var dimProducts = dataProducts.Select(p => new DimProduct
            {
                ProductID = p.ProductId,
                ProductName = p.ProductName,
                CategoryName = p.Category,
                Price = p.Price
            }).ToList();

            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("ProductName", typeof(string));
            dt.Columns.Add("CategoryName", typeof(string));
            dt.Columns.Add("Price", typeof(decimal));

            foreach (var p in dimProducts)
            {
                dt.Rows.Add(
                    p.ProductID,
                    p.ProductName,
                    p.CategoryName,
                    p.Price
                );
            }

            using (var conn = (SqlConnection)ConnectionFactory.createConnection())
            {
                conn.Open();

                using (var bulk = new SqlBulkCopy(conn))
                {
                    bulk.DestinationTableName = "DimProduct";

                    bulk.ColumnMappings.Add("ProductID", "ProductID");
                    bulk.ColumnMappings.Add("ProductName", "ProductName");
                    bulk.ColumnMappings.Add("CategoryName", "CategoryName");
                    bulk.ColumnMappings.Add("Price", "Price");

                    bulk.WriteToServer(dt);
                }
            }
        }
    }
}
