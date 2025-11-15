using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SomelTechProject.Models
{
    public class Cliente
    {
        public long ClienteId { get; set; }

        [Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        /// <summary>F = Pessoa Física | J = Pessoa Jurídica</summary>
        [Required]
        public char TipoPessoa { get; set; } = 'F';

        [Required, StringLength(20)]
        public string CpfCnpj { get; set; } = string.Empty;

        [EmailAddress, StringLength(254)]
        public string? Email { get; set; }

        [StringLength(30)]
        public string? Telefone { get; set; }

        /// <summary>M = Masculino | F = Feminino | O = Outro</summary>
        public char? Sexo { get; set; }

        public bool Status { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public ICollection<Endereco>? Enderecos { get; set; }

        // >>> Coleção exigida pelo mapeamento <<<
        public ICollection<Assinatura> Assinaturas { get; set; } = new List<Assinatura>();
    }
}
