using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaDetalle
{
    public int FacturaDetalleId { get; set; }

    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal PrecioUnidad { get; set; }

    public decimal SubTotal { get; set; }

    public bool? Gravable { get; set; }

    public decimal PorcentajeIva { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal Total { get; set; }

    public bool TieneRetencion { get; set; }

    public string ClaveProdServ { get; set; } = null!;

    public string ClaveUnidad { get; set; } = null!;

}
}