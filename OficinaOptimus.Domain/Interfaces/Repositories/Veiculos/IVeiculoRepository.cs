using OficinaOptimus.Domain.Entities.Veiculos;
using OficinaOptimus.Domain.Interfaces.Repositories._base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Veiculos
{
    public interface IVeiculoRepository : IGetById<VeiculoEntity>, IInsert<VeiculoEntity>, IUpdate<VeiculoEntity>
    {
        // OS VEÍCULOS JÁ VÊM COM "ClienteNome", "Cor", "Marca" E "Modelo" PREENCHIDOS
        Task<(IEnumerable<VeiculoEntity> Itens, int Total)> GetPaginacao(string pesquisa, int pagina, int tamanhoPagina);

        Task<IEnumerable<(int Id, string Nome)>> GetCores();

        Task<IEnumerable<(int Id, string Nome)>> GetModelos();

        Task<bool> ExisteChassi(string chassi, int idIgnorar = 0);

        Task<bool> ExistePlaca(string placa, int idIgnorar = 0);
    }
}