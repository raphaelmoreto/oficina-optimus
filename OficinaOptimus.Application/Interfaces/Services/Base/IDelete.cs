using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Interfaces.Services.Base
{
    public interface IDelete
    {
        Task<IStandardResponse> Delete(int id);
    }
}
