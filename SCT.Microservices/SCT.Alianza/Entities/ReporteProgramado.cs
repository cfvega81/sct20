using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class ReporteProgramado
{
    public int ReporteProgramadoId { get; set; }

    public string Tipo { get; set; } = null!;

    public string Datos { get; set; } = null!;
}
}