using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class ClienteCreateVM
    {
        // Cliente
        [Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required] // 'F' ou 'J'
        public char TipoPessoa { get; set; } = 'F';

        [Required, StringLength(20)]
        public string CpfCnpj { get; set; } = string.Empty;

        [EmailAddress, StringLength(254)]
        public string? Email { get; set; }

        [StringLength(30)]
        public string? Telefone { get; set; }

        public bool Status { get; set; } = true;

        // Endereço principal
        [Required, StringLength(200)]
        public string Logradouro { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Numero { get; set; }

        [StringLength(100)]
        public string? Bairro { get; set; }

        [Required, StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Required, StringLength(2)]
        public string UF { get; set; } = "SP";

        [Required, StringLength(20)]
        public string CEP { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Complemento { get; set; }

        [Required, StringLength(20)]
        public string TipoEndereco { get; set; } = "COBRANCA";
    }
}
