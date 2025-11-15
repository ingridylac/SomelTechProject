namespace SomelTechProject.ViewModels
{
    public class AssinaturaCreateVM
    {
        // Escolha do cliente
        public bool UsarClienteExistente { get; set; } = true;
        public long? ClienteId { get; set; }  // quando usar cliente existente

        // Dados do novo cliente (quando UsarClienteExistente = false)
        public string? NovoClienteNome { get; set; }
        public char? NovoClienteTipoPessoa { get; set; } // 'F' ou 'J'
        public string? NovoClienteCpfCnpj { get; set; }
        public string? NovoClienteEmail { get; set; }
        public string? NovoClienteTelefone { get; set; }

        // Dados da assinatura
        public int PlanoId { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.UtcNow.Date;
        public byte DiaVencimento { get; set; } = 10;
        public byte StatusId { get; set; } = 1; // ATIVA
        public string? PersonalizacaoJson { get; set; }
    }
}
