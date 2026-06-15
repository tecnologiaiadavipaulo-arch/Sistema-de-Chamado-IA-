using SistemaChamadoIA.Models.Enums;

namespace SistemaChamadoIA.Models.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public int? DepartamentoId { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Navegação
        public Departamento? Departamento { get; set; }
        public ICollection<Chamado> ChamadosComoSolicitante { get; set; } = new List<Chamado>();
        public ICollection<Chamado> ChamadosComoAtendente { get; set; } = new List<Chamado>();
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}