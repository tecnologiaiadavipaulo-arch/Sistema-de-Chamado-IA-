namespace SistemaChamadoIA.Models.Entities
{
    public class Departamento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Navegação
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
    }
}