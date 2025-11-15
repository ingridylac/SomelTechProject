using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [NotMapped] // será mapeada como view via HasNoKey().ToView(...)
    public class VwStatusAssinaturas
    {
        public long AssinaturaId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Plano { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public byte DiaVencimento { get; set; }
    }
}
