using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("PlanTypes")]
    public class PlanType
    {
        [Key]
        public byte PlanTypeId { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; } = string.Empty; // EMPRESARIAL | RESIDENCIAL | MOVEL
    }
}
