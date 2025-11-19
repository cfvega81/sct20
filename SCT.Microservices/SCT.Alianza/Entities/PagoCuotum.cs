using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class PagoCuotum
{
    public int CuotaDetalleId { get; set; }

    public int? CuotaId { get; set; }

    public int? CuotaReferenciaId { get; set; }

    public string Referencia { get; set; } = null!;

    public int SocioId { get; set; }

    public int? CamionId { get; set; }

    public DateTime FechaCobro { get; set; }

    public DateTime? FechaVigencia { get; set; }

    public string Concepto { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal Descuento { get; set; }

    public byte Tipo { get; set; }

    public bool Pagado { get; set; }

    public DateTime? FechaPago { get; set; }

    public bool? Estatus { get; set; }

}
}