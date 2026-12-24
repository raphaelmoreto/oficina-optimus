
namespace OficinaOptimus.Application.Dtos.Servicos
{
    public record ServicosInputDto
    (
        string Nome,
        decimal Preco
    );

    public record ServicosOutputDto
    (
        int Id,
        string Nome,
        decimal Preco
    );
}