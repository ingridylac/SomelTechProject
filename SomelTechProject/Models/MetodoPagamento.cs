using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("MetodosPagamento")]
    public class MetodoPagamento
    {
        [Key]
        public long MetodoId { get; set; }

        [Required]
        public long ClienteId { get; set; }

        [Required, StringLength(20)]
        public string Tipo { get; set; } = "PIX"; // PIX | CARTAO | BOLETO

        [StringLength(50)]
        public string? Apelido { get; set; }

        public string DadosJson { get; set; } = "{}";

        // Navegação
        public Cliente? Cliente { get; set; }
    }
}
