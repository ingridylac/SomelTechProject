using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class FaturaFiltroVM
    {
        public string? Busca { get; set; }            // Nome do cliente ou competência
        public byte? StatusId { get; set; }           // ABERTA, PAGA, VENCIDA, CANCELADA
        [DataType(DataType.Date)]
        public DateTime? De { get; set; }             // vencimento inicial
        [DataType(DataType.Date)]
        public DateTime? Ate { get; set; }            // vencimento final
        public long? ClienteId { get; set; }          // filtro por cliente
    }
}
