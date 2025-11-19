using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class NotaCreditoPago
{
    public int NotaCreditoPagoId { get; set; }

    public int NotaCreditoId { get; set; }

    public string NotaCreditoFolio { get; set; } = null!;

    public int FacturaId { get; set; }

    public int SocioId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public decimal Cantidad { get; set; }

    public string Referencia { get; set; } = null!;

    public int ViajeId { get; set; }

}
}