using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [NotMapped] // será mapeada como view via HasNoKey().ToView(...)
    public class VwFaturasEmAbertoPorCliente
    {
        public long ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public long FaturaId { get; set; }
        public string Competencia { get; set; } = string.Empty; // AAAA-MM
        public DateTime Vencimento { get; set; }
        public decimal Valor { get; set; }
        public decimal Descontos { get; set; }
    }
}
