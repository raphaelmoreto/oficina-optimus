using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Domain.Entities.Servicos;

namespace OficinaOptimus.Application.Mapper.Servicos
{
    public static class ServicosMapper
    {
        public static ServicoEntity ToEntity(ServicosInputDto dto)
        {
            return new ServicoEntity(dto.Nome, dto.Preco);
        }

        public static ServicosOutputDto ToOutputDto(ServicoEntity servico)
        {
            return new ServicosOutputDto(servico.Id, servico.Nome, servico.Preco);
        }

        public static IEnumerable<ServicosOutputDto> ToOutputDtoList(IEnumerable<ServicoEntity> servicos)
        {
            return servicos.Select(ToOutputDto);
        }
    }
}