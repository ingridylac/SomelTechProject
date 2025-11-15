using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("SubscriptionStatus")]
    public class SubscriptionStatus
    {
        [Key]
        public byte StatusId { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; } = string.Empty; // ATIVA | SUSPENSA | CANCELADA
    }
}
