using OficinaOptimus.Domain.Entities.Servicos;
using OficinaOptimus.Domain.Interfaces.Repositories._base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Servicos
{
    public interface IServicoRepository : IGetAll<ServicoEntity>, IGetById<ServicoEntity>, IInsert<ServicoEntity>, IUpdate<ServicoEntity>
    {
        Task<(IEnumerable<ServicoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina);

        Task<bool> ExisteNome(string nome, int idIgnorar = 0);
    }
}