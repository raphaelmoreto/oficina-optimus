using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Base;

namespace OficinaOptimus.Application.Interfaces.Services.Cliente
{
    public interface IClienteService : IDelete, IInsert<ClienteInputDto>, IUpdate<ClienteInputDto>
    {

    }
}
