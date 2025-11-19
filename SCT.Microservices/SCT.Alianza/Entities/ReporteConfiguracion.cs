using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class ReporteConfiguracion
{
    public int Id { get; set; }

    public string Tipo { get; set; } = null!;

    public string OutputFormat { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal PageHeight { get; set; }

    public decimal PageWidth { get; set; }

    public decimal MarginTop { get; set; }

    public decimal MarginLeft { get; set; }

    public decimal MarginRight { get; set; }

    public decimal MarginBottom { get; set; }

    public decimal Ratio { get; set; }
}
}