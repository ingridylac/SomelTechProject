using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class ForgotPasswordVM
    {
        [Required, EmailAddress, StringLength(254)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;
    }
}
