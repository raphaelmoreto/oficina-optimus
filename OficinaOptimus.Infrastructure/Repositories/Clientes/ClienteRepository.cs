using Dapper;
using OficinaOptimus.Domain.Entities.Clientes;
using OficinaOptimus.Domain.Interfaces.Repositories.Clientes;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories._base;
using System.Text;

namespace OficinaOptimus.Infrastructure.Repositories.Clientes
{
    public class ClienteRepository : BaseRepository<ClienteEntity>, IClienteRepository
    {
        public ClienteRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

        public override async Task<IEnumerable<ClienteEntity>> GetAll()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT id");
            sb.AppendLine("           ,nome");
            sb.AppendLine("           ,cnpj_cpf");
            sb.AppendLine("           ,email");
            sb.AppendLine("           ,telefone");
            sb.AppendLine("           ,ativo");
            sb.AppendLine("FROM Clientes");
            sb.AppendLine("WHERE ativo = 1");
            sb.AppendLine("ORDER BY nome");

            using var connection = CreateConnection();
            return await connection.QueryAsync<ClienteEntity>(sb.ToString());
        }

        public async Task<bool> ExisteCnpjCpf(string cnpjCpf, int idIgnorar = 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Clientes");
            sb.AppendLine("WHERE cnpj_cpf = @CnpjCpf");
            sb.AppendLine("AND id <> @IdIgnorar");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { CnpjCpf = cnpjCpf, IdIgnorar = idIgnorar }) > 0;
        }

        public async Task<bool> ExisteEmail(string email, int idIgnorar = 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Clientes");
            sb.AppendLine("WHERE email = @Email");
            sb.AppendLine("AND id <> @IdIgnorar");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { Email = email, IdIgnorar = idIgnorar }) > 0;
        }

        public async Task<bool> PossuiVinculos(int id)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine("(SELECT COUNT(1) FROM Veiculos WHERE fk_cliente = @Id)");
            sb.AppendLine("+ (SELECT COUNT(1) FROM Ordem_Servicos WHERE fk_cliente = @Id)");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { Id = id }) > 0;
        }
    }
}
