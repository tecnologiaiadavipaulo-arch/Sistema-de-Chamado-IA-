using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Services
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ObterTodosAsync();
        Task<Usuario?> ObterPorIdAsync(int id);
        Task CriarAsync(Usuario usuario);
        Task AtualizarAsync(Usuario usuario);
        Task RemoverAsync(int id);
    }
}