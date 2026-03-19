using Microsoft.Data.SqlClient;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Entities.dwh.dim;
using SalesAnalysis.Data.Persistence.Connection;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class LoadCustomerRepository
    {
        public readonly DbConnectionFactory ConnectionFactory;

        public LoadCustomerRepository(DbConnectionFactory ConnectionFactory)
        {
            this.ConnectionFactory = ConnectionFactory;
        }

        public void loadCustomer(IEnumerable<Customers> dataCustomers, List<DimLocation> locations)
        {
            try {
                var dimCustomers = dataCustomers.Select(c =>
                {
                    var loc = locations.First(l =>
                        l.CityName == c.City &&
                        l.CountryName == c.Country);

                    return new DimCustomer
                    {
                        CustomerID = c.CustomerId,
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Email = c.Email,
                        Phone = c.Phone,
                        CityID = loc.CityID
                    };
                }).ToList();

                DataTable dt = new DataTable();
                dt.Columns.Add("CustomerID", typeof(int));
                dt.Columns.Add("FirstName", typeof(string));
                dt.Columns.Add("LastName", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("Phone", typeof(string));
                dt.Columns.Add("CityID", typeof(int));

                foreach (var c in dimCustomers)
                    dt.Rows.Add(c.CustomerID, c.FirstName, c.LastName, c.Email, c.Phone, c.CityID);

                using (var conn = (SqlConnection)ConnectionFactory.createConnection())
                {
                    conn.Open();

                    using (var bulk = new SqlBulkCopy(conn))
                    {
                        bulk.BatchSize = 1000;
                        bulk.BulkCopyTimeout = 0;

                        bulk.DestinationTableName = "DimCustomer";

                        bulk.ColumnMappings.Add("CustomerID", "CustomerID");
                        bulk.ColumnMappings.Add("FirstName", "FirstName");
                        bulk.ColumnMappings.Add("LastName", "LastName");
                        bulk.ColumnMappings.Add("Email", "Email");
                        bulk.ColumnMappings.Add("Phone", "Phone");
                        bulk.ColumnMappings.Add("CityID", "CityID");

                        bulk.WriteToServer(dt);
                    }
                }
            }catch(Exception ex) 
            {
                Console.WriteLine(ex);
            }
            }
    }
}
