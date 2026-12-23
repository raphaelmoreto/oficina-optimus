using OficinaOptimus.Domain.Entities.Clientes;
using OficinaOptimus.Domain.Interfaces.Repositories._base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Clientes
{
    public interface IClienteRepository : IDelete<ClienteEntity>, IGetAll<ClienteEntity>, IGetById<ClienteEntity>, IInsert<ClienteEntity>, IUpdate<ClienteEntity>
    {
        // "idIgnorar": NA EDIÇÃO, O PRÓPRIO CLIENTE NÃO PODE CONTAR COMO "DUPLICADO"
        Task<bool> ExisteCnpjCpf(string cnpjCpf, int idIgnorar = 0);

        Task<bool> ExisteEmail(string email, int idIgnorar = 0);

        Task<(IEnumerable<ClienteEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina);

        // TRUE SE O CLIENTE TEM VEÍCULOS OU ORDENS DE SERVIÇO (NESSE CASO NÃO PODE SER EXCLUÍDO)
        Task<bool> PossuiVinculos(int id);
    }
}
