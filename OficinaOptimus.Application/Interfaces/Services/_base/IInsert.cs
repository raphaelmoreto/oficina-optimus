using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services._base
{
    public interface IInsert<T> where T : class
    {
        Task<IStandardResponse> Insert(T dto);
    }
}
