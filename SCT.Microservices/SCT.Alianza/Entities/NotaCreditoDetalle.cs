using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class NotaCreditoDetalle
{
    public int NotaCreditoDetalleId { get; set; }

    public int NotaCreditoId { get; set; }

    public decimal Cantidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Importe { get; set; }

    public decimal PrecioUnidad { get; set; }

    public bool Gravable { get; set; }

    public string Folio { get; set; } = null!;

    public int? SocioId { get; set; }

    public decimal PorcentajeIva { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal Total { get; set; }

    public bool TieneRetencion { get; set; }

}
}