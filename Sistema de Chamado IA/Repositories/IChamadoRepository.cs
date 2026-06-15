using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public interface IChamadoRepository
    {
        Task<List<Chamado>> GetAllAsync();
        Task<Chamado?> GetByIdAsync(int id);
        Task AddAsync(Chamado chamado);
        Task UpdateAsync(Chamado chamado);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}