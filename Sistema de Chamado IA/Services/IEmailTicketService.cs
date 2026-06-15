namespace SistemaChamadoIA.Services
{
    public interface IEmailTicketService
    {
        /// <summary>
        /// Testa a conexão IMAP com a configuração ativa.
        /// Retorna false silenciosamente se não houver configuração cadastrada.
        /// </summary>
        Task<bool> TestarConexaoAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retorna a quantidade de e-mails não lidos.
        /// Retorna 0 silenciosamente se não houver configuração cadastrada.
        /// </summary>
        Task<int> ObterQuantidadeNaoLidosAsync(CancellationToken cancellationToken = default);
    }
}