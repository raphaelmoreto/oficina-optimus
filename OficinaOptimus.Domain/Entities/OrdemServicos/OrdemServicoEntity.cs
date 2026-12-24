using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Enums.OrdemServicos;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.OrdemServicos
{
    [Table("Ordem_Servicos")]
    public class OrdemServicoEntity : BaseEntity<OrdemServicoEntity>
    {
        private readonly List<ItemOrdemServicoEntity> itens = [];

        public string Problema_Relatado { get; private set; } = string.Empty;

        public string? Diagnostico_Mecanico { get; private set; }

        public DateTime Data_Abertura { get; private set; }

        // "DateTime" E NÃO "DateOnly": A VERSÃO DO DAPPER DESTE PROJETO NÃO SABE GRAVAR "DateOnly"
        public DateTime Previsao_Conclusao { get; private set; }

        public decimal Valor_Total { get; private set; }

        public int Fk_Cliente { get; private set; }

        public int Fk_Veiculo { get; private set; }

        public eStatusOrdemServicos Fk_Status { get; private set; }

        public bool Ativo { get; private set; } = true;

        /*---------------------------------------------------------------------------------------------------------------------------------------*/

        // FICAM EM OUTRA TABELA ("Itens_Ordem_Servicos"). QUEM GRAVA É O "OrdemServicoRepository"
        [Write(false)]
        public IReadOnlyCollection<ItemOrdemServicoEntity> Itens => itens;

        // NÃO SÃO COLUNAS DA TABELA "Ordem_Servicos": VÊM DO "JOIN" E SÓ SERVEM PARA MOSTRAR NA TELA
        [Write(false)]
        public string ClienteNome { get; private set; } = string.Empty;

        [Write(false)]
        public string Veiculo { get; private set; } = string.Empty;

        [Write(false)]
        public string Status { get; private set; } = string.Empty;

        /*---------------------------------------------------------------------------------------------------------------------------------------*/

        private OrdemServicoEntity() { }

        public OrdemServicoEntity(string problemaRelatado, string? diagnosticoMecanico, int fkCliente, int fkVeiculo, eStatusOrdemServicos fkStatus, IEnumerable<ItemOrdemServicoEntity> itens)
        {
            SetProblemaRelatado(problemaRelatado);
            SetDiagnosticoMecanico(diagnosticoMecanico);
            SetDataAbertura();
            SetPrevisaoConclusao();
            SetFkCliente(fkCliente);
            SetFkVeiculo(fkVeiculo);
            AtualizarFkStatus(fkStatus);
            SetItens(itens);
        }

        // AS DATAS NÃO ENTRAM AQUI: ALTERAR A ORDEM NÃO MUDA O DIA EM QUE ELA FOI ABERTA
        public override bool Atualizar(OrdemServicoEntity entidade)
        {
            SetProblemaRelatado(entidade.Problema_Relatado);
            SetDiagnosticoMecanico(entidade.Diagnostico_Mecanico);
            SetFkCliente(entidade.Fk_Cliente);
            SetFkVeiculo(entidade.Fk_Veiculo);
            AtualizarFkStatus(entidade.Fk_Status);
            SetItens(entidade.Itens);
            return Validar();
        }

        public void SetProblemaRelatado(string problemaRelatado) => Problema_Relatado = problemaRelatado?.Trim() ?? string.Empty;

        // O DIAGNÓSTICO É OPCIONAL: VAZIO VIRA "null" NO BANCO
        public void SetDiagnosticoMecanico(string? diagnosticoMecanico)
            => Diagnostico_Mecanico = string.IsNullOrWhiteSpace(diagnosticoMecanico) ? null : diagnosticoMecanico.Trim();

        public void SetDataAbertura() => Data_Abertura = DateTime.Now;

        public void SetPrevisaoConclusao() => Previsao_Conclusao = Data_Abertura.Date.AddDays(5);

        // TROCA A LISTA INTEIRA E JÁ SOMA O TOTAL. ASSIM O "Valor_Total" NUNCA FICA DIFERENTE DOS SERVIÇOS
        public void SetItens(IEnumerable<ItemOrdemServicoEntity> novosItens)
        {
            // "ToList()" ANTES DO "Clear()": SE VIER A PRÓPRIA LISTA, ELA NÃO SE PERDE
            var lista = novosItens.ToList();

            itens.Clear();
            itens.AddRange(lista);
            Valor_Total = itens.Sum(i => i.Quantidade * i.Valor_Unitario);
        }

        public void SetFkCliente(int fkCliente) => Fk_Cliente = fkCliente;

        public void SetFkVeiculo(int fkVeiculo) => Fk_Veiculo = fkVeiculo;

        public void SetFkStatus() => Fk_Status = eStatusOrdemServicos.ABERTA;

        public void AtualizarFkStatus(eStatusOrdemServicos fkStatus) => Fk_Status = fkStatus;

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        // NO BANCO, TODA ORDEM CANCELADA TAMBÉM ESTÁ INATIVA. ESTE MÉTODO FAZ AS DUAS COISAS JUNTAS
        public void Cancelar()
        {
            AtualizarFkStatus(eStatusOrdemServicos.CANCELADA);
            Desativar();
        }

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Problema_Relatado, "Problema relatado", "PROBLEMA RELATADO NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Fk_Cliente, 0, "Cliente", "CLIENTE NÃO DECLARADO")
                .IsGreaterThan(Fk_Veiculo, 0, "Veiculo", "VEICULO NÃO DECLARADO")
                .IsTrue(Enum.IsDefined(Fk_Status), "Status da ordem de serviço", "STATUS DA ORDEM DE SERVIÇO NÃO DECLARADO")
                // A ORDEM PODE SER ABERTA SEM SERVIÇOS (AINDA NÃO HÁ DIAGNÓSTICO), MAS NÃO PODE SER CONCLUÍDA SEM ELES
                .IsTrue(Fk_Status != eStatusOrdemServicos.CONCLUIDA || itens.Count > 0, "Serviços", "PARA CONCLUIR, ADICIONE PELO MENOS UM SERVIÇO")
                .IsTrue(itens.All(i => i.Validar()), "Serviços", "HÁ SERVIÇO COM QUANTIDADE OU VALOR INVÁLIDO")
            );

            return IsValid;
        }
    }
}