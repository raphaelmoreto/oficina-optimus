
namespace OficinaOptimus.Domain.Interfaces.Repositories._base
{
    public interface IUpdate<T> where T : class
    {
        Task<bool> Update(T entity);
    }
}
