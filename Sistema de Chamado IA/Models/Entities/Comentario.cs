using SistemaChamadoIA.Models.Enums;

namespace SistemaChamadoIA.Models.Entities
{
    public class Comentario
    {
        public int Id { get; set; }
        public int ChamadoId { get; set; }
        public int? UsuarioId { get; set; }
        public string Texto { get; set; } = string.Empty;
        public TipoComentario Tipo { get; set; } = TipoComentario.Comentario;
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Navegação
        public Chamado? Chamado { get; set; }
        public Usuario? Usuario { get; set; }
    }
}