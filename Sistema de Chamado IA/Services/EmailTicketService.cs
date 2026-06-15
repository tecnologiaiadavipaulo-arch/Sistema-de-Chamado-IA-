using MailKit.Net.Imap;
using MailKit.Search;
using Microsoft.AspNetCore.DataProtection;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Repositories;

namespace SistemaChamadoIA.Services
{
    public class EmailTicketService : IEmailTicketService
    {
        private readonly IConfiguracaoEmailRepository _configuracaoEmailRepository;
        private readonly IDataProtector _protector;
        private readonly ILogger<EmailTicketService> _logger;

        public EmailTicketService(
            IConfiguracaoEmailRepository configuracaoEmailRepository,
            IDataProtectionProvider dataProtectionProvider,
            ILogger<EmailTicketService> logger)
        {
            _configuracaoEmailRepository = configuracaoEmailRepository;
            _protector = dataProtectionProvider.CreateProtector("SistemaChamadoIA.ConfiguracaoEmail");
            _logger = logger;
        }

        public async Task<bool> TestarConexaoAsync(CancellationToken cancellationToken = default)
        {
            // Se não houver configuração, ignora silenciosamente
            var configuracao = await ObterConfiguracaoAsync();
            if (configuracao == null)
            {
                _logger.LogInformation("Nenhuma configuração de e-mail encontrada. Teste de conexão ignorado.");
                return false;
            }

            try
            {
                using var client = new ImapClient();

                await client.ConnectAsync(
                    configuracao.ServidorImap,
                    configuracao.PortaImap,
                    configuracao.UsaSsl,
                    cancellationToken);

                var senha = _protector.Unprotect(configuracao.SenhaCriptografada);

                await client.AuthenticateAsync(
                    configuracao.Email,
                    senha,
                    cancellationToken);

                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Conexão IMAP testada com sucesso para {Email}.", configuracao.Email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao testar conexão IMAP para {Email}.", configuracao.Email);
                return false;
            }
        }

        public async Task<int> ObterQuantidadeNaoLidosAsync(CancellationToken cancellationToken = default)
        {
            // Se não houver configuração, ignora silenciosamente
            var configuracao = await ObterConfiguracaoAsync();
            if (configuracao == null)
            {
                _logger.LogInformation("Nenhuma configuração de e-mail encontrada. Leitura de e-mails ignorada.");
                return 0;
            }

            try
            {
                using var client = new ImapClient();

                await client.ConnectAsync(
                    configuracao.ServidorImap,
                    configuracao.PortaImap,
                    configuracao.UsaSsl,
                    cancellationToken);

                var senha = _protector.Unprotect(configuracao.SenhaCriptografada);

                await client.AuthenticateAsync(
                    configuracao.Email,
                    senha,
                    cancellationToken);

                var inbox = client.Inbox;
                await inbox.OpenAsync(MailKit.FolderAccess.ReadOnly, cancellationToken);

                var naoLidos = await inbox.SearchAsync(SearchQuery.NotSeen, cancellationToken);

                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("{Quantidade} e-mail(s) não lido(s) encontrado(s).", naoLidos.Count);
                return naoLidos.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter e-mails não lidos para {Email}.", configuracao.Email);
                return 0;
            }
        }

        /// <summary>
        /// Obtém a configuração de e-mail do banco.
        /// Retorna null se não houver nenhuma cadastrada.
        /// </summary>
        private async Task<ConfiguracaoEmail?> ObterConfiguracaoAsync()
        {
            return await _configuracaoEmailRepository.ObterAtivaAsync();
        }
    }
}