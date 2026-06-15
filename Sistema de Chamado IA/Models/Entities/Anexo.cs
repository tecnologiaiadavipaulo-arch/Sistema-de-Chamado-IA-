namespace SistemaChamadoIA.Models.Entities
{
    public class Anexo
    {
        public int Id { get; set; }
        public int ChamadoId { get; set; }
        public string NomeArquivo { get; set; } = string.Empty;
        public string Caminho { get; set; } = string.Empty;
        public long Tamanho { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Navegação
        public Chamado? Chamado { get; set; }
    }
}