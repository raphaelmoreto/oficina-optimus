using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Mapper.OrdemServicos;
using OficinaOptimus.Application.Services._base;
using OficinaOptimus.Domain.Enums.OrdemServicos;
using OficinaOptimus.Domain.Interfaces.Repositories.OrdemServicos;

namespace OficinaOptimus.Application.Services.OrdemServicos
{
    public class OrdemServicoService : IOrdemServicoService
    {
        private readonly IOrdemServicoRepository ordemServicoRepository;

        // USADO PARA A PAGINAÇÃO
        private const int TamanhoPagina = 16;

        public OrdemServicoService(IOrdemServicoRepository ordemServicoRepository)
        {
            this.ordemServicoRepository = ordemServicoRepository;
        }

        public async Task<IEnumerable<OrdemServicosOutputDto>> GetAtrasadas()
        {
            return OrdemServicosMapper.ToOutputDtoList(await ordemServicoRepository.GetAtrasadas());
        }

        public async Task<PaginacaoDto<OrdemServicosOutputDto>> GetPaginacao(string pesquisa, int pagina)
        {
            var (ordens, total) = await ordemServicoRepository.GetPaginacao(pesquisa, pagina, TamanhoPagina);

            var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanhoPagina));

            // A PÁGINA DEIXOU DE EXISTIR (EX.: CANCELOU A ÚNICA ORDEM DA ÚLTIMA): VOLTA PARA A ÚLTIMA QUE EXISTE
            if (pagina > totalPaginas)
                return await GetPaginacao(pesquisa, totalPaginas);

            return new PaginacaoDto<OrdemServicosOutputDto>(OrdemServicosMapper.ToOutputDtoList(ordens), pagina, totalPaginas, total);
        }

        public async Task<IEnumerable<ItemOrdemServicosDto>> GetItens(int id)
        {
            return OrdemServicosMapper.ToItemDtoList(await ordemServicoRepository.GetItens(id));
        }

        public async Task<IEnumerable<OpcaoDto>> GetStatus()
        {
            // "CANCELADA" NÃO APARECE NA LISTA: PARA CANCELAR EXISTE O BOTÃO DA TABELA (MÉTODO "Delete")
            var status = await ordemServicoRepository.GetStatus();
            return OrdemServicosMapper.ToOpcaoDtoList(status.Where(s => s.Id != (int)eStatusOrdemServicos.CANCELADA));
        }

        public async Task<(int EmAndamento, int Concluidas)> GetTotais()
        {
            return await ordemServicoRepository.GetTotais();
        }

        public async Task<IEnumerable<OpcaoDto>> GetVeiculosDoCliente(int idCliente)
        {
            return OrdemServicosMapper.ToOpcaoDtoList(await ordemServicoRepository.GetVeiculosDoCliente(idCliente));
        }

        public async Task<IStandardResponse> Insert(OrdemServicosInputDto dto)
        {
            var ordem = OrdemServicosMapper.ToEntity(dto);

            // TODA ORDEM NOVA COMEÇA COMO "ABERTA"
            ordem.SetFkStatus();

            if (!ordem.Validar())
                return StandardResponse.Error("DADOS INVÁLIDOS", ordem.Notifications.Select(n => n.Message));

            if (!await ordemServicoRepository.Insert(ordem))
                return StandardResponse.Error("NÃO FOI POSSÍVEL ABRIR A ORDEM DE SERVIÇO");

            return StandardResponse.Ok("ORDEM DE SERVIÇO ABERTA COM SUCESSO");
        }

        public async Task<IStandardResponse> Update(int id, OrdemServicosInputDto dto)
        {
            var ordem = await ordemServicoRepository.GetById(id);
            if (ordem is null)
                return StandardResponse.Error("ORDEM DE SERVIÇO NÃO ENCONTRADA");

            if (!ordem.Atualizar(OrdemServicosMapper.ToEntity(dto)))
                return StandardResponse.Error("DADOS INVÁLIDOS", ordem.Notifications.Select(n => n.Message));

            if (!await ordemServicoRepository.Update(ordem))
                return StandardResponse.Error("NÃO FOI POSSÍVEL ATUALIZAR A ORDEM DE SERVIÇO");

            return StandardResponse.Ok("ORDEM DE SERVIÇO ATUALIZADA COM SUCESSO");
        }

        public async Task<IStandardResponse> Delete(int id)
        {
            var ordem = await ordemServicoRepository.GetById(id);
            if (ordem is null)
                return StandardResponse.Error("ORDEM DE SERVIÇO NÃO ENCONTRADA");

            // NÃO APAGA DO BANCO: MARCA COMO CANCELADA E INATIVA
            ordem.Cancelar();

            if (!await ordemServicoRepository.Update(ordem))
                return StandardResponse.Error("NÃO FOI POSSÍVEL CANCELAR A ORDEM DE SERVIÇO");

            return StandardResponse.Ok("ORDEM DE SERVIÇO CANCELADA COM SUCESSO");
        }
    }
}