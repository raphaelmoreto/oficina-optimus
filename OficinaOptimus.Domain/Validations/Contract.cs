using System.Text.RegularExpressions;

namespace OficinaOptimus.Domain.Validations
{
    public class Contract
    {
        private static readonly Regex FormatoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private readonly List<Notification> notifications = [];

        public IReadOnlyCollection<Notification> Notifications => notifications;

        // SÓ PARA MANTER O MESMO ESTILO DO FLUNT: new Contract().Requires()...
        public Contract Requires() => this;

        // TODAS AS OUTRAS VALIDAÇÕES USAM ESTA: SE A CONDIÇÃO FOR FALSA, VIRA NOTIFICAÇÃO
        public Contract IsTrue(bool condicao, string propriedade, string mensagem)
        {
            if (!condicao)
                notifications.Add(new Notification(propriedade, mensagem));

            return this;
        }

        public Contract IsNotNullOrWhiteSpace(string? valor, string propriedade, string mensagem)
            => IsTrue(!string.IsNullOrWhiteSpace(valor), propriedade, mensagem);

        public Contract IsEmail(string? valor, string propriedade, string mensagem)
            => IsTrue(valor is not null && FormatoEmail.IsMatch(valor), propriedade, mensagem);

        // GENÉRICO: SERVE PARA int, decimal, DateTime... (QUALQUER TIPO QUE SAIBA SE COMPARAR)
        public Contract IsGreaterThan<T>(T valor, T comparar, string propriedade, string mensagem) where T : IComparable<T>
            => IsTrue(valor.CompareTo(comparar) > 0, propriedade, mensagem);

        public Contract AreNotEquals<T>(T valor, T comparar, string propriedade, string mensagem)
            => IsTrue(!EqualityComparer<T>.Default.Equals(valor, comparar), propriedade, mensagem);
    }
}