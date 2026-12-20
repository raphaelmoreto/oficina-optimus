
namespace OficinaOptimus.Application.Dtos.Clientes
{
    public record ClienteInputDto
    (
        string Nome,
        string Cnpj_Cpf,
        string Email,
        string Telefone
    );

    public record ClienteOutputDto
    (
        int Id,
        string Nome,
        string Cnpj_Cpf,
        string Email,
        string Telefone
    );
}
