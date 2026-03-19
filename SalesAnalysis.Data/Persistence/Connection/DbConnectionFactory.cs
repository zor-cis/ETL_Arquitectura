using Microsoft.Data.SqlClient;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Connection
{
    public class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public IDbConnection createConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
