using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Cuentum
{
    public int CuentaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string NumeroCuenta { get; set; } = null!;
}
}