using OficinaOptimus.Domain.Entities.Usuarios;
using OficinaOptimus.Domain.Interfaces.Repositories.Base;

namespace OficinaOptimus.Domain.Interfaces.Repositories.Usuario
{
    public interface IUsuarioRepository : IDelete<UsuarioEntity>, IGetAll<UsuarioEntity>, IGetById<UsuarioEntity>, IInsert<UsuarioEntity>, IUpdate<UsuarioEntity>
    {
        Task<UsuarioEntity?> GetByLogin(string login);
    }
}