using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace M4_v2.Models
{
    public partial class Atendimento
    {
        public double? Id { get; set; }
        public double? PacienteId { get; set; }
        public double? TipoAtendimentoId { get; set; }
        public double? HospitalOrigemId { get; set; }
        public double? UnidadeDestinoId { get; set; }
        public DateTime? DataSolicitacao { get; set; }
        public DateTime? DataIncioTratamento { get; set; }
        public DateTime? DataTerminoTratamento { get; set; }
        public double? ResponsavelId { get; set; }
        public double? StatusClinicoId { get; set; }
        public double? CustoTratamento { get; set; }
        public double? CoberturasAdicionais { get; set; }
        public double? TaxasHospitalares { get; set; }
        public double? TransferenciaInterna { get; set; }
        public DateTime? DocsMedicosValidade { get; set; }
        public DateTime? PlanoSaudeValidade { get; set; }
        public string F17 { get; set; }
        public string F18 { get; set; }
    }
}
