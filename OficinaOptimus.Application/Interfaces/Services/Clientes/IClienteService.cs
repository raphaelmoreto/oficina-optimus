using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services._base;

namespace OficinaOptimus.Application.Interfaces.Services.Clientes
{
    public interface IClienteService : IDelete, IInsert<ClienteInputDto>, IUpdate<ClienteInputDto>
    {
        Task<IEnumerable<ClienteOutputDto>> GetAll();
    }
}
