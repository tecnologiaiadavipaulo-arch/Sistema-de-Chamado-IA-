using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Models.Enums;
using SistemaChamadoIA.Repositories;

namespace SistemaChamadoIA.Services
{
    public class EmailReaderService : IEmailReaderService
    {
        private readonly IEmailProcessadoRepository _emailProcessadoRepository;
        private readonly IChamadoRepository _chamadoRepository;
        private readonly IConfiguracaoEmailRepository _configuracaoEmailRepository;
        private readonly ILogger<EmailReaderService> _logger;

        public EmailReaderService(
            IEmailProcessadoRepository emailProcessadoRepository,
            IChamadoRepository chamadoRepository,
            IConfiguracaoEmailRepository configuracaoEmailRepository,
            ILogger<EmailReaderService> logger)
        {
            _emailProcessadoRepository = emailProcessadoRepository;
            _chamadoRepository = chamadoRepository;
            _configuracaoEmailRepository = configuracaoEmailRepository;
            _logger = logger;
        }

        public async Task ProcessarEmailsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // Busca a configuração de e-mail ativa
                var config = await _configuracaoEmailRepository.ObterAtivaAsync();

                if (config == null)
                {
                    _logger.LogWarning("Nenhuma configuração de e-mail ativa encontrada.");
                    return;
                }

                using var client = new ImapClient();

                // Conecta ao servidor IMAP
                await client.ConnectAsync(
                    config.ServidorImap,
                    config.PortaImap,
                    config.UsaSsl,
                    cancellationToken
                );

                // Autentica com as credenciais configuradas
                await client.AuthenticateAsync(
                    config.Email,
                    config.SenhaCriptografada,
                    cancellationToken
                );

                // Abre a caixa de entrada
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken);

                // Busca apenas e-mails não lidos
                var uids = await inbox.SearchAsync(SearchQuery.NotSeen, cancellationToken);

                _logger.LogInformation("{Total} e-mail(s) não lido(s) encontrado(s).", uids.Count);

                foreach (var uid in uids)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    try
                    {
                        // Baixa a mensagem do servidor
                        var message = await inbox.GetMessageAsync(uid, cancellationToken);

                        var messageId = message.MessageId ?? uid.ToString();
                        var assunto = message.Subject ?? "(Sem assunto)";
                        var remetente = message.From.Mailboxes
                            .FirstOrDefault()?.Address ?? string.Empty;
                        var corpo = message.TextBody ?? message.HtmlBody ?? string.Empty;

                        // Verifica se o e-mail já foi processado
                        var jaProcessado = await _emailProcessadoRepository
                            .ExistsByMessageIdAsync(messageId);

                        if (jaProcessado)
                        {
                            _logger.LogInformation(
                                "E-mail já processado. MessageId: {MessageId}", messageId);
                            continue;
                        }

                        // Cria o chamado com os dados do e-mail
                        var chamado = new Chamado
                        {
                            Titulo = assunto,
                            Descricao = corpo,
                            Status = StatusChamado.Aberto,
                            Prioridade = PrioridadeChamado.Media,
                            Origem = OrigemChamado.Email,
                            EmailOrigem = remetente
                            // CriadoEm e AtualizadoEm já têm DateTime.Now na entidade
                        };

                        // AddAsync já chama SaveChangesAsync internamente
                        await _chamadoRepository.AddAsync(chamado);

                        _logger.LogInformation(
                            "Chamado #{ChamadoId} criado. Assunto: {Assunto}",
                            chamado.Id, assunto);

                        // Registra o e-mail como processado
                        var emailProcessado = new EmailProcessado
                        {
                            MessageId = messageId,
                            Assunto = assunto,
                            RemetenteEmail = remetente,
                            ProcessadoEm = DateTime.Now,
                            ChamadoId = chamado.Id
                        };

                        await _emailProcessadoRepository.AddAsync(emailProcessado);
                        await _emailProcessadoRepository.SaveAsync();

                        // Marca o e-mail como lido no servidor
                        await inbox.AddFlagsAsync(
                            uid, MessageFlags.Seen, true, cancellationToken);

                        _logger.LogInformation(
                            "E-mail marcado como lido. MessageId: {MessageId}", messageId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Erro ao processar e-mail UID {Uid}.", uid);
                    }
                }

                // Desconecta do servidor
                await client.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro geral ao processar e-mails.");
            }
        }
    }
}