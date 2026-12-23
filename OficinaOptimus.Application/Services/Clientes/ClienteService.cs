using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Mapper.Clientes;
using OficinaOptimus.Application.Services._base;
using OficinaOptimus.Domain.Interfaces.Repositories.Clientes;

namespace OficinaOptimus.Application.Services.Clientes
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository clienteRepository;

        // USADO PARA A PAGINAÇÃO
        private const int TamanhoPagina = 16;

        public ClienteService(IClienteRepository clienteRepository)
        {
            this.clienteRepository = clienteRepository;
        }

        public async Task<IStandardResponse> Delete(int id)
        {
            var cliente = await clienteRepository.GetById(id);
            if (cliente is null)
                return StandardResponse.Error("CLIENTE NÃO ENCONTRADO");

            cliente.Desativar();

            if (!await clienteRepository.Update(cliente))
                return StandardResponse.Error("NÃO FOI POSSÍVEL EXCLUIR O CLIENTE");

            return StandardResponse.Ok("CLIENTE EXCLUÍDO COM SUCESSO");
        }

        public async Task<IEnumerable<ClienteOutputDto>> GetAll()
        {
            var clientes = await this.clienteRepository.GetAll();
            return ClientesMapper.ToOutputDtoList(clientes);
        }

        public async Task<PaginacaoDto<ClienteOutputDto>> GetPaginacao(string pesquisa, int pagina)
        {
            var (clientes, total) = await clienteRepository.GetPaginacao(pesquisa, pagina, TamanhoPagina);

            // "Ceiling" ARREDONDA PARA CIMA: 17 CLIENTES / 16 = 1,06 --> 2 PÁGINAS
            var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanhoPagina));

            // A PÁGINA DEIXOU DE EXISTIR (EX.: EXCLUIU O ÚNICO CLIENTE DA ÚLTIMA): VOLTA PARA A ÚLTIMA QUE EXISTE
            if (pagina > totalPaginas)
                return await GetPaginacao(pesquisa, totalPaginas);

            return new PaginacaoDto<ClienteOutputDto>(ClientesMapper.ToOutputDtoList(clientes), pagina, totalPaginas, total);
        }

        public async Task<IStandardResponse> Insert(ClienteInputDto dto)
        {
            var cliente = ClientesMapper.ToEntity(dto);
            if (!cliente.Validar())
                return StandardResponse.Error("ERRO DE VALIDAÇÃO", cliente.Notifications.Select(x => x.Message));

            if (await clienteRepository.ExisteCnpjCpf(cliente.Cnpj_Cpf))
                return StandardResponse.Error("JÁ EXISTE UM CLIENTE COM ESSE CNPJ/CPF");

            if (await clienteRepository.ExisteEmail(cliente.Email))
                return StandardResponse.Error("JÁ EXISTE UM CLIENTE COM ESSE EMAIL");

            if (!await clienteRepository.Insert(cliente))
                return StandardResponse.Error("NÃO FOI POSSÍVEL CADASTRAR O CLIENTE");

            return StandardResponse.Ok("CLIENTE INSERIDO COM SUCESSO");
        }

        public async Task<IStandardResponse> Update(int id, ClienteInputDto dto)
        {
            var cliente = await clienteRepository.GetById(id);
            if (cliente is null)
                return StandardResponse.Error("CLIENTE NÃO ENCONTRADO");

            // O MAPPER CRIA UMA ENTIDADE "TEMPORÁRIA" COM OS DADOS NOVOS
            // O "Atualizar" COPIA ESSES DADOS PARA O CLIENTE DO BANCO E JÁ VALIDA
            if (!cliente.Atualizar(ClientesMapper.ToEntity(dto)))
                return StandardResponse.Error("DADOS INVÁLIDOS", cliente.Notifications.Select(n => n.Message));

            // "id" NO SEGUNDO PARÂMETRO: O PRÓPRIO CLIENTE NÃO CONTA COMO DUPLICADO
            if (await clienteRepository.ExisteCnpjCpf(cliente.Cnpj_Cpf, id))
                return StandardResponse.Error("JÁ EXISTE OUTRO CLIENTE COM ESSE CNPJ/CPF");

            if (await clienteRepository.ExisteEmail(cliente.Email, id))
                return StandardResponse.Error("JÁ EXISTE OUTRO CLIENTE COM ESSE EMAIL");

            if (!await clienteRepository.Update(cliente))
                return StandardResponse.Error("NÃO FOI POSSÍVEL ATUALIZAR O CLIENTE");

            return StandardResponse.Ok("CLIENTE ATUALIZADO COM SUCESSO");
        }
    }
}
