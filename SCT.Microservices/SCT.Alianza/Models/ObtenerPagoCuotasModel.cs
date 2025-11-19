using System;

namespace SCT.Alianza.Models
{
    public class ObtenerPagoCuotasModel
    {
        public int SocioId { get; set; }
        public int CuotaDetalleId { get; set; }
        public string RazonSocial { get; set; }
        public string Concepto { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime FechaCobro { get; set; }
    }
}
