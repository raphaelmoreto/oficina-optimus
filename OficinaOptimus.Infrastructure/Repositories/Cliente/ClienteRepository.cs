using OficinaOptimus.Domain.Entities.Clientes;
using OficinaOptimus.Domain.Interfaces.Repositories.Cliente;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories.Base;

namespace OficinaOptimus.Infrastructure.Repositories.Cliente
{
    public class ClienteRepository : BaseRepository<ClienteEntity>, IClienteRepository
    {
        public ClienteRepository(IDatabaseConnection dbConnection) : base(dbConnection) { }

    }
}
