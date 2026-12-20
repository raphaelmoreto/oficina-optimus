using OficinaOptimus.Domain.Entities.Usuarios;
using OficinaOptimus.Domain.Interfaces.Repositories._base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Usuarios
{
    public interface IUsuarioRepository : IDelete<UsuarioEntity>, IGetAll<UsuarioEntity>, IGetById<UsuarioEntity>, IInsert<UsuarioEntity>, IUpdate<UsuarioEntity>
    {
        Task<UsuarioEntity?> GetByLogin(string login);
    }
}