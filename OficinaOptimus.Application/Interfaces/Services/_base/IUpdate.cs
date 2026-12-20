using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services._base
{
    public interface IUpdate<T> where T : class
    {
        Task<IStandardResponse> Update(int id, T dto);
    }
}
