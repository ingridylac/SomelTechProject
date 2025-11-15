using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Faturas")]
    public class Fatura
    {
        [Key]
        public long FaturaId { get; set; }

        [Required]
        public long AssinaturaId { get; set; }

        [Required, StringLength(7)]
        public string Competencia { get; set; } = string.Empty; // AAAA-MM

        [Column(TypeName = "date")]
        public DateTime Vencimento { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Valor { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal MultaPercent { get; set; } = 2.00m;

        [Column(TypeName = "decimal(6,4)")]
        public decimal JurosAoDia { get; set; } = 0.0333m;

        [Column(TypeName = "decimal(12,2)")]
        public decimal Descontos { get; set; } = 0m;

        [Required]
        public byte StatusId { get; set; } // FK InvoiceStatus

        [StringLength(50)]
        public string? NossoNumero { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegações
        public Assinatura? Assinatura { get; set; }
        public InvoiceStatus? Status { get; set; }
        public ICollection<Pagamento>? Pagamentos { get; set; }
    }
}
