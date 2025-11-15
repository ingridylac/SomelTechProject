using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class RegisterVM
    {
        // Dados pessoais
        [Required, StringLength(150)]
        [Display(Name = "Nome completo / Razão social")]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [Display(Name = "CPF/CNPJ")]
        public string CpfCnpj { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [Required]
        [Display(Name = "Tipo de pessoa")]
        public char TipoPessoa { get; set; } = 'F'; // F | J

        [Display(Name = "Sexo")]
        public char? Sexo { get; set; } // M | F | O

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        [Display(Name = "Senha")]
        public string Senha { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(Senha))]
        [Display(Name = "Confirmar senha")]
        public string ConfirmarSenha { get; set; } = string.Empty;

        // Endereço principal (cobrança)
        [Required, StringLength(20)]
        [Display(Name = "CEP")]
        public string CEP { get; set; } = string.Empty;

        [Required, StringLength(200)]
        [Display(Name = "Logradouro")]
        public string Logradouro { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Número")]
        public string? Numero { get; set; }

        [StringLength(100)]
        [Display(Name = "Bairro")]
        public string? Bairro { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Cidade")]
        public string Cidade { get; set; } = string.Empty;

        [Required, StringLength(2)]
        [Display(Name = "UF")]
        public string UF { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Complemento")]
        public string? Complemento { get; set; }
    }
}
