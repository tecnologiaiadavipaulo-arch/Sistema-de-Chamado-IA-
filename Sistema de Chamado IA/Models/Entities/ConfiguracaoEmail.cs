using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaChamadoIA.Models.Entities
{
    /// <summary>
    /// Configurações de acesso à caixa de e‑mail que será usada para
    /// receber chamados automaticamente.
    /// </summary>
    public class ConfiguracaoEmail
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Senha armazenada de forma criptografada.
        /// </summary>
        [Required]
        [StringLength(500)]
        public string SenhaCriptografada { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ServidorImap { get; set; } = string.Empty;

        [Required]
        [Range(1, 65535)]
        public int PortaImap { get; set; }

        /// <summary>
        /// Indica se a conexão deve usar SSL/TLS.
        /// </summary>
        public bool UsaSsl { get; set; } = true;

        /// <summary>
        /// Apenas uma configuração pode estar ativa ao mesmo tempo.
        /// </summary>
        public bool Ativo { get; set; } = true;

        public DateTime CriadoEm { get; set; } = DateTime.Now;

        public DateTime? AtualizadoEm { get; set; }
    }
}