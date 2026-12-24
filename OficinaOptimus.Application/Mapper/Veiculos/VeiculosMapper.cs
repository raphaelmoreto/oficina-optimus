using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Veiculos;
using OficinaOptimus.Domain.Entities.Veiculos;

namespace OficinaOptimus.Application.Mapper.Veiculos
{
    public static class VeiculosMapper
    {
        public static VeiculoEntity ToEntity(VeiculosInputDto dto)
        {
            return new VeiculoEntity
            (
                dto.Chassi,
                dto.Ano_Fabricacao,
                dto.Placa,
                dto.Fk_Cliente,
                dto.Fk_Cor,
                dto.Fk_Modelo
            );
        }

        public static VeiculosOutputDto ToOutputDto(VeiculoEntity veiculo)
        {
            return new VeiculosOutputDto
            (
                veiculo.Id,
                veiculo.Chassi,
                veiculo.Ano_Fabricacao,
                veiculo.Placa,
                veiculo.Fk_Cliente,
                veiculo.Fk_Cor,
                veiculo.Fk_Modelo,
                veiculo.ClienteNome,
                veiculo.Cor,
                veiculo.Marca,
                veiculo.Modelo
            );
        }

        public static IEnumerable<VeiculosOutputDto> ToOutputDtoList(IEnumerable<VeiculoEntity> veiculos)
        {
            return veiculos.Select(ToOutputDto);
        }

        public static IEnumerable<OpcaoDto> ToOpcaoDtoList(IEnumerable<(int Id, string Nome)> opcoes)
        {
            return opcoes.Select(o => new OpcaoDto(o.Id, o.Nome));
        }
    }
}