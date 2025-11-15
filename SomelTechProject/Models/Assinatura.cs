using System;

namespace SomelTechProject.Models
{
    public class Assinatura
    {
        public long AssinaturaId { get; set; }

        public long ClienteId { get; set; }
        public int PlanoId { get; set; }
        public byte StatusId { get; set; }

        // Datas com DateTime (compatível com EF/SQL Server)
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

        public byte DiaVencimento { get; set; }
        public string? PersonalizacaoJson { get; set; }

        // Navegação
        public Cliente? Cliente { get; set; }
        public Plano? Plano { get; set; }
        public SubscriptionStatus? Status { get; set; }
    }
}
