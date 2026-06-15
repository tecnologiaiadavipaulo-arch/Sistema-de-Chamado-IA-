using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public class ChamadoRepository : IChamadoRepository
    {
        private readonly AppDbContext _context;

        public ChamadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Chamado>> GetAllAsync()
        {
            return await _context.Chamados
                .Include(c => c.Departamento)
                .Include(c => c.Solicitante)
                .Include(c => c.Atendente)
                .OrderByDescending(c => c.CriadoEm)
                .ToListAsync();
        }

        public async Task<Chamado?> GetByIdAsync(int id)
        {
            return await _context.Chamados
                .Include(c => c.Departamento)
                .Include(c => c.Solicitante)
                .Include(c => c.Atendente)
                .Include(c => c.Comentarios)
                .Include(c => c.Anexos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Chamado chamado)
        {
            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Chamado chamado)
        {
            chamado.AtualizadoEm = DateTime.Now;
            _context.Chamados.Update(chamado);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado != null)
            {
                _context.Chamados.Remove(chamado);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Chamados.AnyAsync(c => c.Id == id);
        }
    }
}