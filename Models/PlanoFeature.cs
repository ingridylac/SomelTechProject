using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("PlanoFeatures")]
    public class PlanoFeature
    {
        public int PlanoId { get; set; }
        public int FeatureId { get; set; }

        // Navegações
        public Plano? Plano { get; set; }
        public Feature? Feature { get; set; }
    }
}
