using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Repositories;

namespace SistemaChamadoIA.Services
{
    public class DepartamentoService : IDepartamentoService
    {
        private readonly IDepartamentoRepository _departamentoRepository;

        public DepartamentoService(IDepartamentoRepository departamentoRepository)
        {
            _departamentoRepository = departamentoRepository;
        }

        public async Task<List<Departamento>> ObterTodosAsync()
        {
            return await _departamentoRepository.GetAllAsync();
        }

        public async Task<Departamento?> ObterPorIdAsync(int id)
        {
            return await _departamentoRepository.GetByIdAsync(id);
        }

        public async Task CriarAsync(Departamento departamento)
        {
            // aqui futuramente podemos validar regras (nome duplicado, etc.)
            await _departamentoRepository.AddAsync(departamento);
        }

        public async Task AtualizarAsync(Departamento departamento)
        {
            await _departamentoRepository.UpdateAsync(departamento);
        }

        public async Task RemoverAsync(int id)
        {
            await _departamentoRepository.DeleteAsync(id);
        }
    }
}