
namespace OficinaOptimus.Application.Dtos.Veiculos
{
    public record VeiculosInputDto
    (
        string Chassi,
        int Ano_Fabricacao,
        string Placa,
        int Fk_Cliente,
        int Fk_Cor,
        int Fk_Modelo
    );

    public record VeiculosOutputDto
    (
        int Id,
        string Chassi,
        int Ano_Fabricacao,
        string Placa,
        int Fk_Cliente,
        int Fk_Cor,
        int Fk_Modelo,
        string ClienteNome,
        string Cor,
        string Marca,
        string Modelo
    );
}
