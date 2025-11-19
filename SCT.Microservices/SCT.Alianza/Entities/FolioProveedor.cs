using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FolioProveedor
{
    public int FolioProveedorId { get; set; }

    public long Consecutivo { get; set; }

    public string Serie { get; set; } = null!;

    public byte Tipo { get; set; }

    public string UltimoFolioEmitido { get; set; } = null!;

    public string SiguienteFolio { get; set; } = null!;

    public long FechaEmision { get; set; }

    public byte[] UltimaAct { get; set; } = null!;
}
}