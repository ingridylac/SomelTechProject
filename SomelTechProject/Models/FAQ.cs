using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("FAQ")]
    public class FAQ
    {
        [Key]
        public int FaqId { get; set; }

        [Required, StringLength(100)]
        public string Categoria { get; set; } = string.Empty;

        [Required, StringLength(400)]
        public string Pergunta { get; set; } = string.Empty;

        [Required]
        public string Resposta { get; set; } = string.Empty;

        public bool Ativa { get; set; } = true;

        public int Ordem { get; set; } = 0;
    }
}
