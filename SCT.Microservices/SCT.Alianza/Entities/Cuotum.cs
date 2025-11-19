using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Cuotum
{
    public int CuotaId { get; set; }

    public string Descripcion { get; set; } = null!;

    public byte Modo { get; set; }

    public decimal Porcentaje { get; set; }

    public decimal Cantidad { get; set; }
}
}