namespace OficinaOptimus.Domain.Enums.OrdemServicos
{
    public enum eStatusOrdemServicos
    {
        ABERTA = 1,
        AGUARDANDO_DIAGNOSTICO = 2,
        EM_DIAGNOSTICO = 3,
        AGUARDANDO_APROVACAO = 4,
        AGUARDANDO_PECAS = 5,
        EM_EXECUCAO = 6,
        CONCLUIDA = 7,
        CANCELADA = 8
    }
}
