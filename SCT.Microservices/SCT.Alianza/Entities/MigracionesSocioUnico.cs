using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class MigracionesSocioUnico
{
    public int Id { get; set; }

    public int IdMigrado { get; set; }

    public int IdTabla { get; set; }

    public string Tabla { get; set; } = null!;
}
}