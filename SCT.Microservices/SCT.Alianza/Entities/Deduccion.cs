using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Deduccion
{
    public int DeduccionId { get; set; }

    public int? LiquidacionDetalleId { get; set; }

    public string Concepto { get; set; } = null!;

    public decimal Importe { get; set; }

}
}