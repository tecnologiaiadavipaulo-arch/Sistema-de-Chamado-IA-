using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public class ConfiguracaoEmailRepository : IConfiguracaoEmailRepository
    {
        private readonly AppDbContext _context;

        public ConfiguracaoEmailRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ConfiguracaoEmail>> ObterTodosAsync()
        {
            return await _context.ConfiguracoesEmail
                .AsNoTracking()
                .OrderByDescending(c => c.Ativo)
                .ThenByDescending(c => c.AtualizadoEm ?? c.CriadoEm)
                .ToListAsync();
        }

        public async Task<ConfiguracaoEmail?> ObterPorIdAsync(int id)
        {
            return await _context.ConfiguracoesEmail
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ConfiguracaoEmail?> ObterAtivaAsync()
        {
            return await _context.ConfiguracoesEmail
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Ativo);
        }

        public async Task AdicionarAsync(ConfiguracaoEmail entidade)
        {
            await _context.ConfiguracoesEmail.AddAsync(entidade);
        }

        public void Atualizar(ConfiguracaoEmail entidade)
        {
            _context.ConfiguracoesEmail.Update(entidade);
        }

        public void Remover(ConfiguracaoEmail entidade)
        {
            _context.ConfiguracoesEmail.Remove(entidade);
        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}