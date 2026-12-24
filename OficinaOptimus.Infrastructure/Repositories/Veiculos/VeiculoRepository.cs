using Dapper;
using OficinaOptimus.Domain.Entities.Veiculos;
using OficinaOptimus.Domain.Interfaces.Repositories.Veiculos;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories._base;
using System.Text;

namespace OficinaOptimus.Infrastructure.Repositories.Veiculos
{
    public class VeiculoRepository : BaseRepository<VeiculoEntity>, IVeiculoRepository
    {
        public VeiculoRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

        public async Task<(IEnumerable<VeiculoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina)
        {
            // OS MESMOS "JOIN" E FILTRO VALEM PARA AS DUAS CONSULTAS
            StringBuilder origem = new StringBuilder();
            origem.AppendLine("FROM Veiculos v");
            origem.AppendLine("INNER JOIN Clientes cli ON cli.id = v.fk_cliente");
            origem.AppendLine("INNER JOIN Modelos_Veiculo mdl ON mdl.id = v.fk_modelo");
            origem.AppendLine("INNER JOIN Marcas_Veiculo mar ON mar.id = mdl.fk_marca");
            // "LEFT JOIN": NO BANCO A COR PODE SER NULA, E O VEÍCULO SEM COR TAMBÉM PRECISA APARECER
            origem.AppendLine("LEFT JOIN Cores cor ON cor.id = v.fk_cor");
            origem.AppendLine("WHERE v.ativo = 1");
            origem.AppendLine("AND (v.placa LIKE @Pesquisa OR v.chassi LIKE @Pesquisa OR cli.nome LIKE @Pesquisa");
            origem.AppendLine("     OR mar.nome LIKE @Pesquisa OR mdl.nome LIKE @Pesquisa)");

            StringBuilder sb = new StringBuilder();
            // CONSULTA 1: QUANTOS EXISTEM NO TOTAL
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine($"{origem};");

            // CONSULTA 2: SÓ OS DESTA PÁGINA
            sb.AppendLine("SELECT v.id");
            sb.AppendLine("           ,v.chassi");
            sb.AppendLine("           ,v.ano_fabricacao");
            sb.AppendLine("           ,v.placa");
            sb.AppendLine("           ,v.fk_cliente");
            sb.AppendLine("           ,v.fk_cor");
            sb.AppendLine("           ,v.fk_modelo");
            sb.AppendLine("           ,v.ativo");
            // O "AS" PRECISA TER O MESMO NOME DA PROPRIEDADE DA "VeiculoEntity": É ASSIM QUE O DAPPER SABE ONDE COLOCAR
            sb.AppendLine("           ,cli.nome AS ClienteNome");
            sb.AppendLine("           ,COALESCE(cor.nome, '-') AS Cor");
            sb.AppendLine("           ,mar.nome AS Marca");
            sb.AppendLine("           ,mdl.nome AS Modelo");
            sb.AppendLine(origem.ToString());
            sb.AppendLine("ORDER BY cli.nome, v.id");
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
            var veiculos = await resultado.ReadAsync<VeiculoEntity>();

            return (veiculos, total);
        }

        // NA TUPLA, O DAPPER PREENCHE PELA ORDEM DAS COLUNAS: PRIMEIRO O "id", DEPOIS O "nome"
        public async Task<IEnumerable<(int Id, string Nome)>> GetCores()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<(int Id, string Nome)>("SELECT id, nome FROM Cores ORDER BY nome");
        }

        public async Task<IEnumerable<(int Id, string Nome)>> GetModelos()
        {
            // MOSTRA "Toyota - Corolla" NA LISTA
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT mdl.id");
            sb.AppendLine("           ,CONCAT(mar.nome, ' - ', mdl.nome) AS Nome");
            sb.AppendLine("FROM Modelos_Veiculo mdl");
            sb.AppendLine("INNER JOIN Marcas_Veiculo mar ON mar.id = mdl.fk_marca");
            sb.AppendLine("ORDER BY mar.nome, mdl.nome");

            using var connection = CreateConnection();
            return await connection.QueryAsync<(int Id, string Nome)>(sb.ToString());
        }

        public async Task<bool> ExisteChassi(string chassi, int idIgnorar = 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Veiculos");
            sb.AppendLine("WHERE chassi = @Chassi");
            sb.AppendLine("AND id <> @IdIgnorar");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { Chassi = chassi, IdIgnorar = idIgnorar }) > 0;
        }

        public async Task<bool> ExistePlaca(string placa, int idIgnorar = 0)
        {
            // SÓ ENTRE OS ATIVOS: A PLACA NÃO É "UNIQUE" NO BANCO, ENTÃO A DE UM VEÍCULO EXCLUÍDO PODE SER USADA DE NOVO
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine("FROM Veiculos");
            sb.AppendLine("WHERE placa = @Placa");
            sb.AppendLine("AND ativo = 1");
            sb.AppendLine("AND id <> @IdIgnorar");

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sb.ToString(), new { Placa = placa, IdIgnorar = idIgnorar }) > 0;
        }
    }
}