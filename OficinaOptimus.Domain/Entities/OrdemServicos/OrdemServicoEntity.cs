using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Enums.OrdemServicos;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.OrdemServicos
{
    [Table("Ordem_Servicos")]
    public class OrdemServicoEntity : BaseEntity<OrdemServicoEntity>
    {
        public string Problema_Relatado { get; private set; } = string.Empty;

        public string? Diagnostico_Mecanico { get; private set; } = string.Empty;

        public DateTime Data_Abertura {  get; private set; }

        public DateOnly Previsao_Conclusao { get; private set; }

        public decimal Valor_Total { get; private set; }

        public int Fk_Cliente { get; private set; }

        public int Fk_Veiculo { get; private set; }

        public eStatusOrdemServicos Fk_Status { get; private set; }

        public bool Ativo { get; private set; } = true;

        private OrdemServicoEntity() { }

        public OrdemServicoEntity(string problemaRelatado, string diagnostivoMecanico, decimal valorTotal, int fkCliente, int fkVeiculo, eStatusOrdemServicos fkStatus)
        {
            SetProblemaRelatado(problemaRelatado);
            SetDiagnosticoMecanico(diagnostivoMecanico);
            SetValorTotal(valorTotal);
            SetFkCliente(fkCliente);
            SetFkVeiculo(fkVeiculo);
            SetFkStatus();
        }

        public override bool Atualizar(OrdemServicoEntity entidade)
        {
            SetProblemaRelatado(entidade.Problema_Relatado);
            SetDiagnosticoMecanico(entidade.Diagnostico_Mecanico);
            SetValorTotal(entidade.Valor_Total);
            SetFkCliente(entidade.Fk_Cliente);
            SetFkVeiculo(entidade.Fk_Veiculo);
            AtualizarFkStatus(entidade.Fk_Status);
            return Validar();
        }

        public void SetProblemaRelatado(string problemaRelatado)
        {
            if (string.Equals(problemaRelatado, Problema_Relatado, StringComparison.OrdinalIgnoreCase))
                return;

            Problema_Relatado = problemaRelatado;
        }

        public void SetDiagnosticoMecanico(string? diagnostivoMecanico)
        {
            if (string.Equals(diagnostivoMecanico, Diagnostico_Mecanico, StringComparison.OrdinalIgnoreCase))
                return;

            Diagnostico_Mecanico = diagnostivoMecanico;
        }

        public void SetDataAbertura() => Data_Abertura = DateTime.Now;

        public void SetPrevisaoConclusao() => Previsao_Conclusao = DateOnly.FromDateTime(Data_Abertura.AddDays(5));
        
        public void SetValorTotal(decimal valorTotal)
        {
            //ToDo: VERIFICAR DEPOIS UMA LÓGICA PARA SOMAR OS SERVIÇOS
        }

        public void SetFkCliente(int fkCliente)
        {
            if (fkCliente <= 0 || fkCliente == Fk_Cliente)
                return;

            Fk_Cliente = fkCliente;
        }

        public void SetFkVeiculo(int fkVeiculo)
        {
            if (fkVeiculo <= 0 || fkVeiculo == Fk_Veiculo)
                return;

            Fk_Veiculo = fkVeiculo;
        }

        public void SetFkStatus() => Fk_Status = eStatusOrdemServicos.ABERTA;

        //ToDo: VERIFCIAR SE A LÓGICA ESTÁ CERTA DEPOIS
        public void AtualizarFkStatus(eStatusOrdemServicos fkStatus) => Fk_Status = fkStatus;

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        public override bool Validar()
        {
            Clear();

            //ToDo: VERIFICAR SE SOMENTE ESSES VALORES DEVEM SER OBRIGATÓRIOS
            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Problema_Relatado, "Problema relatado", "PROBLEMA RELATADO NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Valor_Total, 0.0m, "Valor total", "VALOR TOTAL DO LIVRO OBRIGATÓRIO")
                .IsGreaterThan(Fk_Cliente, 0, "Cliente", "CLIENTE NÃO DECLARADO")
                .IsGreaterThan(Fk_Veiculo, 0, "Veiculo", "VEICULO NÃO DECLARADO")
                .IsGreaterThan((int)Fk_Status, 0, "Status da ordem de serviço", "STATUS DA ORDEM DE SERVIÇO NÃO DECLARADO")
            );

            return IsValid;
        }
    }
}
