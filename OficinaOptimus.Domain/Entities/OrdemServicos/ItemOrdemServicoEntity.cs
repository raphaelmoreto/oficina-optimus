using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.OrdemServicos
{
    // UM SERVIÇO DENTRO DA ORDEM. EXEMPLO: 2 x "Troca de Amortecedores"
    [Table("Itens_Ordem_Servicos")]
    public class ItemOrdemServicoEntity : BaseEntity<ItemOrdemServicoEntity>
    {
        public int Quantidade { get; private set; }

        // GUARDA O PREÇO DO DIA: SE O SERVIÇO FICAR MAIS CARO DEPOIS, ESTA ORDEM NÃO MUDA
        public decimal Valor_Unitario { get; private set; }

        public int Fk_Servico { get; private set; }

        public int Fk_OrdemServico { get; private set; }

        // NÃO É COLUNA DA TABELA: VEM DO "JOIN" COM "Servicos"
        [Write(false)]
        public string ServicoNome { get; private set; } = string.Empty;

        private ItemOrdemServicoEntity() { }

        public ItemOrdemServicoEntity(int quantidade, decimal valorUnitario, int fkServico)
        {
            SetQuantidade(quantidade);
            SetValorUnitario(valorUnitario);
            SetFkServico(fkServico);
        }

        public override bool Atualizar(ItemOrdemServicoEntity entidade)
        {
            SetQuantidade(entidade.Quantidade);
            SetValorUnitario(entidade.Valor_Unitario);
            SetFkServico(entidade.Fk_Servico);
            return Validar();
        }

        public void SetQuantidade(int quantidade) => Quantidade = quantidade;

        public void SetValorUnitario(decimal valorUnitario) => Valor_Unitario = Math.Round(valorUnitario, 2, MidpointRounding.AwayFromZero);

        public void SetFkServico(int fkServico) => Fk_Servico = fkServico;

        // O REPOSITORY CHAMA ESTE MÉTODO: O "Id" DA ORDEM SÓ EXISTE DEPOIS QUE ELA É INSERIDA
        public void SetFkOrdemServico(int fkOrdemServico) => Fk_OrdemServico = fkOrdemServico;

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsGreaterThan(Quantidade, 0, "Quantidade", "QUANTIDADE DO SERVIÇO DEVE SER MAIOR QUE ZERO")
                .IsGreaterThan(Valor_Unitario, 0.0m, "Valor unitário", "VALOR DO SERVIÇO DEVE SER MAIOR QUE ZERO")
                .IsGreaterThan(Fk_Servico, 0, "Serviço", "SERVIÇO NÃO DECLARADO")
            );

            return IsValid;
        }
    }
}