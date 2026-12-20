using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities._base
{
    /// <summary>
    ///"BaseEntity" É DO TIPO GENÉRICO QUE HERDA DE "Notifiable" UTILIZANDO "Notification" COMO TIPO DE NOTIFICAÇÃO E ESTABELECE UMA RESTRIÇÃO PARA QUE "T" SEJA OBRIGATORIAMENTE UMA CLASSE QUE HERDE DE "BaseEntity" UTILIZANDO O SEU PRÓPRIO TIPO
    /// </summary>
    public abstract class BaseEntity<T> : Notifiable where T : BaseEntity<T>
    {
        [Key]
        public int Id { get; protected set; }

        public abstract bool Atualizar(T entidade);

        public abstract bool Validar();
    }
}
