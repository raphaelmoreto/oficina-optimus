using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Veiculos;
using OficinaOptimus.Application.Interfaces.Services._base;

namespace OficinaOptimus.Application.Interfaces.Services.Veiculos
{
    public interface IVeiculoService : IDelete, IInsert<VeiculosInputDto>, IUpdate<VeiculosInputDto>
    {
        Task<PaginacaoDto<VeiculosOutputDto>> GetPaginacao(string pesquisa, int pagina);

        Task<IEnumerable<OpcaoDto>> GetCores();

        Task<IEnumerable<OpcaoDto>> GetModelos();
    }
}