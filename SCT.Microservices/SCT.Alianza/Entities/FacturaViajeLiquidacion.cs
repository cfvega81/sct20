using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaViajeLiquidacion
{
    public int FacturaId { get; set; }

    public int SocioId { get; set; }

    public int ViajeId { get; set; }

    public int? FacturaPagoId { get; set; }

    public int? ViajePagoId { get; set; }

    public int? LiquidacionId { get; set; }

    public int? ChequeId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public string? Liquidacion { get; set; }

    public string? Cheque { get; set; }

    public DateTime FechaFactura { get; set; }

    public decimal TotalRestante { get; set; }

    public decimal TotalPagado { get; set; }

    public decimal TotalFactura { get; set; }

    public bool FacturaPagada { get; set; }

    public decimal? CantidadCobrada { get; set; }

    public DateTime? FechaPago { get; set; }

    public decimal TotalViaje { get; set; }

    public decimal Saldo { get; set; }

    public decimal Liquidado { get; set; }

    public string RazonSocial { get; set; } = null!;

    public decimal? TotalPagoViaje { get; set; }
}
}