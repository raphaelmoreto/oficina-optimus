using OficinaOptimus.Domain.Entities.Clientes;
using OficinaOptimus.Domain.Interfaces.Repositories.Base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Cliente
{
    public interface IClienteRepository : IDelete<ClienteEntity>, IGetAll<ClienteEntity>, IGetById<ClienteEntity>, IInsert<ClienteEntity>, IUpdate<ClienteEntity>
    {

    }
}
