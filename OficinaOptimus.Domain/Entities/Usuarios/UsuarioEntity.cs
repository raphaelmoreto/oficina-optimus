using Dapper.Contrib.Extensions;
using Flunt.Notifications;
using Flunt.Validations;
using OficinaOptimus.Domain.Entities.Base;

namespace OficinaOptimus.Domain.Entities.Usuarios
{
    [Table("Usuarios")]
    public class UsuarioEntity : BaseEntity<UsuarioEntity>
    {
        public string Nome { get; private set; } = string.Empty;

        public string Login { get; private set; } = string.Empty;

        // NUNCA GUARDAMOS A SENHA, APENAS O "HASH" DELA (UMA VERSÃO EMBARALHADA QUE NÃO DÁ PARA DESFAZER)
        public string Senha_Hash { get; private set; } = string.Empty;

        public bool Ativo { get; private set; } = true;

        private UsuarioEntity() { }

        public UsuarioEntity(string nome, string login, string senhaHash)
        {
            SetNome(nome);
            SetLogin(login);
            SetSenhaHash(senhaHash);
        }

        public override bool Atualizar(UsuarioEntity usuario)
        {
            SetNome(usuario.Nome);
            SetLogin(usuario.Login);
            return Validar();
        }

        public void SetNome(string nome)
        {
            if (string.Equals(nome, Nome, StringComparison.OrdinalIgnoreCase))
                return;

            Nome = nome?.Trim().ToUpper() ?? string.Empty;
        }

        public void SetLogin(string login)
        {
            if (string.Equals(login, Login, StringComparison.OrdinalIgnoreCase))
                return;

            // LOGIN SEMPRE EM MINÚSCULO, ASSIM "Admin" E "admin" SÃO O MESMO USUÁRIO
            Login = login?.Trim().ToLower() ?? string.Empty;
        }

        public void SetSenhaHash(string senhaHash) => Senha_Hash = senhaHash ?? string.Empty;

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract<Notification>()
                .Requires()
                .IsNotNullOrWhiteSpace(Nome, "Nome", "NOME DO USUÁRIO É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Login, "Login", "LOGIN DO USUÁRIO É OBRIGATÓRIO")
                .IsNotNullOrWhiteSpace(Senha_Hash, "Senha", "SENHA DO USUÁRIO É OBRIGATÓRIA")
            );

            return IsValid;
        }
    }
}