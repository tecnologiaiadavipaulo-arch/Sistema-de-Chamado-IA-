using System.ComponentModel.DataAnnotations;

namespace SistemaChamadoIA.Models.Entities
{
    public class EmailProcessado
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string MessageId { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Assunto { get; set; }

        [StringLength(150)]
        public string? RemetenteEmail { get; set; }

        public DateTime ProcessadoEm { get; set; } = DateTime.Now;

        public int? ChamadoId { get; set; }

        public Chamado? Chamado { get; set; }
    }
}