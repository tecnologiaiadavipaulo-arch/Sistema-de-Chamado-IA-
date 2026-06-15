using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public interface IEmailProcessadoRepository
    {
        Task<List<EmailProcessado>> GetAllAsync();
        Task<EmailProcessado?> GetByIdAsync(int id);
        Task<EmailProcessado?> GetByMessageIdAsync(string messageId);
        Task<bool> ExistsByMessageIdAsync(string messageId);

        Task AddAsync(EmailProcessado emailProcessado);
        Task UpdateAsync(EmailProcessado emailProcessado);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}