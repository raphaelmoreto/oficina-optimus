using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OficinaOptimus.Infrastructure.Interfaces;
using System.Data;

namespace OficinaOptimus.Infrastructure.Connection
{
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly IConfiguration configuration;

        private readonly string connectionString;

        public DatabaseConnection(string connectionString) => this.connectionString = connectionString;

        public IDbConnection GetConnection() => new SqlConnection(connectionString);
    }
}
