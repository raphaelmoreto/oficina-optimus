using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Domain.Entities.Clientes;

namespace OficinaOptimus.Application.Mapper.Clientes
{
    public static class ClientesMapper
    {
        public static ClienteEntity ToEntity(ClienteInputDto dto)
        {
            return new ClienteEntity
            (
                dto.Nome,
                dto.Cnpj_Cpf,
                dto.Email,
                dto.Telefone
            );
        }

        public static ClienteOutputDto ToOutputDto(ClienteEntity cliente)
        {
            return new ClienteOutputDto
            (
                cliente.Id,
                cliente.Nome,
                cliente.Cnpj_Cpf,
                cliente.Email,
                cliente.Telefone
            );
        }

        public static IEnumerable<ClienteOutputDto> ToOutputDtoList(IEnumerable<ClienteEntity> clientes)
        {
            return clientes.Select(ToOutputDto);
        }
    }
}
