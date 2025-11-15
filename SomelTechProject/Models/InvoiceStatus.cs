using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("InvoiceStatus")]
    public class InvoiceStatus
    {
        [Key]
        public byte StatusId { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; } = string.Empty; // ABERTA | PAGA | VENCIDA | CANCELADA
    }
}
