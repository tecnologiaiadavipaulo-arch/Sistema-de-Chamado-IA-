using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Repositories
{
    public interface IConfiguracaoEmailRepository
    {
        Task<List<ConfiguracaoEmail>> ObterTodosAsync();
        Task<ConfiguracaoEmail?> ObterPorIdAsync(int id);
        Task<ConfiguracaoEmail?> ObterAtivaAsync();

        Task AdicionarAsync(ConfiguracaoEmail entidade);
        void Atualizar(ConfiguracaoEmail entidade);
        void Remover(ConfiguracaoEmail entidade);

        Task SalvarAsync();
    }
}