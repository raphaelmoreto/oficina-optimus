using OficinaOptimus.Domain.Entities.OrdemServicos;
using OficinaOptimus.Domain.Interfaces.Repositories._base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.OrdemServicos
{
    // "GetById" TRAZ A ORDEM COM OS ITENS. "Insert" E "Update" GRAVAM A ORDEM E OS ITENS JUNTOS
    public interface IOrdemServicoRepository : IGetById<OrdemServicoEntity>, IInsert<OrdemServicoEntity>, IUpdate<OrdemServicoEntity>
    {
        Task<IEnumerable<OrdemServicoEntity>> GetAtrasadas();

        Task<(IEnumerable<OrdemServicoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina);

        Task<IEnumerable<ItemOrdemServicoEntity>> GetItens(int idOrdemServico);

        Task<IEnumerable<(int Id, string Nome)>> GetStatus();

        Task<(int EmAndamento, int Concluidas)> GetTotais();

        Task<IEnumerable<(int Id, string Nome)>> GetVeiculosDoCliente(int idCliente);
    }
}