using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaCanceladum
{
    public int FacturaCanceladaId { get; set; }

    public int FacturaId { get; set; }

    public long FechaCancelacion { get; set; }

    public string UsuarioCancelo { get; set; } = null!;

    public string? MotivoCancelacion { get; set; }

    public string? Acuse { get; set; }
}
}