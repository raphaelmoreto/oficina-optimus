
namespace OficinaOptimus.Domain.Interfaces.Repositories._base
{
    public interface IGetAll<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
    }
}
