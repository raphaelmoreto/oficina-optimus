using Dapper.Contrib.Extensions;

namespace OficinaOptimus.Domain.Validations
{
    public abstract class Notifiable
    {
        private readonly List<Notification> notifications = [];

        // [Write(false)]: O DAPPER.CONTRIB IGNORA ESSAS PROPRIEDADES NO INSERT E NO UPDATE
        [Write(false)]
        public IReadOnlyCollection<Notification> Notifications => notifications;

        [Write(false)]
        public bool IsValid => notifications.Count == 0;

        public void AddNotification(string propriedade, string mensagem) => notifications.Add(new Notification(propriedade, mensagem));

        public void AddNotifications(Contract contrato) => notifications.AddRange(contrato.Notifications);

        public void Clear() => notifications.Clear();
    }
}