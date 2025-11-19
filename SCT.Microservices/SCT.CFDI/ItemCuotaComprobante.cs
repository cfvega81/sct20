using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI
{
    public class ItemCuotaComprobante
    {
        public Cuota Cuota { get; set; }
        public CuotaPagadaDetalleSinComprobanteModel CuotaPagada { get; set; }
    }
}
