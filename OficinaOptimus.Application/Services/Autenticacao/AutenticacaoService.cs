using OficinaOptimus.Application.Dtos.Usuarios;
using OficinaOptimus.Application.Interfaces.Services.Autenticacao;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Services._base;
using OficinaOptimus.Domain.Interfaces.Repositories.Usuarios;

namespace OficinaOptimus.Application.Services.Autenticacao
{
    public class AutenticacaoService : IAutenticacaoService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        // O DI ENTREGA O REPOSITÓRIO AQUI, PORQUE ELE ESTÁ REGISTRADO NO "DependecyInjection"
        public AutenticacaoService(IUsuarioRepository usuarioRepository) => _usuarioRepository = usuarioRepository;

        public async Task<IStandardResponse> Autenticar(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrEmpty(dto.Senha))
                return StandardResponse.Error("INFORME USUÁRIO E SENHA");

            var usuario = await _usuarioRepository.GetByLogin(dto.Login.Trim().ToLower());

            // MESMA MENSAGEM PARA "USUÁRIO NÃO EXISTE" E "SENHA ERRADA":
            // ASSIM QUEM ESTÁ TENTANDO INVADIR NÃO DESCOBRE QUAIS LOGINS EXISTEM
            // "Verify" PEGA A SENHA DIGITADA, GERA O HASH E COMPARA COM O DO BANCO
            if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha_Hash))
                return StandardResponse.Error("USUÁRIO OU SENHA INVÁLIDOS");

            if (!usuario.Ativo)
                return StandardResponse.Error("USUÁRIO INATIVO. PROCURE O ADMINISTRADOR");

            return StandardResponse.Ok($"BEM-VINDO, {usuario.Nome}");
        }
    }
}