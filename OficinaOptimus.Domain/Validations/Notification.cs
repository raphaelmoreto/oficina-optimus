
namespace OficinaOptimus.Domain.Validations
{
    public class Notification(string propriedade, string message)
    {
        public string Propriedade { get; } = propriedade;

        public string Message { get; } = message;
    }
}