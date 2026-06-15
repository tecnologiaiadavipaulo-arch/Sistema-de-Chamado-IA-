using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public class EmailProcessadoRepository : IEmailProcessadoRepository
    {
        private readonly AppDbContext _context;

        public EmailProcessadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmailProcessado>> GetAllAsync()
        {
            return await _context.EmailProcessados
                .Include(e => e.Chamado)
                .OrderByDescending(e => e.ProcessadoEm)
                .ToListAsync();
        }

        public async Task<EmailProcessado?> GetByIdAsync(int id)
        {
            return await _context.EmailProcessados
                .Include(e => e.Chamado)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmailProcessado?> GetByMessageIdAsync(string messageId)
        {
            return await _context.EmailProcessados
                .Include(e => e.Chamado)
                .FirstOrDefaultAsync(e => e.MessageId == messageId);
        }

        public async Task<bool> ExistsByMessageIdAsync(string messageId)
        {
            return await _context.EmailProcessados
                .AsNoTracking()
                .AnyAsync(e => e.MessageId == messageId);
        }

        public async Task AddAsync(EmailProcessado emailProcessado)
        {
            await _context.EmailProcessados.AddAsync(emailProcessado);
        }

        public async Task UpdateAsync(EmailProcessado emailProcessado)
        {
            _context.EmailProcessados.Update(emailProcessado);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var registro = await _context.EmailProcessados.FindAsync(id);
            if (registro != null)
            {
                _context.EmailProcessados.Remove(registro);
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}