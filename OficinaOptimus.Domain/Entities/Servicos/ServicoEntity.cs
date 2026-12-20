using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.Servicos
{
    [Table("Servicos")]
    public class ServicoEntity : BaseEntity<ServicoEntity>
    {
        public string Nome { get; protected set; } = string.Empty;

        public decimal Preco { get; protected set; }

        private ServicoEntity() { }

        public ServicoEntity(string nome, decimal preco)
        {
            SetNome(nome);
            SetPreco(preco);
        }

        public override bool Atualizar(ServicoEntity servicos)
        {
            SetNome(servicos.Nome);
            SetPreco(servicos.Preco);
            return Validar();
        }

        public void SetNome(string nome)
        {
            if (string.Equals(nome, Nome, StringComparison.OrdinalIgnoreCase))
                return;

            Nome = nome.Trim().ToUpper() ?? string.Empty;
        }

        public void SetPreco(decimal preco)
        {
            if (preco == Preco)
                return;
        }

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Nome, "Nome", "NOME DO CLIENTE É OBRIGATÓRIO")
                .IsGreaterThan(Preco, 0.0m, "Preço", "PREÇO DO SERVIÇO É OBRIGATÓRIO")
            );

            return IsValid;
        }
    }
}
