using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class LoginVM
    {
        [Required, EmailAddress, StringLength(254)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Senha { get; set; } = string.Empty;

        [Display(Name = "Lembrar-me")]
        public bool LembrarMe { get; set; } = true;
    }
}
