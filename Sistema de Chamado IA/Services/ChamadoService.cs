using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Repositories;

namespace SistemaChamadoIA.Services
{
    public class ChamadoService : IChamadoService
    {
        private readonly IChamadoRepository _repository;

        public ChamadoService(IChamadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Chamado>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Chamado?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(Chamado chamado)
        {
            await _repository.AddAsync(chamado);
        }

        public async Task UpdateAsync(Chamado chamado)
        {
            await _repository.UpdateAsync(chamado);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }
    }
}