using Dapper.Contrib.Extensions;
using Flunt.Notifications;
using Flunt.Validations;
using OficinaOptimus.Domain.Entities.Base;

namespace OficinaOptimus.Domain.Entities.Clientes
{
    [Table("Clientes")]
    public class ClienteEntity : BaseEntity<ClienteEntity>
    {
        public string Nome { get; private set; } = string.Empty;

        public string Cnpj_Cpf { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string Telefone { get; private set; } = string.Empty;

        private ClienteEntity() { }

        public ClienteEntity(string nome, string cnpj_cpf, string email, string telefone)
        {
            SetNome(nome);
            SetCnpj_Cpf(cnpj_cpf);
            SetEmail(email);
            SetTelefone(telefone);
        }

        public override bool Atualizar(ClienteEntity cliente)
        {
            SetNome(cliente.Nome);
            SetCnpj_Cpf(cliente.Cnpj_Cpf);
            SetEmail(cliente.Email);
            SetTelefone(cliente.Telefone);
            return Validar();
        }

        public void SetNome(string nome)
        {
            // O "StringComparison.OrdinalIgnoreCase" IGNORA DIFERENÇAS ENTRE LETRAS MAIÚSCULAS E MINÚSCULAS EVITANDO CONVERSÕES DESNECESSÁRIAS
            if (string.Equals(nome, Nome, StringComparison.OrdinalIgnoreCase))
                return;

            Nome = nome?.Trim().ToUpper() ?? string.Empty;
        }

        public void SetCnpj_Cpf(string cnpj_cpf)
        {
            if (string.Equals(cnpj_cpf, Cnpj_Cpf, StringComparison.OrdinalIgnoreCase))
                return;

            Cnpj_Cpf = cnpj_cpf?.Trim().ToUpper() ?? string.Empty;
        }

        public void SetEmail(string email)
        {
            if (string.Equals(email, Email, StringComparison.OrdinalIgnoreCase))
                return;

            Email = email?.Trim().ToLower() ?? string.Empty;
        }

        public void SetTelefone(string telefone)
        {
            if (string.Equals(telefone, Telefone, StringComparison.OrdinalIgnoreCase))
                return;

            Telefone = telefone?.Trim().ToLower() ?? string.Empty;
        }

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract<Notification>()
                .Requires()
                .IsNotNullOrWhiteSpace(Nome, "Nome", "NOME DO CLIENTE É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Cnpj_Cpf, "Cnpj_Cpf", "CNPJ/CPF DO CLIENTE É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Email, "Email", "EMAIL DO CLIENTE É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Telefone, "Telefone", "TELEFONE DO CLIENTE É OBRIGATÓRIO")
            );

            return IsValid;
        }
    }
}
