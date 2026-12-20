
namespace OficinaOptimus.Domain.Interfaces.Repositories._base
{
    public interface IInsert<T> where T : class
    {
        Task<bool> Insert(T entity);
    }
}
