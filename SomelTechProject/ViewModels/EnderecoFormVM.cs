using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.ViewModels
{
    public class EnderecoFormVM
    {
        public long? EnderecoId { get; set; }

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
        public string Tipo { get; set; } = "COBRANCA";
    }
}
