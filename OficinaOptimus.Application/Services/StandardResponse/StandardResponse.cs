using OficinaOptimus.Application.Interfaces.Services.StandardResponse;

namespace OficinaOptimus.Application.Services._base
{
    public class StandardResponse : IStandardResponse
    {
        public bool Success { get; private set; } = false;

        public string Mensagem { get; private set; } = string.Empty;

        public List<string> Notificacoes { get; private set; } = [];

        public static StandardResponse Error(string mensagem, IEnumerable<string>? notificacoes = null)
        {
            return new StandardResponse
            {
                Mensagem = mensagem,
                Notificacoes = notificacoes?.ToList() ?? []
            };
        }

        public static StandardResponse Ok(string mensagem)
        {
            return new StandardResponse
            {
                Success = true,
                Mensagem = mensagem
            };
        }
    }
}
