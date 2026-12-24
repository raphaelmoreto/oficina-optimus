using Dapper;
using OficinaOptimus.Domain.Entities.Servicos;
using OficinaOptimus.Domain.Interfaces.Repositories.Servicos;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories._base;
using System.Text;

namespace OficinaOptimus.Infrastructure.Repositories.Servicos
{
    public class ServicoRepository : BaseRepository<ServicoEntity>, IServicoRepository
    {
        public ServicoRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

        public override async Task<IEnumerable<ServicoEntity>> GetAll()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<ServicoEntity>("SELECT id, nome, preco, ativo FROM Servicos WHERE ativo = 1 ORDER BY nome");
        }

        public async Task<(IEnumerable<ServicoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina)
        {
            const string filtro = "WHERE ativo = 1 AND nome LIKE @Pesquisa";

            StringBuilder sb = new StringBuilder();
            // CONSULTA 1: QUANTOS EXISTEM NO TOTAL
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Servicos");
            sb.AppendLine($"{filtro};");

            // CONSULTA 2: SÓ OS DESTA PÁGINA
            sb.AppendLine("SELECT id");
            sb.AppendLine("           ,nome");
            sb.AppendLine("           ,preco");
            sb.AppendLine("           ,ativo");
            sb.AppendLine("FROM Servicos");
            sb.AppendLine(filtro);
            // AQUI NÃO PRECISA DESEMPATAR PELO "id": O NOME DO SERVIÇO É "UNIQUE", NUNCA SE REPETE
            sb.AppendLine("ORDER BY nome");
            sb.AppendLine("OFFSET @Pular ROWS FETCH NEXT @TamanhoPagina ROWS ONLY;");

            var parametros = new
            {
                Pesquisa = $"%{pesquisa}%",
                Pular = (pagina - 1) * tamanhoPagina,
                TamanhoPagina = tamanhoPagina
            };

            using var connection = CreateConnection();
            using var resultado = await connection.QueryMultipleAsync(sb.ToString(), parametros);
            var total = await resultado.ReadSingleAsync<int>();
            var servicos = await resultado.ReadAsync<ServicoEntity>();

            return (servicos, total);
        }

        // PROCURA TAMBÉM NOS INATIVOS, PORQUE O "UNIQUE" DO BANCO VALE PARA TODOS
        public async Task<bool> ExisteNome(string nome, int idIgnorar = 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Servicos");
            sb.AppendLine("WHERE nome = @Nome");
            sb.AppendLine("AND id <> @IdIgnorar");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { Nome = nome, IdIgnorar = idIgnorar }) > 0;
        }
    }
}