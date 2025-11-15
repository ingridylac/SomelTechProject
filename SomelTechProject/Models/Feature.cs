using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Features")]
    public class Feature
    {
        [Key]
        public int FeatureId { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(400)]
        public string? Descricao { get; set; }
    }
}
