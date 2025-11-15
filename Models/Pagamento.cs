using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Pagamentos")]
    public class Pagamento
    {
        [Key]
        public long PagamentoId { get; set; }

        [Required]
        public long FaturaId { get; set; }

        public DateTime DataPagamento { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(12,2)")]
        public decimal ValorPago { get; set; }

        [Required, StringLength(20)]
        public string Metodo { get; set; } = "PIX"; // PIX | BOLETO | CARTAO | TED

        [StringLength(100)]
        public string? TransacaoId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "APROVADO"; // APROVADO | PENDENTE | FALHOU | ESTORNADO

        // Navegação
        public Fatura? Fatura { get; set; }
    }
}
