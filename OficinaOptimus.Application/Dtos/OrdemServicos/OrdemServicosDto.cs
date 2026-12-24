
namespace OficinaOptimus.Application.Dtos.OrdemServicos
{
    // SERVE PARA ENTRADA E SAÍDA: É UMA LINHA DA TABELA DE SERVIÇOS DO MODAL
    public record ItemOrdemServicosDto
    (
        int Fk_Servico,
        string ServicoNome,
        int Quantidade,
        decimal Valor_Unitario
    )
    {
        public decimal Subtotal => Quantidade * Valor_Unitario;
    }

    public record OrdemServicosInputDto
    (
        string Problema_Relatado,
        string? Diagnostico_Mecanico,
        int Fk_Cliente,
        int Fk_Veiculo,
        int Fk_Status,
        IEnumerable<ItemOrdemServicosDto> Itens
    );

    public record OrdemServicosOutputDto
    (
        int Id,
        string Problema_Relatado,
        string? Diagnostico_Mecanico,
        DateTime Data_Abertura,
        DateTime Previsao_Conclusao,
        decimal Valor_Total,
        int Fk_Cliente,
        int Fk_Veiculo,
        int Fk_Status,
        string ClienteNome,
        string Veiculo,
        string Status
    )
    {
        // USADO NA HOME: QUANTOS DIAS PASSARAM DA PREVISÃO
        public int DiasAtraso => (DateTime.Today - Previsao_Conclusao.Date).Days;
    }
}