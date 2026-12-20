
namespace OficinaOptimus.Domain.Interfaces.Repositories._base
{
    public interface IGetById<T> where T : class
    {
        Task<T?> GetById(int id);
    }
}
