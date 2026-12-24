using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Veiculos;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Interfaces.Services.Veiculos;
using OficinaOptimus.Application.Mapper.Veiculos;
using OficinaOptimus.Application.Services._base;
using OficinaOptimus.Domain.Interfaces.Repositories.Veiculos;

namespace OficinaOptimus.Application.Services.Veiculos
{
    public class VeiculoService : IVeiculoService
    {
        private readonly IVeiculoRepository veiculoRepository;

        // USADO PARA A PAGINAÇÃO
        private const int TamanhoPagina = 16;

        public VeiculoService(IVeiculoRepository veiculoRepository)
        {
            this.veiculoRepository = veiculoRepository;
        }

        public async Task<PaginacaoDto<VeiculosOutputDto>> GetPaginacao(string pesquisa, int pagina)
        {
            var (veiculos, total) = await veiculoRepository.GetPaginacao(pesquisa, pagina, TamanhoPagina);

            var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanhoPagina));

            // A PÁGINA DEIXOU DE EXISTIR (EX.: EXCLUIU O ÚNICO VEÍCULO DA ÚLTIMA): VOLTA PARA A ÚLTIMA QUE EXISTE
            if (pagina > totalPaginas)
                return await GetPaginacao(pesquisa, totalPaginas);

            return new PaginacaoDto<VeiculosOutputDto>(VeiculosMapper.ToOutputDtoList(veiculos), pagina, totalPaginas, total);
        }

        public async Task<IEnumerable<OpcaoDto>> GetCores()
        {
            return VeiculosMapper.ToOpcaoDtoList(await veiculoRepository.GetCores());
        }

        public async Task<IEnumerable<OpcaoDto>> GetModelos()
        {
            return VeiculosMapper.ToOpcaoDtoList(await veiculoRepository.GetModelos());
        }

        public async Task<IStandardResponse> Insert(VeiculosInputDto dto)
        {
            var veiculo = VeiculosMapper.ToEntity(dto);
            if (!veiculo.Validar())
                return StandardResponse.Error("DADOS INVÁLIDOS", veiculo.Notifications.Select(n => n.Message));

            if (await veiculoRepository.ExisteChassi(veiculo.Chassi))
                return StandardResponse.Error("JÁ EXISTE UM VEÍCULO COM ESSE CHASSI (PODE ESTAR INATIVO)");

            if (await veiculoRepository.ExistePlaca(veiculo.Placa))
                return StandardResponse.Error("JÁ EXISTE UM VEÍCULO COM ESSA PLACA");

            if (!await veiculoRepository.Insert(veiculo))
                return StandardResponse.Error("NÃO FOI POSSÍVEL CADASTRAR O VEÍCULO");

            return StandardResponse.Ok("VEÍCULO CADASTRADO COM SUCESSO");
        }

        public async Task<IStandardResponse> Update(int id, VeiculosInputDto dto)
        {
            var veiculo = await veiculoRepository.GetById(id);
            if (veiculo is null)
                return StandardResponse.Error("VEÍCULO NÃO ENCONTRADO");

            if (!veiculo.Atualizar(VeiculosMapper.ToEntity(dto)))
                return StandardResponse.Error("DADOS INVÁLIDOS", veiculo.Notifications.Select(n => n.Message));

            // "id" NO SEGUNDO PARÂMETRO: O PRÓPRIO VEÍCULO NÃO CONTA COMO DUPLICADO
            if (await veiculoRepository.ExisteChassi(veiculo.Chassi, id))
                return StandardResponse.Error("JÁ EXISTE OUTRO VEÍCULO COM ESSE CHASSI (PODE ESTAR INATIVO)");

            if (await veiculoRepository.ExistePlaca(veiculo.Placa, id))
                return StandardResponse.Error("JÁ EXISTE OUTRO VEÍCULO COM ESSA PLACA");

            if (!await veiculoRepository.Update(veiculo))
                return StandardResponse.Error("NÃO FOI POSSÍVEL ATUALIZAR O VEÍCULO");

            return StandardResponse.Ok("VEÍCULO ATUALIZADO COM SUCESSO");
        }

        public async Task<IStandardResponse> Delete(int id)
        {
            var veiculo = await veiculoRepository.GetById(id);
            if (veiculo is null)
                return StandardResponse.Error("VEÍCULO NÃO ENCONTRADO");

            // NÃO APAGA DO BANCO: SÓ MARCA COMO INATIVO
            veiculo.Desativar();

            if (!await veiculoRepository.Update(veiculo))
                return StandardResponse.Error("NÃO FOI POSSÍVEL EXCLUIR O VEÍCULO");

            return StandardResponse.Ok("VEÍCULO EXCLUÍDO COM SUCESSO");
        }
    }
}