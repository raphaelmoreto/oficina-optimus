using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Cliente;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Services.Cliente
{
    public class ClienteService : IClienteService
    {
        public Task<IStandardResponse> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IStandardResponse> Insert(ClienteInputDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<IStandardResponse> Update(int id, ClienteInputDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
