using Microsoft.Data.SqlClient;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Entities.dwh.dim;
using SalesAnalysis.Data.Persistence.Connection;
using System.Data;

namespace SalesAnalysis.Data.Persistence.Repository
{
    public class LoadDateRepository
    {
        public readonly DbConnectionFactory ConnectionFactory;

        public LoadDateRepository(DbConnectionFactory ConnectionFactory) 
        { 
            this.ConnectionFactory = ConnectionFactory;
        }

        public List<DimDate> loadDate(IEnumerable<Orders> dataOrders) 
        {
            var data = dataOrders.Select(f => f.OrderDate.Date).OrderBy(o => o).ToList();
            var dimDate = data.Select((date, index) => new DimDate
            {
                DateID = index + 1,
                FullDate = date,
                Day = date.Day,
                Month = date.Month,
                MonthName = date.ToString("MMMM"),
                Quarter = (date.Month - 1) / 3 + 1,
                Year = date.Year,
            }).ToList();

            DataTable dtDate = new DataTable();
            dtDate.Columns.Add("DateID", typeof(int));
            dtDate.Columns.Add("FullDate", typeof(DateTime));
            dtDate.Columns.Add("Day", typeof(int));
            dtDate.Columns.Add("Month", typeof(int));
            dtDate.Columns.Add("MonthName", typeof(string));
            dtDate.Columns.Add("Quarter", typeof(int));
            dtDate.Columns.Add("Year", typeof(int));

            foreach(var d in dimDate) 
            { 
                dtDate.Rows.Add(d.DateID, d.FullDate, d.Day, d.Month, d.MonthName, d.Quarter,d.Year);
            }

            using(var conn = (SqlConnection)ConnectionFactory.createConnection()) 
            { 
                conn.Open();
                using (SqlBulkCopy bulk = new SqlBulkCopy(conn)) 
                {
                    bulk.DestinationTableName = "DimDate";

                    bulk.ColumnMappings.Add("DateID", "DateID");
                    bulk.ColumnMappings.Add("FullDate", "FullDate");
                    bulk.ColumnMappings.Add("Day", "Day");
                    bulk.ColumnMappings.Add("Month", "Month");
                    bulk.ColumnMappings.Add("MonthName", "MonthName");
                    bulk.ColumnMappings.Add("Quarter", "Quarter");
                    bulk.ColumnMappings.Add("Year", "Year");

                    bulk.WriteToServer(dtDate);
                }
            }

            return dimDate;
        }
    }
}
