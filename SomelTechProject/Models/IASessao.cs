using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("IASessoes")]
    public class IASessao
    {
        [Key]
        public long SessaoId { get; set; }

        [Required]
        public long ClienteId { get; set; }

        [Required, StringLength(20)]
        public string Origem { get; set; } = "SUPORTE"; // SUPORTE | FAQ | PORTAL

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegação
        public Cliente? Cliente { get; set; }
        public ICollection<IAMensagem>? Mensagens { get; set; }
    }
}
