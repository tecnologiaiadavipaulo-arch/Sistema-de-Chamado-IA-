namespace SistemaChamadoIA.Services
{
    public interface IEmailReaderService
    {
        Task ProcessarEmailsAsync(CancellationToken cancellationToken = default);
    }
}