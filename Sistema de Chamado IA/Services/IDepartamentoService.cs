using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Services
{
    public interface IDepartamentoService
    {
        Task<List<Departamento>> ObterTodosAsync();
        Task<Departamento?> ObterPorIdAsync(int id);
        Task CriarAsync(Departamento departamento);
        Task AtualizarAsync(Departamento departamento);
        Task RemoverAsync(int id);
    }
}