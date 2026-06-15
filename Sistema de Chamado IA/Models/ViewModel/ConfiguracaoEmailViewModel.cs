using System.ComponentModel.DataAnnotations;

namespace SistemaChamadoIA.Models.ViewModel 
{
    public class ConfiguracaoEmailViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(150)]
        [DataType(DataType.Password)]
        public string? Senha { get; set; }

        [Required(ErrorMessage = "Informe o servidor IMAP.")]
        [StringLength(200)]
        public string ServidorImap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a porta IMAP.")]
        [Range(1, 65535, ErrorMessage = "Porta inválida.")]
        public int PortaImap { get; set; }

        public bool UsaSsl { get; set; } = true;

        public bool Ativo { get; set; } = true;
    }
}