using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturasPorCobrar
{
    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public decimal Total { get; set; }

    public decimal TotalPagado { get; set; }

    public decimal TotalRestante { get; set; }

    public int? ClienteId { get; set; }
}
}