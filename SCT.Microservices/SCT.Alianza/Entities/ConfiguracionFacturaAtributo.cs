using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class ConfiguracionFacturaAtributo
{
    public int ConfiguracionFacturaAtributoId { get; set; }

    public int? ClienteId { get; set; }

    public string? Configuracion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime UltimaModificacion { get; set; }

}
}