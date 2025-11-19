using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Poliza
{
    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string Fecha { get; set; } = null!;

    public string TipoPol { get; set; } = null!;

    public string Folio { get; set; } = null!;

    public string Clase { get; set; } = null!;

    public string IdDiario { get; set; } = null!;

    public string Concepto { get; set; } = null!;

    public string SistOrig { get; set; } = null!;

    public string Impresa { get; set; } = null!;

    public string Ajuste { get; set; } = null!;

    public bool Extraida { get; set; }

}
}