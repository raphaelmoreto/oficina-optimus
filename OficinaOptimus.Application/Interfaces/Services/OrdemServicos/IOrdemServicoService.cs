using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services._base;

namespace OficinaOptimus.Application.Interfaces.Services.OrdemServicos
{
    public interface IOrdemServicoService : IDelete, IInsert<OrdemServicosInputDto>, IUpdate<OrdemServicosInputDto>
    {
        Task<IEnumerable<OrdemServicosOutputDto>> GetAtrasadas();

        Task<PaginacaoDto<OrdemServicosOutputDto>> GetPaginacao(string pesquisa, int pagina);

        Task<IEnumerable<ItemOrdemServicosDto>> GetItens(int id);

        Task<IEnumerable<OpcaoDto>> GetStatus();

        Task<(int EmAndamento, int Concluidas)> GetTotais();

        Task<IEnumerable<OpcaoDto>> GetVeiculosDoCliente(int idCliente);
    }
}