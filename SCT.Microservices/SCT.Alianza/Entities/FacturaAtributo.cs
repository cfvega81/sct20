using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaAtributo
{
    public int FacturaAtributoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string Valores { get; set; } = null!;
}
}