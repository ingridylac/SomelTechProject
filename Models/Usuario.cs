using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public long UsuarioId { get; set; }

        public long? ClienteId { get; set; }

        [Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public byte[] SenhaHash { get; set; } = Array.Empty<byte>();

        [Required, StringLength(20)]
        public string Perfil { get; set; } = "CLIENTE"; // CLIENTE | ADMIN | SUPORTE

        public bool Ativo { get; set; } = true;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegações
        public Cliente? Cliente { get; set; }
    }
}
