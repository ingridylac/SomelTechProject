using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class EditProfileVM
    {
        public long ClienteId { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Nome completo")]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }
    }
}
