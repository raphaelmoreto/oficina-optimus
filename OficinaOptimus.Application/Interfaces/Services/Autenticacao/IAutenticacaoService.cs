using OficinaOptimus.Application.Dtos.Usuarios;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services.Autenticacao
{
    public interface IAutenticacaoService
    {
        Task<IStandardResponse> Autenticar(LoginDto dto);
    }
}