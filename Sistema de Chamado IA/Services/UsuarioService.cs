using SistemaChamadoIA.Models.Entities;
using SistemaChamadoIA.Repositories;

namespace SistemaChamadoIA.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<Usuario>> ObterTodosAsync()
        {
            return await _usuarioRepository.GetAllAsync();
        }

        public async Task<Usuario?> ObterPorIdAsync(int id)
        {
            return await _usuarioRepository.GetByIdAsync(id);
        }

        public async Task CriarAsync(Usuario usuario)
        {
            usuario.CriadoEm = DateTime.Now;
            await _usuarioRepository.AddAsync(usuario);
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task RemoverAsync(int id)
        {
            await _usuarioRepository.DeleteAsync(id);
        }
    }
}