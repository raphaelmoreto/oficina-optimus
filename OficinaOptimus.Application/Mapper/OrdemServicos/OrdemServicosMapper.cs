using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.OrdemServicos;
using OficinaOptimus.Domain.Entities.OrdemServicos;
using OficinaOptimus.Domain.Enums.OrdemServicos;

namespace OficinaOptimus.Application.Mapper.OrdemServicos
{
    public static class OrdemServicosMapper
    {
        public static OrdemServicoEntity ToEntity(OrdemServicosInputDto dto)
        {
            return new OrdemServicoEntity
            (
                dto.Problema_Relatado,
                dto.Diagnostico_Mecanico,
                dto.Fk_Cliente,
                dto.Fk_Veiculo,
                (eStatusOrdemServicos)dto.Fk_Status,
                dto.Itens.Select(i => new ItemOrdemServicoEntity(i.Quantidade, i.Valor_Unitario, i.Fk_Servico))
            );
        }

        public static OrdemServicosOutputDto ToOutputDto(OrdemServicoEntity ordem)
        {
            return new OrdemServicosOutputDto
            (
                ordem.Id,
                ordem.Problema_Relatado,
                ordem.Diagnostico_Mecanico,
                ordem.Data_Abertura,
                ordem.Previsao_Conclusao,
                ordem.Valor_Total,
                ordem.Fk_Cliente,
                ordem.Fk_Veiculo,
                (int)ordem.Fk_Status,
                ordem.ClienteNome,
                ordem.Veiculo,
                ordem.Status
            );
        }

        public static IEnumerable<OrdemServicosOutputDto> ToOutputDtoList(IEnumerable<OrdemServicoEntity> ordens)
        {
            return ordens.Select(ToOutputDto);
        }

        public static IEnumerable<ItemOrdemServicosDto> ToItemDtoList(IEnumerable<ItemOrdemServicoEntity> itens)
        {
            return itens.Select(i => new ItemOrdemServicosDto(i.Fk_Servico, i.ServicoNome, i.Quantidade, i.Valor_Unitario));
        }

        public static IEnumerable<OpcaoDto> ToOpcaoDtoList(IEnumerable<(int Id, string Nome)> opcoes)
        {
            return opcoes.Select(o => new OpcaoDto(o.Id, o.Nome));
        }
    }
}