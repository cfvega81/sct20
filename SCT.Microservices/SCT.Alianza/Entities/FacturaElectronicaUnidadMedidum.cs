using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaElectronicaUnidadMedidum
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public byte[] UltimaAct { get; set; } = null!;
}
}