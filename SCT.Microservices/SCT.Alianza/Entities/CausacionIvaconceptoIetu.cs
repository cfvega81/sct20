using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CausacionIvaconceptoIetu
{
    public int CausacionIvaconceptoIetuid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string IdConceptoIetu { get; set; } = null!;

}
}