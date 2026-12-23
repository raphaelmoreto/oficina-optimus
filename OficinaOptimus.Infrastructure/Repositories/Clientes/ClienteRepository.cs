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

        public async Task<(IEnumerable<ClienteEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina)
        {
            const string filtro = "WHERE ativo = 1 AND (nome LIKE @Pesquisa OR cnpj_cpf LIKE @Pesquisa OR email LIKE @Pesquisa)";

            StringBuilder sb = new StringBuilder();
            // CONSULTA 1: QUANTOS EXISTEM NO TOTAL
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Clientes");
            sb.AppendLine($"{filtro};");

            // CONSULTA 2: SÓ OS DESTA PÁGINA
            sb.AppendLine("SELECT id");
            sb.AppendLine("           ,nome");
            sb.AppendLine("           ,cnpj_cpf");
            sb.AppendLine("           ,email");
            sb.AppendLine("           ,telefone");
            sb.AppendLine("           ,ativo");
            sb.AppendLine("FROM Clientes");
            sb.AppendLine(filtro);
            // O "id" DESEMPATA NOMES IGUAIS. SEM ELE, UM CLIENTE PODERIA APARECER EM DUAS PÁGINAS
            sb.AppendLine("ORDER BY nome, id");
            // "OFFSET" = QUANTOS PULAR | "FETCH NEXT" = QUANTOS TRAZER
            sb.AppendLine("OFFSET @Pular ROWS FETCH NEXT @TamanhoPagina ROWS ONLY;");

            var parametros = new
            {
                Pesquisa = $"%{pesquisa}%",
                Pular = (pagina - 1) * tamanhoPagina, // PÁGINA 1 PULA 0, PÁGINA 2 PULA 16, PÁGINA 3 PULA 32...
                TamanhoPagina = tamanhoPagina
            };

            using var connection = CreateConnection();

            // "QueryMultiple": UMA IDA SÓ AO BANCO, DOIS RESULTADOS (LIDOS NA MESMA ORDEM DOS SELECTS)
            using var resultado = await connection.QueryMultipleAsync(sb.ToString(), parametros);
            var total = await resultado.ReadSingleAsync<int>();
            var clientes = await resultado.ReadAsync<ClienteEntity>();

            return (clientes, total);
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
