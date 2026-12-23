
namespace OficinaOptimus.Application.Dtos._base
{
    // UMA PÁGINA DE RESULTADOS. É GENÉRICO (<T>) PARA SERVIR TAMBÉM PARA VEÍCULOS, SERVIÇOS...
    public record PaginacaoDto<T>
    (
        IEnumerable<T> Itens,
        int PaginaAtual,
        int TotalPaginas,
        int TotalItens
    );
}
