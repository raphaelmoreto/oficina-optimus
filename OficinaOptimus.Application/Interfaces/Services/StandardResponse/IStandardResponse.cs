
namespace OficinaOptimus.Application.Interfaces.Services.StandardResponse
{
    public interface IStandardResponse
    {
        bool Success { get; }

        string Mensagem { get; }

        public List<string> Notificacoes { get; }
    }
}
