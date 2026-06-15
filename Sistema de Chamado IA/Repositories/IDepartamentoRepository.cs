using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public interface IDepartamentoRepository
    {
        Task<List<Departamento>> GetAllAsync();
        Task<Departamento?> GetByIdAsync(int id);
        Task AddAsync(Departamento departamento);
        Task UpdateAsync(Departamento departamento);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
