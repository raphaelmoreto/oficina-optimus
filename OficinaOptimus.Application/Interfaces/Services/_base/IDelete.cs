using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services._base
{
    public interface IDelete
    {
        Task<IStandardResponse> Delete(int id);
    }
}
