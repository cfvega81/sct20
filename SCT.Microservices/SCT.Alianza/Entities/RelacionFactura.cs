using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class RelacionFactura
{
    public DateTime FechaFactura { get; set; }

    public string FolioFactura { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public decimal Total { get; set; }

    public string Estatus { get; set; } = null!;

    public string FacturaPagada { get; set; } = null!;

    public DateTime? FechaUltimoPago { get; set; }

    public decimal? TotalPagado { get; set; }

    public decimal? TotalPendiente { get; set; }

    public int? ClienteId { get; set; }
}
}