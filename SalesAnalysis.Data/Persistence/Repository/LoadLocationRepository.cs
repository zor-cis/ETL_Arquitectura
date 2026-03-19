using Microsoft.Data.SqlClient;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Entities.dwh.dim;
using SalesAnalysis.Data.Persistence.Connection;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class LoadLocationRepository
    {
        public readonly DbConnectionFactory ConnectionFactory;

        public LoadLocationRepository(DbConnectionFactory ConnectionFactory) 
        { 
            this.ConnectionFactory = ConnectionFactory;
        }

        public List<DimLocation>loadLocation(IEnumerable<Customers> dataCustomers) 
        {
            var data = dataCustomers.Select(c => new {CityName = c.City, CountryName = c.Country}).Distinct().ToList();
            var dimLocation = data.Select((u, index) => new DimLocation { CityID = index + 1, CityName = u.CityName, CountryName = u.CountryName }).ToList();

            DataTable dtLocation = new DataTable();
            dtLocation.Columns.Add("CityID", typeof(int));
            dtLocation.Columns.Add("CityName", typeof(string));
            dtLocation.Columns.Add("CountryName", typeof(string));

            foreach(var location in dimLocation) 
            {
                dtLocation.Rows.Add(location.CityID, location.CityName, location.CountryName);
            }

            using (var conn = (SqlConnection)ConnectionFactory.createConnection()) 
            {
                conn.Open();

                using (SqlBulkCopy bulk = new SqlBulkCopy(conn)) 
                {
                    bulk.DestinationTableName = "DimLocation";
                    bulk.ColumnMappings.Add("CityID", "CityID");
                    bulk.ColumnMappings.Add("CityName", "CityName");
                    bulk.ColumnMappings.Add("CountryName", "CountryName");

                    bulk.WriteToServer(dtLocation);
                }
                
            }

            return dimLocation;

        }
    }
}
