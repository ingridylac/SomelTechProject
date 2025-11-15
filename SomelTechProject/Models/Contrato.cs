using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Contratos")]
    public class Contrato
    {
        [Key]
        public long ContratoId { get; set; }

        [Required]
        public long AssinaturaId { get; set; }

        public int Versao { get; set; } = 1;

        public DateTime DataAssinatura { get; set; } = DateTime.UtcNow;

        [StringLength(400)]
        public string? UrlArquivo { get; set; }

        public byte[]? HashAssinatura { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "VIGENTE"; // VIGENTE | RESCINDIDO | ARQUIVADO

        // Navegação
        public Assinatura? Assinatura { get; set; }
    }
}
