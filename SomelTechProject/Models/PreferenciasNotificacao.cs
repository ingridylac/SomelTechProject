using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("PreferenciasNotificacao")]
    public class PreferenciasNotificacao
    {
        [Key]
        public long ClienteId { get; set; }

        public string PreferenciasJson { get; set; } = "{\"email\":true,\"sms\":false}";

        // Navegação
        public Cliente? Cliente { get; set; }
    }
}
