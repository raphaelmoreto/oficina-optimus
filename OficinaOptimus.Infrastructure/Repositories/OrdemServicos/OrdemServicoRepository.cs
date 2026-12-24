using Dapper;
using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities.OrdemServicos;
using OficinaOptimus.Domain.Enums.OrdemServicos;
using OficinaOptimus.Domain.Interfaces.Repositories.OrdemServicos;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories._base;
using System.Data;
using System.Text;

namespace OficinaOptimus.Infrastructure.Repositories.OrdemServicos
{
    public class OrdemServicoRepository : BaseRepository<OrdemServicoEntity>, IOrdemServicoRepository
    {
        public OrdemServicoRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

        // ===== CONSULTAS =====

        // ORDENS QUE JÁ PASSARAM DA PREVISÃO E AINDA NÃO FORAM CONCLUÍDAS
        public async Task<IEnumerable<OrdemServicoEntity>> GetAtrasadas()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT o.id");
            sb.AppendLine("           ,o.previsao_conclusao");
            sb.AppendLine("           ,cli.nome AS ClienteNome");
            sb.AppendLine("           ,CONCAT(v.placa, ' - ', mdl.nome) AS Veiculo");
            sb.AppendLine("           ,st.nome AS Status");
            sb.AppendLine("FROM Ordem_Servicos o");
            sb.AppendLine("INNER JOIN Clientes cli ON cli.id = o.fk_cliente");
            sb.AppendLine("INNER JOIN Veiculos v ON v.id = o.fk_veiculo");
            sb.AppendLine("INNER JOIN Modelos_Veiculo mdl ON mdl.id = v.fk_modelo");
            sb.AppendLine("INNER JOIN Status_Ordem_Servicos st ON st.id = o.fk_status");
            sb.AppendLine("WHERE o.ativo = 1");
            sb.AppendLine("AND o.fk_status <> @Concluida");
            sb.AppendLine("AND o.previsao_conclusao < @Hoje");
            sb.AppendLine("ORDER BY o.previsao_conclusao, o.id");

            using var connection = CreateConnection();
            return await connection.QueryAsync<OrdemServicoEntity>(sb.ToString(), new { Concluida = (int)eStatusOrdemServicos.CONCLUIDA, Hoje = DateTime.Today });
        }

        public async Task<(IEnumerable<OrdemServicoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina)
        {
            // OS MESMOS "JOIN" E FILTRO VALEM PARA AS DUAS CONSULTAS
            StringBuilder origem = new StringBuilder();
            origem.AppendLine("FROM Ordem_Servicos o");
            origem.AppendLine("INNER JOIN Clientes cli ON cli.id = o.fk_cliente");
            origem.AppendLine("INNER JOIN Veiculos v ON v.id = o.fk_veiculo");
            origem.AppendLine("INNER JOIN Modelos_Veiculo mdl ON mdl.id = v.fk_modelo");
            origem.AppendLine("INNER JOIN Status_Ordem_Servicos st ON st.id = o.fk_status");
            origem.AppendLine("WHERE o.ativo = 1");
            // O NÚMERO DA ORDEM PRECISA SER EXATO. OS OUTROS CAMPOS ACEITAM UM PEDAÇO DO TEXTO
            origem.AppendLine("AND (CAST(o.id AS VARCHAR(10)) = @Numero OR cli.nome LIKE @Pesquisa OR v.placa LIKE @Pesquisa");
            origem.AppendLine("     OR mdl.nome LIKE @Pesquisa OR st.nome LIKE @Pesquisa)");

            StringBuilder sb = new StringBuilder();
            // CONSULTA 1: QUANTAS EXISTEM NO TOTAL
            sb.AppendLine("SELECT COUNT(1)");
            sb.AppendLine($"{origem};");

            // CONSULTA 2: SÓ AS DESTA PÁGINA
            sb.AppendLine("SELECT o.id");
            sb.AppendLine("           ,o.problema_relatado");
            sb.AppendLine("           ,o.diagnostico_mecanico");
            sb.AppendLine("           ,o.data_abertura");
            sb.AppendLine("           ,o.previsao_conclusao");
            sb.AppendLine("           ,o.valor_total");
            sb.AppendLine("           ,o.fk_cliente");
            sb.AppendLine("           ,o.fk_veiculo");
            sb.AppendLine("           ,o.fk_status");
            sb.AppendLine("           ,o.ativo");
            // O "AS" PRECISA TER O MESMO NOME DA PROPRIEDADE DA "OrdemServicoEntity"
            sb.AppendLine("           ,cli.nome AS ClienteNome");
            sb.AppendLine("           ,CONCAT(v.placa, ' - ', mdl.nome) AS Veiculo");
            sb.AppendLine("           ,st.nome AS Status");
            sb.AppendLine(origem.ToString());
            // "DESC": AS ORDENS MAIS NOVAS APARECEM PRIMEIRO
            sb.AppendLine("ORDER BY o.id DESC");
            sb.AppendLine("OFFSET @Pular ROWS FETCH NEXT @TamanhoPagina ROWS ONLY;");

            var parametros = new
            {
                Numero = pesquisa,
                Pesquisa = $"%{pesquisa}%",
                Pular = (pagina - 1) * tamanhoPagina,
                TamanhoPagina = tamanhoPagina
            };

            using var connection = CreateConnection();
            using var resultado = await connection.QueryMultipleAsync(sb.ToString(), parametros);
            var total = await resultado.ReadSingleAsync<int>();
            var ordens = await resultado.ReadAsync<OrdemServicoEntity>();

            return (ordens, total);
        }

        // O "GetById" DA BASE SÓ LÊ A TABELA "Ordem_Servicos". AQUI COMPLETAMOS COM OS ITENS,
        // SENÃO O "Update" ACHARIA QUE A ORDEM NÃO TEM NENHUM E APAGARIA TODOS
        public override async Task<OrdemServicoEntity?> GetById(int id)
        {
            var ordem = await base.GetById(id);
            ordem?.SetItens(await GetItens(id));
            return ordem;
        }

        public async Task<IEnumerable<ItemOrdemServicoEntity>> GetItens(int idOrdemServico)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT i.id");
            sb.AppendLine("           ,i.quantidade");
            sb.AppendLine("           ,i.valor_unitario");
            sb.AppendLine("           ,i.fk_servico");
            sb.AppendLine("           ,i.fk_ordemServico");
            sb.AppendLine("           ,s.nome AS ServicoNome");
            sb.AppendLine("FROM Itens_Ordem_Servicos i");
            sb.AppendLine("INNER JOIN Servicos s ON s.id = i.fk_servico");
            sb.AppendLine("WHERE i.fk_ordemServico = @IdOrdemServico");
            sb.AppendLine("ORDER BY i.id");

            using var connection = CreateConnection();
            return await connection.QueryAsync<ItemOrdemServicoEntity>(sb.ToString(), new { IdOrdemServico = idOrdemServico });
        }

        public async Task<IEnumerable<(int Id, string Nome)>> GetStatus()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<(int Id, string Nome)>("SELECT id, nome FROM Status_Ordem_Servicos ORDER BY id");
        }

        public async Task<(int EmAndamento, int Concluidas)> GetTotais()
        {
            // UMA CONSULTA SÓ PARA OS DOIS CARTÕES: CADA "SUM" CONTA AS LINHAS QUE ATENDEM À SUA CONDIÇÃO
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT COALESCE(SUM(CASE WHEN fk_status <> @Concluida THEN 1 ELSE 0 END), 0)");
            sb.AppendLine("           ,COALESCE(SUM(CASE WHEN fk_status = @Concluida THEN 1 ELSE 0 END), 0)");
            sb.AppendLine("FROM Ordem_Servicos");
            // AS CANCELADAS ESTÃO INATIVAS, ENTÃO NÃO ENTRAM NA CONTA
            sb.AppendLine("WHERE ativo = 1");

            using var connection = CreateConnection();
            return await connection.QuerySingleAsync<(int EmAndamento, int Concluidas)>(sb.ToString(), new { Concluida = (int)eStatusOrdemServicos.CONCLUIDA });
        }

        public async Task<IEnumerable<(int Id, string Nome)>> GetVeiculosDoCliente(int idCliente)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT v.id");
            sb.AppendLine("           ,CONCAT(v.placa, ' - ', mdl.nome) AS Nome");
            sb.AppendLine("FROM Veiculos v");
            sb.AppendLine("INNER JOIN Modelos_Veiculo mdl ON mdl.id = v.fk_modelo");
            sb.AppendLine("WHERE v.ativo = 1");
            sb.AppendLine("AND v.fk_cliente = @IdCliente");
            sb.AppendLine("ORDER BY v.placa");

            using var connection = CreateConnection();
            return await connection.QueryAsync<(int Id, string Nome)>(sb.ToString(), new { IdCliente = idCliente });
        }

        // ===== GRAVAÇÃO =====

        // "TRANSACTION" = TUDO OU NADA. SE DER ERRO NO MEIO, O "Commit" NÃO ACONTECE E O BANCO DESFAZ O QUE JÁ TINHA FEITO.
        // SEM ELA, PODERIA SOBRAR UMA ORDEM GRAVADA SEM OS SERVIÇOS
        public override async Task<bool> Insert(OrdemServicoEntity entity)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            // O "InsertAsync" DEVOLVE O "id" QUE O BANCO CRIOU PARA A ORDEM
            var idOrdemServico = await connection.InsertAsync(entity, transaction);
            await InserirItens(connection, transaction, idOrdemServico, entity.Itens);

            transaction.Commit();
            return idOrdemServico > 0;
        }

        public override async Task<bool> Update(OrdemServicoEntity entity)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            if (!await connection.UpdateAsync(entity, transaction))
                return false;

            // MAIS SIMPLES DO QUE DESCOBRIR O QUE MUDOU: APAGA OS ITENS ANTIGOS E INSERE OS ATUAIS
            await connection.ExecuteAsync("DELETE FROM Itens_Ordem_Servicos WHERE fk_ordemServico = @Id", new { entity.Id }, transaction);
            await InserirItens(connection, transaction, entity.Id, entity.Itens);

            transaction.Commit();
            return true;
        }

        private static async Task InserirItens(IDbConnection connection, IDbTransaction transaction, int idOrdemServico, IEnumerable<ItemOrdemServicoEntity> itens)
        {
            foreach (var item in itens)
            {
                item.SetFkOrdemServico(idOrdemServico);
                await connection.InsertAsync(item, transaction);
            }
        }
    }
}