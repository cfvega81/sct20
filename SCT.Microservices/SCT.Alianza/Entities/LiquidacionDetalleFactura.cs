using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class LiquidacionDetalleFactura
{
    public int LiquidacionDetalleFacturaId { get; set; }

    public int LiquidacionId { get; set; }

    public string LiquidacionFolio { get; set; } = null!;

    public string FacturaFolio { get; set; } = null!;

    public decimal SubTotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Ivaretenido { get; set; }

    public decimal Total { get; set; }

}
}