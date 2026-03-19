using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesAnalysis.Data.Persistence.Connection;

namespace SalesAnalysis.Data
{
    public static class ServiceRegistration
    {
        public static void addDataLayer(this IServiceCollection service, IConfiguration confi) 
        {
            var connectionString = confi.GetConnectionString("connection");
            service.AddSingleton(new DbConnectionFactory(connectionString));
        }
    }
}
