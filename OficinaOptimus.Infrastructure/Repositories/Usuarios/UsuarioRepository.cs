using Dapper;
using OficinaOptimus.Domain.Entities.Usuarios;
using OficinaOptimus.Domain.Interfaces.Repositories.Usuarios;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories._base;
using System.Text;

namespace OficinaOptimus.Infrastructure.Repositories.Usuarios
{
    public class UsuarioRepository : BaseRepository<UsuarioEntity>, IUsuarioRepository
    {
        public UsuarioRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

        public async Task<UsuarioEntity?> GetByLogin(string login)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT id");
            sb.AppendLine("           ,nome");
            sb.AppendLine("           ,login");
            sb.AppendLine("           ,senha_hash");
            sb.AppendLine("           ,ativo");
            sb.AppendLine("FROM Usuarios");
            sb.AppendLine("WHERE login = @Login");

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<UsuarioEntity>(sb.ToString(), new { Login = login });
        }
    }
}