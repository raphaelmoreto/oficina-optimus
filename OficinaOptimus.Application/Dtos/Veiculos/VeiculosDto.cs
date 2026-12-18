using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        string Chassi,
        int Ano_Fabricacao,
        string Placa,
        string ClienteNome,
        string Cor,
        string Marca,
        string Modelo
    );
}
