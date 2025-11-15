using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("IAMensagens")]
    public class IAMensagem
    {
        [Key]
        public long MensagemId { get; set; }

        [Required]
        public long SessaoId { get; set; }

        [Required, StringLength(10)]
        public string Papel { get; set; } = "USER"; // USER | ASSISTANT | SYSTEM

        [Required]
        public string Conteudo { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegação
        public IASessao? Sessao { get; set; }
    }
}
