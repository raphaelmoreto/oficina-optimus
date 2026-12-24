using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Mapper.Servicos;
using OficinaOptimus.Application.Services._base;
using OficinaOptimus.Domain.Interfaces.Repositories.Servicos;

namespace OficinaOptimus.Application.Services.Servicos
{
    public class ServicoService : IServicoService
    {
        private readonly IServicoRepository servicoRepository;

        // USADO PARA A PAGINAÇÃO
        private const int TamanhoPagina = 16;

        public ServicoService(IServicoRepository servicoRepository)
        {
            this.servicoRepository = servicoRepository;
        }

        public async Task<IEnumerable<ServicosOutputDto>> GetAll()
        {
            return ServicosMapper.ToOutputDtoList(await servicoRepository.GetAll());
        }

        public async Task<PaginacaoDto<ServicosOutputDto>> GetPaginacao(string pesquisa, int pagina)
        {
            var (servicos, total) = await servicoRepository.GetPaginacao(pesquisa, pagina, TamanhoPagina);

            var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanhoPagina));

            // A PÁGINA DEIXOU DE EXISTIR (EX.: EXCLUIU O ÚNICO SERVIÇO DA ÚLTIMA): VOLTA PARA A ÚLTIMA QUE EXISTE
            if (pagina > totalPaginas)
                return await GetPaginacao(pesquisa, totalPaginas);

            return new PaginacaoDto<ServicosOutputDto>(ServicosMapper.ToOutputDtoList(servicos), pagina, totalPaginas, total);
        }

        public async Task<IStandardResponse> Insert(ServicosInputDto dto)
        {
            var servico = ServicosMapper.ToEntity(dto);
            if (!servico.Validar())
                return StandardResponse.Error("DADOS INVÁLIDOS", servico.Notifications.Select(n => n.Message));

            if (await servicoRepository.ExisteNome(servico.Nome))
                return StandardResponse.Error("JÁ EXISTE UM SERVIÇO COM ESSE NOME (PODE ESTAR INATIVO)");

            if (!await servicoRepository.Insert(servico))
                return StandardResponse.Error("NÃO FOI POSSÍVEL CADASTRAR O SERVIÇO");

            return StandardResponse.Ok("SERVIÇO CADASTRADO COM SUCESSO");
        }

        public async Task<IStandardResponse> Update(int id, ServicosInputDto dto)
        {
            var servico = await servicoRepository.GetById(id);
            if (servico is null)
                return StandardResponse.Error("SERVIÇO NÃO ENCONTRADO");

            if (!servico.Atualizar(ServicosMapper.ToEntity(dto)))
                return StandardResponse.Error("DADOS INVÁLIDOS", servico.Notifications.Select(n => n.Message));

            // "id" NO SEGUNDO PARÂMETRO: O PRÓPRIO SERVIÇO NÃO CONTA COMO DUPLICADO
            if (await servicoRepository.ExisteNome(servico.Nome, id))
                return StandardResponse.Error("JÁ EXISTE OUTRO SERVIÇO COM ESSE NOME (PODE ESTAR INATIVO)");

            if (!await servicoRepository.Update(servico))
                return StandardResponse.Error("NÃO FOI POSSÍVEL ATUALIZAR O SERVIÇO");

            return StandardResponse.Ok("SERVIÇO ATUALIZADO COM SUCESSO");
        }

        public async Task<IStandardResponse> Delete(int id)
        {
            var servico = await servicoRepository.GetById(id);
            if (servico is null)
                return StandardResponse.Error("SERVIÇO NÃO ENCONTRADO");

            // NÃO APAGA DO BANCO: SÓ MARCA COMO INATIVO
            servico.Desativar();

            if (!await servicoRepository.Update(servico))
                return StandardResponse.Error("NÃO FOI POSSÍVEL EXCLUIR O SERVIÇO");

            return StandardResponse.Ok("SERVIÇO EXCLUÍDO COM SUCESSO");
        }
    }
}