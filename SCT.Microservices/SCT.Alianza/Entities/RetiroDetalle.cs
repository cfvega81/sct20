using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class RetiroDetalle
{
    public int RetiroDetalleId { get; set; }

    public int RetiroId { get; set; }

    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public byte[] UltimaAct { get; set; } = null!;

}
}