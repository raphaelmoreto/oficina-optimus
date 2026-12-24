using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Application.Interfaces.Services._base;

namespace OficinaOptimus.Application.Interfaces.Services.Servicos
{
    public interface IServicoService : IDelete, IInsert<ServicosInputDto>, IUpdate<ServicosInputDto>
    {
        Task<IEnumerable<ServicosOutputDto>> GetAll();

        Task<PaginacaoDto<ServicosOutputDto>> GetPaginacao(string pesquisa, int pagina);
    }
}