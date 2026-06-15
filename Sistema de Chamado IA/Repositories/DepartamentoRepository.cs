using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Data;
using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public class DepartamentoRepository : IDepartamentoRepository
    {
        private readonly AppDbContext _context;

        public DepartamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Departamento>> GetAllAsync()
        {
            return await _context.Departamentos
                .OrderBy(d => d.Nome)
                .ToListAsync();
        }

        public async Task<Departamento?> GetByIdAsync(int id)
        {
            return await _context.Departamentos
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Departamento departamento)
        {
            await _context.Departamentos.AddAsync(departamento);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Departamento departamento)
        {
            _context.Departamentos.Update(departamento);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var dep = await _context.Departamentos.FindAsync(id);
            if (dep != null)
            {
                _context.Departamentos.Remove(dep);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Departamentos.AnyAsync(d => d.Id == id);
        }
    }
}