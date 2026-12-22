using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.Clientes
{
    [Table("Clientes")]
    public class ClienteEntity : BaseEntity<ClienteEntity>
    {
        public string Nome { get; private set; } = string.Empty;

        public string Cnpj_Cpf { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string Telefone { get; private set; } = string.Empty;

        public bool Ativo { get; private set; } = true;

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
            // REMOVE A MÁSCARA (PONTO, BARRA, TRAÇO, ESPAÇO) E MANTÉM LETRAS E NÚMEROS
            // "12.ABC.345/01DE-35" VIRA "12ABC34501DE35" | "123.456.789-01" VIRA "12345678901"
            var limpo = new string((cnpj_cpf ?? string.Empty)
                .Where(char.IsAsciiLetterOrDigit)
                .ToArray())
                .ToUpperInvariant();

            if (string.Equals(limpo, Cnpj_Cpf, StringComparison.OrdinalIgnoreCase))
                return;

            Cnpj_Cpf = limpo;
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

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Nome, "Nome", "NOME DO CLIENTE É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Cnpj_Cpf, "Cnpj_Cpf", "CNPJ/CPF DO CLIENTE É OBRIGATÓRIO")
                .IsTrue(Cnpj_Cpf.Length == 11 || Cnpj_Cpf.Length == 14, "Cnpj_Cpf", "CPF DEVE TER 11 NÚMEROS E CNPJ 14 CARACTERES (OS 2 ÚLTIMOS NUMÉRICOS)")
                .IsNotNullOrWhiteSpace(Email, "Email", "EMAIL DO CLIENTE É OBRIGATÓRIO")
                .IsEmail(Email, "Email", "EMAIL DO CLIENTE É INVÁLIDO")
                .IsNotNullOrWhiteSpace(Telefone, "Telefone", "TELEFONE DO CLIENTE É OBRIGATÓRIO")
            );

            return IsValid;
        }
    }
}
