using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class DevolucionIvaietu
{
    public int DevolucionIvaietuid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string Ietudeducible { get; set; } = null!;

    public string Ietuacreditable { get; set; } = null!;

    public string Ietumodificado { get; set; } = null!;

    public string IdConceptoIetu { get; set; } = null!;

}
}