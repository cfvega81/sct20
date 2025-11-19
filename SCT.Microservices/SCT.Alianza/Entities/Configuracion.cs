using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Configuracion
{
    public int ConfiguracionId { get; set; }

    public bool? CobrarNuevoIngreso { get; set; }

    public bool? MostrarMensajeCuotas { get; set; }

    public int? CuentaRetiroId { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string Version { get; set; } = null!;

}
}