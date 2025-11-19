using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class ViajePago
{
    public int ViajePagoId { get; set; }

    public int ViajeId { get; set; }

    public int FacturaId { get; set; }

    public int? LiquidacionId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public int SocioId { get; set; }

    public int FacturaPagoId { get; set; }

    public DateTime FechaEmision { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Total { get; set; }

    public DateTime? FechaPago { get; set; }

    public string Autorizo { get; set; } = null!;

    public decimal PorcentajeAlianza { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public decimal PorcentajeIva { get; set; }

    public string Referencia { get; set; } = null!;

    public bool Pagado { get; set; }

    public string? ChequeFolio { get; set; }

    public bool EsCargo { get; set; }

    public bool TieneRetencion { get; set; }

    public int? NotaCreditoPagoId { get; set; }

    public decimal ImporteNc { get; set; }

}
}