
namespace OficinaOptimus.Domain.Interfaces.Repositories._base
{
    public interface IDelete<T> where T : class
    {
        Task<bool> Delete(T entity);
    }
}
