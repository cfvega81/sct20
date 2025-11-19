using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Viaje
{
    public int ViajeId { get; set; }

    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public int SocioId { get; set; }

    public decimal? Cantidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal PrecioUnidad { get; set; }

    public decimal PorcentajeIva { get; set; }

    public bool TieneRetencion { get; set; }

    public decimal Saldo { get; set; }

    public decimal Liquidado { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal Total { get; set; }

    public decimal Cobrado { get; set; }

}
}