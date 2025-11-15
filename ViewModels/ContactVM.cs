using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class ContactVM
    {
        [Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telefone { get; set; }

        [Required, StringLength(200)]
        public string Assunto { get; set; } = string.Empty;

        [Required]
        public string Mensagem { get; set; } = string.Empty;
    }
}
