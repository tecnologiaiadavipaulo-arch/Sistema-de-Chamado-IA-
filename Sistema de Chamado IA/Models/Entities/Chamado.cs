using SistemaChamadoIA.Models.Enums;

namespace SistemaChamadoIA.Models.Entities
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public StatusChamado Status { get; set; } = StatusChamado.Aberto;
        public PrioridadeChamado Prioridade { get; set; } = PrioridadeChamado.Media;
        public OrigemChamado Origem { get; set; } = OrigemChamado.Portal;
        public int DepartamentoId { get; set; }
        public int SolicitanteId { get; set; }
        public int? AtendenteId { get; set; }
        public string? EmailOrigem { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public DateTime AtualizadoEm { get; set; } = DateTime.Now;
        public DateTime? ResolvidoEm { get; set; }

        // Navegação
        public Departamento? Departamento { get; set; }
        public Usuario? Solicitante { get; set; }
        public Usuario? Atendente { get; set; }
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Anexo> Anexos { get; set; } = new List<Anexo>();
    }
}