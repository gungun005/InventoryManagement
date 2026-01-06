using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
//using System.Data.SqlClient;

namespace InventoryManagementInfrastructure.Data
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            // Read connection string from appsettings.json
            _connectionString = "Server=localhost;Database=InventoryDB;Trusted_Connection=True;TrustServerCertificate=True";
        }

        public IDbConnection CreateConnection()
        {
            // Use the stored connection string
            return new SqlConnection(_connectionString);
        }
    }
}
