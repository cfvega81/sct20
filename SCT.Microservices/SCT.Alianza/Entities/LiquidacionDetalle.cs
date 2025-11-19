using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class LiquidacionDetalle
{
    public int LiquidacionDetalleId { get; set; }

    public int LiquidacionId { get; set; }

    public string LiquidacionFolio { get; set; } = null!;

    public string FacturaFolio { get; set; } = null!;

    public int NoViajes { get; set; }

    public decimal ProporcionPago { get; set; }

    public decimal ProporcionRestante { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Ivaretenido { get; set; }

    public decimal Total { get; set; }

    public decimal TotalPago { get; set; }

}
}