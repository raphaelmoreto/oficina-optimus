using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services.Base
{
    public interface IInsert<T> where T : class
    {
        Task<IStandardResponse> Insert(T dto);
    }
}
