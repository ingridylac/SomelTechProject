using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Planos")]
    public class Plano
    {
        [Key]
        public int PlanoId { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public byte PlanTypeId { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal PrecoMensal { get; set; }

        public bool Ativo { get; set; } = true;

        [Required, StringLength(20)]
        public string StatusPlano { get; set; } = "ATIVO"; // ATIVO | DESATIVADO | ...

        public string? RegrasJson { get; set; }

        // Navegações
        public PlanType? PlanType { get; set; }
        public ICollection<PlanoFeature>? PlanoFeatures { get; set; }
        public ICollection<Assinatura>? Assinaturas { get; set; }
    }
}
