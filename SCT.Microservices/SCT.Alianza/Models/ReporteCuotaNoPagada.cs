using System;

namespace SCT.Alianza.Models
{
    public class ReporteCuotaNoPagada
    {
        public string Socio { get; set; }
        public string Camion { get; set; }
        public string TipoCuota { get; set; }
        public int Anio { get; set; }
        public string Mes { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public int AlianzaCuotaId { get; set; }
        public int AlianzaSocioId { get; set; }
    }
}
