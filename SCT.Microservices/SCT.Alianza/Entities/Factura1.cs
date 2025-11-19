using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Factura1
{
    public string RazonSocial { get; set; } = null!;

    public string Folio { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string? Tipo { get; set; }

    public decimal Total { get; set; }

    public decimal Pagado { get; set; }

    public decimal Restante { get; set; }

    public string Estatus { get; set; } = null!;
}
}