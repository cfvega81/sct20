using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaPago
{
    public int FacturaPagoId { get; set; }

    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public decimal Cantidad { get; set; }

    public string Referencia { get; set; } = null!;

    public int? ComprobanteId { get; set; }

    public int NumParcialidad { get; set; }

    public decimal SaldoAnterior { get; set; }

    public decimal SaldoInsoluto { get; set; }

    public string FolioPago { get; set; } = null!;

}
}