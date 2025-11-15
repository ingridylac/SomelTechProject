using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Notificacoes")]
    public class Notificacao
    {
        [Key]
        public long NotificacaoId { get; set; }

        [Required]
        public long ClienteId { get; set; }

        [Required, StringLength(20)]
        public string Tipo { get; set; } = "SISTEMA"; // SISTEMA | FINANCEIRO | SUPORTE

        [Required, StringLength(20)]
        public string Canal { get; set; } = "EMAIL"; // EMAIL | SMS | PUSH | WHATSAPP

        [Required, StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Corpo { get; set; } = string.Empty;

        public bool Lido { get; set; } = false;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? EnviadoEm { get; set; }

        // Navegação
        public Cliente? Cliente { get; set; }
    }
}
