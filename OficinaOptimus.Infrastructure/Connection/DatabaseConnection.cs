using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OficinaOptimus.Infrastructure.Interfaces;
using System.Data;

namespace OficinaOptimus.Infrastructure.Connection
{
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly string connectionString;

        public DatabaseConnection(IConfiguration configuration)
        {
            this.connectionString = configuration.GetConnectionString("OficinaOptimus")
                ?? throw new InvalidOperationException("CONNECTION STRING 'OficinaOptimus' NÃO ENCONTRADA NO appsettings.json");
        }

        public IDbConnection GetConnection() => new SqlConnection(connectionString);
    }
}
