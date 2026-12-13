using System.Data;

namespace OficinaOptimus.Infrastructure.Interfaces
{
    public interface IDatabaseConnection
    {
        IDbConnection GetConnection();
    }
}
